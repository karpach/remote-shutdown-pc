using System.Windows.Forms;

namespace Karpach.RemoteShutdown.Controller.Interfaces
{
    public interface IPowerHelper
    {
        /// <summary>
        /// True when the system uses Modern Standby (S0 low power idle) and the classic S1-S3 sleep API does not apply.
        /// </summary>
        bool IsModernStandby { get; }

        /// <returns>False when Windows refused to change the power state</returns>
        bool SetSuspendState(PowerState state, bool disableWakeEvent);

        void TurnScreenOff();
    }
}
