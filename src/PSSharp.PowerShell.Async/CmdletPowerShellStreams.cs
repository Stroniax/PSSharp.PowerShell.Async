using System;
using System.Management.Automation;

namespace PSSharp.PowerShell.Async
{
    /// <summary>
    /// Writes messages to a cmdlet's output. Must be used in the cmdlet's runspace/pipeline thread.
    /// </summary>
    public sealed class CmdletPowerShellStreams : IPowerShellStreams
    {
        private readonly Cmdlet _cmdlet;

        /// <summary>
        /// Default constructor.
        /// </summary>
        /// <exception cref="ArgumentNullException"></exception>
        public CmdletPowerShellStreams(Cmdlet cmdlet) =>
            _cmdlet = cmdlet ?? throw new ArgumentNullException(nameof(cmdlet));

        /// <inheritdoc/>
        public void WriteDebug(string message)
        {
            _cmdlet.WriteDebug(message);
        }

        /// <inheritdoc/>
        public void WriteError(ErrorRecord errorRecord)
        {
            _cmdlet.WriteError(errorRecord);
        }

        /// <inheritdoc/>
        public void WriteInformation(InformationRecord informationRecord)
        {
            _cmdlet.WriteInformation(informationRecord);
        }

        /// <inheritdoc/>
        public void WriteOutput(object? value)
        {
            _cmdlet.WriteObject(value);
        }

        /// <inheritdoc/>
        public void WriteProgress(ProgressRecord progress)
        {
            _cmdlet.WriteProgress(progress);
        }

        /// <inheritdoc/>
        public void WriteVerbose(string message)
        {
            _cmdlet.WriteVerbose(message);
        }

        /// <inheritdoc/>
        public void WriteWarning(string message)
        {
            _cmdlet.WriteWarning(message);
        }
    }
}
