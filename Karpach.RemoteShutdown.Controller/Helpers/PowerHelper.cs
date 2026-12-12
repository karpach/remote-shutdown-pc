using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Karpach.RemoteShutdown.Controller.Interfaces;

namespace Karpach.RemoteShutdown.Controller.Helpers
{
    public class PowerHelper : IPowerHelper
    {
        // Only the leading fields of SYSTEM_POWER_CAPABILITIES are mapped. The buffer is oversized for the rest.
        [StructLayout(LayoutKind.Explicit, Size = 128)]
        private struct SystemPowerCapabilities
        {
            [FieldOffset(20)] public byte AoAc;
        }

        [DllImport("powrprof.dll", SetLastError = true)]
        private static extern bool GetPwrCapabilities(out SystemPowerCapabilities capabilities);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        public bool IsModernStandby =>
            GetPwrCapabilities(out SystemPowerCapabilities capabilities) && capabilities.AoAc != 0;

        public bool SetSuspendState(PowerState state, bool disableWakeEvent)
        {
            return Application.SetSuspendState(state, true, disableWakeEvent);
        }

        public void TurnScreenOff()
        {
            SendMessage(
                (IntPtr)0xffff, // HWND_BROADCAST
                0x0112,         // WM_SYSCOMMAND
                (IntPtr)0xf170, // SC_MONITORPOWER
                (IntPtr)0x0002  // POWER_OFF
            );
        }
    }
}
