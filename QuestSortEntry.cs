using EFT;
using EFT.Quests;
using System;

namespace DrakiaXYZ.TaskListFixes
{
    /// <summary>
    /// The sortable values of a quest, read from the game once per sort so that comparing doesn't have to call into native code
    /// </summary>
    internal class QuestSortEntry
    {
        private readonly Quest quest;
        private double? progress;

        public string Id { get; }
        public string Name { get; }
        public string TraderId { get; }
        public string TraderName { get; }
        public string LocationId { get; }
        public string LocationName { get; }
        public bool IsCurrentLocation { get; }
        public string Type { get; }
        public EQuestStatus Status { get; }
        public ETierAccessoryType Tier { get; }
        public int StartTime { get; }

        // Reading the progress makes the game calculate it, so only do that when it's needed
        public double Progress => progress ??= GetProgress();

        public QuestSortEntry(Quest quest, bool isCurrentLocation)
        {
            this.quest = quest;

            QuestTemplate template = quest.Template;
            Id = quest.Id;
            Name = template.Name;
            TraderId = template.TraderId;
            TraderName = (TraderId + " Nickname").Localized();
            LocationId = template.LocationId;
            LocationName = (LocationId + " Name").Localized();
            IsCurrentLocation = isCurrentLocation;
            Type = template.QuestType.ToString();
            Status = quest.QuestStatus;
            Tier = template.Tier;
            StartTime = quest.StartTime;
        }

        // Matches the percentage shown in the task list, so tasks that look equal are sub sorted
        private double GetProgress()
        {
            var questProgress = quest.Progress;
            double total = questProgress.Item1;
            if (Math.Abs(total) < 0.0001)
            {
                return 100;
            }

            return Math.Floor((float)(questProgress.Item2 / total) * 100f);
        }
    }
}
