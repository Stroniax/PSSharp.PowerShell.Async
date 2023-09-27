using System;
using System.Management.Automation;
using System.Management.Automation.Internal;

namespace PSSharp.PowerShell.Async
{
    internal sealed class JobPowerShellStreams : IPowerShellStreams
    {
        public JobPowerShellStreams(Job job) =>
            _job = job ?? throw new ArgumentNullException(nameof(job));

        private readonly Job _job;

        public void WriteDebug(string message)
        {
            var record = new DebugRecord(message);
            _job.Debug.Add(record);
        }

        public void WriteError(ErrorRecord errorRecord)
        {
            _job.Error.Add(errorRecord);
        }

        public void WriteInformation(InformationRecord informationRecord)
        {
            _job.Information.Add(informationRecord);
        }

        public void WriteOutput(object? value)
        {
            if (value is null)
            {
                _job.Output.Add(AutomationNull.Value);
            }
            else
            {
                var pso = PSObject.AsPSObject(value);
                _job.Output.Add(pso);
            }
        }

        public void WriteProgress(ProgressRecord progress)
        {
            _job.Progress.Add(progress);
        }

        public void WriteVerbose(string message)
        {
            var record = new VerboseRecord(message);
            _job.Verbose.Add(record);
        }

        public void WriteWarning(string message)
        {
            var record = new WarningRecord(message);
            _job.Warning.Add(record);
        }
    }
}
