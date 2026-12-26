using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    class QuestTypeComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            if (quest1.Type != quest2.Type)
            {
                return string.CompareOrdinal(quest1.Type, quest2.Type);
            }

            return new QuestSubComparer().Compare(quest1, quest2);
        }
    }
}
