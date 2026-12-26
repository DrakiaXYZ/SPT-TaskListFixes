using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    // Orders tasks that are equal in the sorted column, by either the name (New logic), or the start time (Original logic)
    class QuestSubComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            if (Settings.SubSortByName.Value)
            {
                return new QuestNameComparer().Compare(quest1, quest2);
            }

            return quest1.StartTime.CompareTo(quest2.StartTime);
        }
    }
}
