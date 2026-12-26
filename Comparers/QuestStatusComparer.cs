using EFT.Quests;
using System.Collections.Generic;

namespace DrakiaXYZ.TaskListFixes.Comparers
{
    class QuestStatusComparer : IComparer<QuestSortEntry>
    {
        public int Compare(QuestSortEntry quest1, QuestSortEntry quest2)
        {
            int rank1 = GetRank(quest1.Status);
            int rank2 = GetRank(quest2.Status);
            if (rank1 != rank2)
            {
                return rank1.CompareTo(rank2);
            }

            // We do this opposite of other sorting, because status defaults to descending
            return new QuestSubComparer().Compare(quest2, quest1);
        }

        // Same order as the original logic, failed tasks, then active tasks, then tasks that can be handed in
        private static int GetRank(EQuestStatus status)
        {
            switch (status)
            {
                case EQuestStatus.MarkedAsFailed:
                    return 0;
                case EQuestStatus.AvailableForFinish:
                    return 2;
                default:
                    return 1;
            }
        }
    }
}
