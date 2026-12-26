using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    class QuestTierComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            if (quest1.Tier != quest2.Tier)
            {
                return quest1.Tier.CompareTo(quest2.Tier);
            }

            return new QuestSubComparer().Compare(quest1, quest2);
        }
    }
}
