using System;

namespace Karpach.RemoteShutdown.Controller.Interfaces
{
    public interface ITrayCommandHelper
    {
        TrayCommand[] Commands { get; }

        /// <summary>
        /// Raised with a user-readable message when Windows refuses to run a command.
        /// </summary>
        event EventHandler<string> CommandFailed;

        string GetText(TrayCommandType commandType);
        void RunCommand(TrayCommandType commandType);
        TrayCommandType? GetCommandType(string commandName);
    }
}
