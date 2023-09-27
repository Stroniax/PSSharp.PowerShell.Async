using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Threading;
using System.Threading.Tasks;

namespace PSSharp.PowerShell.Async
{
    /// <summary>
    /// A PowerShell <see cref="Job"/> wrapper for <see cref="Task"/> objects.
    /// </summary>
    public abstract partial class TaskJob : Job
    {
        internal TaskJob()
        {
            PSJobTypeName = "System.Threading.Tasks.Task";
        }

        /// <summary>
        /// A CancellationTokenSource that can be used to terminate the task.
        /// </summary>
        protected abstract CancellationTokenSource? CancellationTokenSource { get; }

        /// <summary>
        /// The task that is represented by the job.
        /// </summary>
        protected abstract Task? Task { get; }

        /// <summary>
        /// Indicates whether the job has output that has not yet been read.
        /// </summary>
        public override bool HasMoreData =>
            Debug.Count > 0
            || Verbose.Count > 0
            || Information.Count > 0
            || Warning.Count > 0
            || Error.Count > 0
            || Output.Count > 0;

        /// <summary>
        /// The status of the task, or 'Uninitialized'.
        /// </summary>
        public override string StatusMessage =>
            Task is null ? "Uninitialized" : Task.Status.ToString();

        /// <inheritdoc/>
        public override void StopJob()
        {
            SetJobState(JobState.Stopping);
            CancellationTokenSource?.Cancel();
        }
    }
}
