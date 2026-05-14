using System.Management.Automation;
using System.Threading.Tasks;

namespace PSSharp.PowerShell.Async
{
    /// <summary>
    /// Transforms a C# awaitable type into a <see cref="TaskJob"/>. This attribute is applied to
    /// a cmdlet parameter of type <see cref="Job"/> or <see cref="TaskJob"/> that might be
    /// given a <see cref="Task"/> value. A job will be created via <see cref="TaskJob.FromRunning(Task)"/>
    /// and then registered with the <see cref="JobRepository"/> during this transformation. Each transformation
    /// will produce a new job, so that all jobs contain the task output; this may be poor for performance
    /// if the same task is used multiple times.
    /// </summary>
    public sealed class TaskJobArgumentTransformationAttribute : ArgumentTransformationAttribute
    {
        private static readonly ScriptBlock TransformAndRegisterJob = ScriptBlock.Create(
            @"
[CmdletBinding()]
param([PSSharp.PowerShell.Async.TaskJob]$Job)

$PSCmdlet.JobRepository.Add($Job)
return $Job
"
        );

        /// <summary>
        /// Transforms <see cref="Task"/> into <see cref="TaskJob"/>.
        /// </summary>
        /// <param name="engineIntrinsics"></param>
        /// <param name="inputData"></param>
        /// <returns></returns>
        public override object? Transform(EngineIntrinsics engineIntrinsics, object? inputData)
        {
            if (inputData is Task task)
            {
                var job = TaskJob.FromRunning(task);

                engineIntrinsics.SessionState.InvokeCommand.InvokeScript(
                    useLocalScope: true,
                    scriptBlock: TransformAndRegisterJob,
                    input: null,
                    args: task
                );

                return job;
            }
            else
            {
                return inputData;
            }
        }
    }
}
