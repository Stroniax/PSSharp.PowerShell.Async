using System;
using System.Management.Automation;
using System.Runtime.CompilerServices;
using System.Threading;

namespace PSSharp.PowerShell.Async
{
    /// <summary>
    /// An awaiter for a <see cref="Job"/> instance, supporting <see langword="async"/>/<see langword="await"/> syntax.
    /// The job awaiter will not propagate job failure exceptions other than <see cref="OperationCanceledException"/>
    /// if the job was stopped..
    /// </summary>
    public readonly struct JobAwaiter : INotifyCompletion
    {
        internal JobAwaiter(Job job) => _job = job;

        private readonly Job _job;

        /// <summary>
        /// Tests if the job has finished running.
        /// </summary>
        public readonly bool IsCompleted => _job.Finished.WaitOne(0);

        /// <summary>
        /// Registers a continuation to be invoked on the read poo
        /// </summary>
        /// <param name="continuation"></param>
        public readonly void OnCompleted(Action continuation)
        {
            ThreadPool.RegisterWaitForSingleObject(
                _job.Finished,
                (state, timedOut) => continuation(),
                null,
                -1,
                true
            );
        }

        /// <summary>
        /// Gets the result of the job. If the job has not finished running, this method will block
        /// until the job finishes. This method does <i>not</i> throw an exception if the job failed,
        /// though an exception may be thrown if the job was stopped.
        /// </summary>
        /// <exception cref="OperationCanceledException">The job was stopped.</exception>
        public readonly void GetResult()
        {
            if (_job is null)
            {
                throw new ArgumentNullException(
                    "job",
                    "Cannot call `default(JobAwaiter).GetResult()`."
                );
            }
            _job.Finished.WaitOne();
            if (_job.JobStateInfo.State == JobState.Stopped)
            {
                throw new OperationCanceledException("The job has been stopped.");
            }
        }
    }
}
