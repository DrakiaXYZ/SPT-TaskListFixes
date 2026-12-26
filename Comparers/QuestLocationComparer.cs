using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    class QuestLocationComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            string locationId1 = quest1.LocationId;
            string locationId2 = quest2.LocationId;

            // For tasks on the same map, if grouping same map by trader, sort by trader if trader is different
            if (locationId1 == locationId2)
            {
                if (Settings.GroupLocByTrader.Value && quest1.TraderId != quest2.TraderId)
                {
                    return new QuestTraderComparer().Compare(quest1, quest2);
                }

                return new QuestSubComparer().Compare(quest1, quest2);
            }

            // Sort quests on the same location as the player to the top of the list
            if (quest1.IsCurrentLocation != quest2.IsCurrentLocation)
            {
                return quest1.IsCurrentLocation ? -1 : 1;
            }

            // Handle quests that can be done on any map
            if (locationId2 == "any")
            {
                return 1;
            }
            if (locationId1 == "any")
            {
                return -1;
            }

            // Finally sort by the actual quest location name. Some maps share a name, such as day and night Factory
            int result = string.CompareOrdinal(quest1.LocationName, quest2.LocationName);
            return result != 0 ? result : string.CompareOrdinal(locationId1, locationId2);
        }
    }
}
