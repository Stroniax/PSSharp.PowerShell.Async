using System;
using System.Management.Automation;

namespace PSSharp.PowerShell.Async
{
    /// <summary>
    /// Extension methods for the <see cref="Job"/> class to improve interoperability
    /// between PowerShell and C#.
    /// </summary>
    public static class JobExtensions
    {
        /// <summary>
        /// Gets an awaiter for the job which supports <see langword="async"/>/<see langword="await"/> syntax.
        /// Note that awaiting a job will only fail with <see cref="OperationCanceledException"/> if the job
        /// was stopped, and will not throw job failure exceptions because PowerShell jobs do not necessarily
        /// end in a single failure exception.
        /// </summary>
        /// <param name="job"></param>
        /// <returns></returns>
        public static JobAwaiter GetAwaiter(this Job job) =>
            new JobAwaiter(job ?? throw new ArgumentNullException(nameof(job)));
    }
}
