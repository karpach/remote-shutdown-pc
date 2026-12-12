using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Karpach.RemoteShutdown.Controller.Interfaces;
using Karpach.RemoteShutdown.Controller.Properties;

namespace Karpach.RemoteShutdown.Controller.Helpers
{
    public class TrayCommandHelper : ITrayCommandHelper
    {
        private readonly IPowerHelper _powerHelper;
        private TrayCommand[] _commands;

        public event EventHandler<string> CommandFailed;

        public TrayCommandHelper(IPowerHelper powerHelper)
        {
            _powerHelper = powerHelper;
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool LockWorkStation();

        public TrayCommand[] Commands => _commands ?? (_commands = new[]
        {
            new TrayCommand {CommandType = TrayCommandType.Hibernate, Name = "Hibernate"},
            new TrayCommand {CommandType = TrayCommandType.Restart, Name = "Restart"},
            new TrayCommand {CommandType = TrayCommandType.TurnScreenOff, Name = "Turn screen off"},
            new TrayCommand {CommandType = TrayCommandType.Suspend, Name = "Suspend"},
            new TrayCommand {CommandType = TrayCommandType.Shutdown, Name = "Shutdown"},
            new TrayCommand {CommandType = TrayCommandType.ForceShutdown, Name = "Force Shutdown"},
            new TrayCommand {CommandType = TrayCommandType.Lock, Name = "Lock" }
        });

        public string GetText(TrayCommandType commandType)
        {
            return Commands.SingleOrDefault(c => c.CommandType == commandType)?.Name;
        }

        public TrayCommandType? GetCommandType(string commandName)
        {
            return Commands.SingleOrDefault(c => string.Equals(c.CommandType.ToString(), commandName, StringComparison.InvariantCultureIgnoreCase))?.CommandType;
        }

        public void RunCommand(TrayCommandType commandType)
        {            
            switch (commandType)
            {
                case TrayCommandType.Hibernate:
                    if (!_powerHelper.SetSuspendState(PowerState.Hibernate, Settings.Default.DisableWakeEvent))
                    {
                        CommandFailed?.Invoke(this, "Windows could not hibernate this PC. Hibernation may be turned off (run \"powercfg /hibernate on\" as administrator).");
                    }
                    break;
				case TrayCommandType.Restart:
                    Process.Start("shutdown", "/r /t 0");
                    break;
                case TrayCommandType.Shutdown:
                    Process.Start("shutdown", "/s /t 0");
                    break;
                case TrayCommandType.Suspend:
                    if (_powerHelper.IsModernStandby)
                    {
                        // Modern Standby (S0 low power idle) PCs have no S1-S3 state for SetSuspendState to enter.
                        // Windows enters Modern Standby when the display turns off instead.
                        _powerHelper.TurnScreenOff();
                    }
                    else if (!_powerHelper.SetSuspendState(PowerState.Suspend, Settings.Default.DisableWakeEvent))
                    {
                        CommandFailed?.Invoke(this, "Windows could not suspend this PC.");
                    }
                    break;
                case TrayCommandType.TurnScreenOff:
                    _powerHelper.TurnScreenOff();
                    break;
                case TrayCommandType.ForceShutdown:
                    Process.Start("shutdown", "/s /f /t 10");
                    break;
                case TrayCommandType.Lock:
                    LockWorkStation();
                    break;
            }
        }
    }
}