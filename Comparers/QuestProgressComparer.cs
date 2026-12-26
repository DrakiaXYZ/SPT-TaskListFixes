using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    class QuestProgressComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            if (quest1.Progress != quest2.Progress)
            {
                return quest1.Progress.CompareTo(quest2.Progress);
            }

            // We do this opposite of other sorting, because progress defaults to descending
            return new QuestSubComparer().Compare(quest2, quest1);
        }
    }
}
