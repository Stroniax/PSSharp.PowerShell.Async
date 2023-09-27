using System.Management.Automation;

namespace PSSharp.PowerShell.Async
{
    /// <summary>
    /// A cohesive API to write to all of the PowerShell streams.
    /// </summary>
    public interface IPowerShellStreams
    {
        /// <summary>
        /// Writes an object to the output record. This is the primary output stream which may be written to
        /// stdout, piped to another command, or captured in a variable.
        /// </summary>
        /// <param name="value"></param>
        void WriteOutput(object? value);

        /// <summary>
        /// Writes a message to the verbose stream.
        /// </summary>
        void WriteVerbose(string message);

        /// <summary>
        /// Writes a message to the debug stream.
        /// </summary>
        void WriteDebug(string message);

        /// <summary>
        /// Writes a message to the warning stream.
        /// </summary>
        void WriteWarning(string message);

        /// <summary>
        /// Writes an error record to the error stream. Depending on the action preference,
        /// this method may stop the operation.
        /// </summary>
        /// <exception cref="PipelineStoppedException"/>
        void WriteError(ErrorRecord errorRecord);

        /// <summary>
        /// Writes an information record to the information stream.
        /// </summary>
        void WriteInformation(InformationRecord informationRecord);

        /// <summary>
        /// Writes a progress record to the progress stream.
        /// </summary>
        void WriteProgress(ProgressRecord progress);
    }
}
