using System.Management.Automation;
using System.Threading;
using System.Threading.Tasks;

namespace PSSharp.PowerShell.Async
{
    internal class RunningTaskJob : TaskJob
    {
        public int TaskId => Task.Id;

        public static RunningTaskJob Create(Task task) => new RunningTaskJob(task);

        public static RunningTaskJob<T> Create<T>(Task<T> task) => new RunningTaskJob<T>(task);

        public RunningTaskJob(Task task)
        {
            Task = task;
            SetJobState(JobState.Running);

            task.ContinueWith(OnTaskCompleted);
        }

        protected virtual void OnTaskCompleted(Task task)
        {
            if (task.IsCanceled)
            {
                SetJobState(JobState.Stopped);
            }
            else if (task.IsFaulted)
            {
                var exception = task.Exception!.GetBaseException();
                var error = new ErrorRecord(
                    exception,
                    "TaskFaulted",
                    ErrorCategory.NotSpecified,
                    Task
                );
                Error.Add(error);
                SetJobState(JobState.Failed);
            }
            else
            {
                SetJobState(JobState.Completed);
            }
        }

        public override string Location => string.Empty;

        protected override CancellationTokenSource? CancellationTokenSource => null;

        protected override Task Task { get; }
    }

    internal sealed class RunningTaskJob<T> : RunningTaskJob
    {
        public RunningTaskJob(Task<T> task)
            : base(task) { }

        protected override void OnTaskCompleted(Task task)
        {
            if (task.IsCompleted && !task.IsFaulted && !task.IsCanceled)
            {
                var result = ((Task<T>)task).Result;
                if (!(result is null))
                {
                    var pso = PSObject.AsPSObject(result);
                    Output.Add(pso);
                }
            }
            base.OnTaskCompleted(task);
        }
    }
}
