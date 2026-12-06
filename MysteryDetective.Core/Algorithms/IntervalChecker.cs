
using System;

namespace MysteryDetective.Core.Algorithms
{
    public class IntervalChecker
    {
        public bool HasOverlap(
            string start1,
            string end1,
            string start2,
            string end2)
        {
            TimeSpan firstStart =
                TimeSpan.Parse(start1);

            TimeSpan firstEnd =
                TimeSpan.Parse(end1);

            TimeSpan secondStart =
                TimeSpan.Parse(start2);

            TimeSpan secondEnd =
                TimeSpan.Parse(end2);

            if (firstStart >= firstEnd ||
                secondStart >= secondEnd)
            {
                throw new ArgumentException(
                    "Invalid time interval.");
            }

            return firstStart < secondEnd &&
                   secondStart < firstEnd;
        }
    }
}
