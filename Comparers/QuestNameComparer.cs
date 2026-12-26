using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    class QuestNameComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            if (quest1.Name != quest2.Name)
            {
                return string.CompareOrdinal(quest1.Name, quest2.Name);
            }

            return quest1.StartTime.CompareTo(quest2.StartTime);
        }
    }
}
