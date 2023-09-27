using System;
using System.Management.Automation;
using System.Threading;
using System.Threading.Tasks;

namespace PSSharp.PowerShell.Async
{
    /// <summary>
    /// Represents a deferred asynchronous operation to be performed by a <see cref="Job"/>.
    /// </summary>
    public abstract class DeferredTaskJob : TaskJob
    {
        internal DeferredTaskJob() { }

        /// <summary>
        /// Transitions the job to the <see cref="JobState.Running"/> status and begins the
        /// deferred operation.
        /// </summary>
        /// <exception cref="InvalidJobStateException"/>
        public abstract void StartJob();
    }

    internal sealed class DeferredTaskJob<TArg> : DeferredTaskJob
    {
        private Task? _task;
        private readonly Func<IPowerShellStreams, TArg, CancellationToken, Task> _work;
        private readonly TArg _arg;

        public DeferredTaskJob(
            Func<IPowerShellStreams, TArg, CancellationToken, Task> work,
            TArg arg
        )
        {
            _arg = arg;
            _work = work ?? throw new ArgumentNullException(nameof(work));
            StateChanged += StartOnStateChanged;
        }

        public override string Location => string.Empty;

        protected override CancellationTokenSource CancellationTokenSource { get; } =
            new CancellationTokenSource();

        protected override Task? Task => _task;

        public override void StartJob()
        {
            if (JobStateInfo.State != JobState.NotStarted)
            {
                throw new InvalidJobStateException(
                    JobStateInfo.State,
                    "Expected job to be NotStarted."
                );
            }
            SetJobState(JobState.Running);
        }

        private void StartOnStateChanged(object? sender, JobStateEventArgs e)
        {
            if (
                e.JobStateInfo.State != JobState.Running
                || e.PreviousJobStateInfo.State != JobState.NotStarted
            )
            {
                return;
            }

            StateChanged -= StartOnStateChanged;

            _task = Task.Factory.StartNew(
                async state =>
                {
                    var streams = new JobPowerShellStreams(this);
                    var work = (Func<IPowerShellStreams, TArg, CancellationToken, Task>)state!;
                    await work(streams, _arg, CancellationTokenSource.Token).ConfigureAwait(false);
                },
                _work,
                CancellationTokenSource.Token
            );
            _task.ContinueWith(OnTaskCompleted);
        }

        private void OnTaskCompleted(Task task)
        {
            if (task.IsCanceled)
            {
                SetJobState(JobState.Stopped);
            }
            else if (task.IsFaulted)
            {
                SetJobState(JobState.Failed);
            }
            else
            {
                SetJobState(JobState.Completed);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CancellationTokenSource.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
