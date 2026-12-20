using System.Collections.Generic;

namespace MysteryDetective.Core.Models
{
    public class CaseData
    {
        public string CaseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public List<SuspectData> Suspects { get; set; }
        public List<ClueData> Clues { get; set; }
    }
}
