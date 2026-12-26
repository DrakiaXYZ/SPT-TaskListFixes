using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    class QuestTraderComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            // If the traders aren't the same, compare the trader's nicknames
            if (quest1.TraderId != quest2.TraderId)
            {
                int result = string.CompareOrdinal(quest1.TraderName, quest2.TraderName);
                return result != 0 ? result : string.CompareOrdinal(quest1.TraderId, quest2.TraderId);
            }

            // For tasks from the same trader, if grouping traders by map, sort by map if map is different
            if (Settings.GroupTraderByLoc.Value && quest1.LocationId != quest2.LocationId)
            {
                return new QuestLocationComparer().Compare(quest1, quest2);
            }

            return new QuestSubComparer().Compare(quest1, quest2);
        }
    }
}
