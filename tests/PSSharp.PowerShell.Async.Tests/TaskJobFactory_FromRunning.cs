using System.Management;
using System.Management.Automation;

namespace PSSharp.PowerShell.Async.Tests;

public class TaskJobFactory_FromRunning
{
    [Fact]
    public void TaskRunning_JobStateRunning()
    {
        var tcs = new TaskCompletionSource();
        using var job = TaskJob.FromRunning(tcs.Task);

        Assert.Equal(JobState.Running, job.JobStateInfo.State);
        tcs.SetResult();
        job.Finished.WaitOne();
    }

    [Fact]
    public void TaskCompleted_JobStateCompleted()
    {
        using var job = TaskJob.FromRunning(Task.CompletedTask);
        job.Finished.WaitOne();

        Assert.Equal(JobState.Completed, job.JobStateInfo.State);
    }

    [Fact]
    public void TaskFaulted_JobStateFailed()
    {
        using var job = TaskJob.FromRunning(Task.FromException(new Exception()));
        job.Finished.WaitOne();

        Assert.Equal(JobState.Failed, job.JobStateInfo.State);
    }

    [Fact]
    public void TaskWithResult_JobHasOutput()
    {
        Task task = Task.FromResult(1);
        using var job = TaskJob.FromRunning(task);
        job.Finished.WaitOne();

        Assert.Collection(job.Output, output => Assert.Equal(1, output.BaseObject));
    }

    [Fact]
    public void DeferredTaskFail_JobStateFailed()
    {
        var tcs = new TaskCompletionSource();
        using var job = TaskJob.FromRunning(tcs.Task);
        tcs.SetException(new Exception());
        job.Finished.WaitOne();

        Assert.Equal(JobState.Failed, job.JobStateInfo.State);
    }

    [Fact]
    public void DeferredTaskCancel_JobStateStopped()
    {
        var tcs = new TaskCompletionSource();
        using var job = TaskJob.FromRunning(tcs.Task);
        tcs.SetCanceled();
        job.Finished.WaitOne();

        Assert.Equal(JobState.Stopped, job.JobStateInfo.State);
    }

    [Fact]
    public void DeferredTaskComplete_JobStateCompleted()
    {
        var tcs = new TaskCompletionSource();
        using var job = TaskJob.FromRunning(tcs.Task);
        tcs.SetResult();
        job.Finished.WaitOne();

        Assert.Equal(JobState.Completed, job.JobStateInfo.State);
    }
}
