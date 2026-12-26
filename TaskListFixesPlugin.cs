using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using DrakiaXYZ.TaskListFixes.Comparers;
using DrakiaXYZ.TaskListFixes.VersionChecker;
using EFT.UI;
using JsonType;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Collections.Generic;
using System.Reflection;

namespace DrakiaXYZ.TaskListFixes
{
    [BepInPlugin("xyz.drakia.tasklistfixes", "DrakiaXYZ-TaskListFixes", "1.9.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class TaskListFixesPlugin : BasePlugin
    {
        internal static ManualLogSource LogSource { get; private set; }

        public override void Load()
        {
            LogSource = Log;

            if (!TarkovVersion.CheckEftVersion(Log, MetadataHelper.GetMetadata(this), Config))
            {
                // Don't throw here, BepInEx 6 drops a plugin that throws in Load and the config menu error would never be shown
                return;
            }

            Settings.Init(Config);

            new TasksPanelInitPatch().Enable();
            new TasksPanelSortPatch().Enable();
        }
    }

    // Restore the sort order to the last used ordering.
    // Init resets the sort order every time the tasks screen is opened, and Show then sorts by it.
    // QuestsSortPanel.Show can't be patched for this, the game inlines it into TasksPanel.Show
    class TasksPanelInitPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TasksPanel), nameof(TasksPanel.Init));
        }

        [PatchPostfix]
        public static void PatchPostfix(TasksPanel __instance)
        {
            // Only restore if we're remembering sorting, and have a stored value
            if (!Settings.RememberSorting.Value || Settings._LastSortBy.Value < 0) { return; }

            __instance._sortType = (EQuestsSortType)Settings._LastSortBy.Value;
            __instance._sortAscend = Settings._LastSortAscend.Value;
        }
    }

    // Handle the sort call, storing the sort value and using our own comparers
    class TasksPanelSortPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(TasksPanel), nameof(TasksPanel.Sort), new[] { typeof(EQuestsSortType), typeof(bool) });
        }

        [PatchPrefix]
        public static bool PatchPrefix(TasksPanel __instance, EQuestsSortType sortType, bool sortDirection)
        {
            IComparer<QuestSortEntry> comparer = GetComparer(sortType);
            if (comparer == null || __instance._questsViewList == null)
            {
                return true;
            }

            // The panel still holds the previous column here, so if it's different we're sorting by a new column
            if (Settings.NewDefaultOrder.Value && sortType != __instance._sortType)
            {
                sortDirection = ApplyDefaultDirection(__instance._questsSortPanel, sortType, sortDirection);
            }

            // If we're remembering sort value, store it now
            if (Settings.RememberSorting.Value)
            {
                Settings._LastSortBy.Value = (int)sortType;
                Settings._LastSortAscend.Value = sortDirection;
            }

            __instance._sortType = sortType;
            __instance._sortAscend = sortDirection;

            var entries = new List<QuestSortEntry>();
            foreach (var quest in __instance._questsViewList.Keys)
            {
                // Only the location column puts the current map first
                bool isCurrentLocation = sortType == EQuestsSortType.Location
                    && IsCurrentLocation(__instance, quest.Template.LocationId);
                entries.Add(new QuestSortEntry(quest, isCurrentLocation));
            }
            entries.Sort(comparer);

            // Let the game apply our order, so it still handles pinned and unavailable tasks, and the pinned task separator
            var order = new Il2CppSystem.Collections.Generic.Dictionary<string, int>();
            for (int i = 0; i < entries.Count; i++)
            {
                order[entries[i].Id] = i;
            }
            __instance.Sort(new QuestSpecificOrderComparer(order), sortDirection);

            return false;
        }

        // Variants of a map, such as Ground Zero for high level players, count as the same map
        private static bool IsCurrentLocation(TasksPanel panel, string locationId)
        {
            // The current location is only set in raid
            string currentLocationId = panel._currentLocationId;
            if (string.IsNullOrEmpty(currentLocationId))
            {
                return false;
            }

            if (locationId == currentLocationId)
            {
                return true;
            }

            // Not every task has a real map, such as "any"
            var locations = panel._locations;
            return locations.TryGetValue(locationId, out LocationSettings.Location location)
                && locations.TryGetValue(currentLocationId, out LocationSettings.Location currentLocation)
                && location.AreInSameLevelVariantGroup(currentLocation, panel._session.LocationSettings);
        }

        private static IComparer<QuestSortEntry> GetComparer(EQuestsSortType sortType)
        {
            switch (sortType)
            {
                case EQuestsSortType.Trader:
                    return new Comparers.QuestTraderComparer();
                case EQuestsSortType.Type:
                    return new Comparers.QuestTypeComparer();
                case EQuestsSortType.Task:
                    return new Comparers.QuestNameComparer();
                case EQuestsSortType.Location:
                    return new Comparers.QuestLocationComparer();
                case EQuestsSortType.Status:
                    return new Comparers.QuestStatusComparer();
                case EQuestsSortType.Progress:
                    return new Comparers.QuestProgressComparer();
                case EQuestsSortType.TierAccessory:
                    return new QuestTierComparer();
                default:
                    // Leave any column we don't know about to the game
                    return null;
            }
        }

        // The game keeps the direction of the previous column, change it to one that makes sense for the new column.
        // This is done here because BaseSortPanel.OnButtonClick is generic, and shares its code with other sort panels
        private static bool ApplyDefaultDirection(QuestsSortPanel sortPanel, EQuestsSortType sortType, bool sortDirection)
        {
            bool newDirection;
            switch (sortType)
            {
                // Sort these default ascending
                case EQuestsSortType.Task:
                case EQuestsSortType.Trader:
                case EQuestsSortType.Location:
                case EQuestsSortType.TierAccessory:
                    newDirection = false;
                    break;

                // Sort these default descending
                case EQuestsSortType.Progress:
                case EQuestsSortType.Status:
                    newDirection = true;
                    break;

                default:
                    return sortDirection;
            }

            // The button has already been drawn for the old direction
            if (newDirection != sortDirection)
            {
                sortPanel._ascending = newDirection;
                if (newDirection)
                {
                    sortPanel._currentSortButton.ApplyDescend();
                }
                else
                {
                    sortPanel._currentSortButton.ApplyAscend();
                }
            }

            return newDirection;
        }
    }
}
