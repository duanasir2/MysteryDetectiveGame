
using System;

namespace MysteryDetective.Engine.Managers
{
    public class CaseProgressionManager
    {
        public bool IsCaseCompleted { get; private set; }

        private InvestigationManager investigation;

        public CaseProgressionManager(
            InvestigationManager investigation)
        {
            if (investigation == null)
                throw new ArgumentNullException("investigation");

            this.investigation = investigation;
            IsCaseCompleted = false;
        }

        public bool CheckProgress()
        {
            if (IsCaseCompleted)
                return true;

            if (investigation.IsInvestigationComplete())
            {
                IsCaseCompleted = true;
                return true;
            }

            return false;
        }

        public void ResetProgress()
        {
            IsCaseCompleted = false;
        }
    }
}
