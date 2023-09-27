using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Threading;
using System.Threading.Tasks;

namespace PSSharp.PowerShell.Async
{
    public partial class TaskJob
    {
        /// <summary>
        /// Creates a <see cref="TaskJob"/> that represents an already-running task.
        /// If the task is completed, the job will complete immediately. Otherwise,
        /// the job will be created in a <see cref="JobState.Running"/> state.
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public static TaskJob FromRunning(Task task)
        {
            // Utilizes dynamic runtime type resolution to create either
            // job or job<T> depending on task type. This ensures the job
            // has output if the task will return applicable
            return RunningTaskJob.Create((dynamic)task);
        }

        /// <summary>
        /// Creates a <see cref="DeferredTaskJob"/> that can be started at a later time, and will execute the
        /// <paramref name="work"/> delegate. Use <see cref="DeferredTaskJob.StartJob"/> to begin executing
        /// the delegated work. The job will complete when the Task returned by <paramref name="work"/> completes.
        /// </summary>
        /// <typeparam name="TArg">An argument passed to the delegate.</typeparam>
        /// <param name="arg">An argument to pass to the delegate.</param>
        /// <param name="work">A function to be executed asynchronously by the job.</param>
        /// <returns></returns>
        public static DeferredTaskJob Deferred<TArg>(
            TArg arg,
            Func<IPowerShellStreams, TArg, CancellationToken, Task> work
        )
        {
            return new DeferredTaskJob<TArg>(work, arg);
        }

        /// <inheritdoc cref="Deferred{TArg}(TArg, Func{IPowerShellStreams, TArg, CancellationToken, Task})"/>
        public static DeferredTaskJob Deferred(
            Func<IPowerShellStreams, CancellationToken, Task> work
        )
        {
            return Deferred(work, (streams, work, cancellation) => work(streams, cancellation));
        }

        /// <inheritdoc cref="Deferred{TArg}(TArg, Func{IPowerShellStreams, TArg, CancellationToken, Task})"/>
        public static DeferredTaskJob Deferred(Func<CancellationToken, Task> work)
        {
            return Deferred(work, (streams, work, cancellationToken) => work(cancellationToken));
        }

        /// <inheritdoc cref="Deferred{TArg}(TArg, Func{IPowerShellStreams, TArg, CancellationToken, Task})"/>
        public static DeferredTaskJob Deferred<TResult>(Func<CancellationToken, Task<TResult>> work)
        {
            return Deferred(
                work,
                async (streams, work, cancellationToken) =>
                {
                    streams.WriteOutput(await work(cancellationToken));
                }
            );
        }

#if NET7_0_OR_GREATER
        /// <summary>
        /// Creates a job that represents a deferred task, which can be started by calling
        /// <see cref="DeferredTaskJob.StartJob"/>.
        /// The job will consume and process each item in <paramref name="collection"/>.
        /// </summary>
        /// <typeparam name="TArg"></typeparam>
        /// <typeparam name="TColl"></typeparam>
        /// <param name="arg"></param>
        /// <param name="collection"></param>
        /// <param name="parallelOptions"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public static DeferredTaskJob ForEach<TArg, TColl>(
            TArg arg,
            IAsyncEnumerable<TColl> collection,
            ParallelOptions parallelOptions,
            Func<IPowerShellStreams, TArg, TColl, CancellationToken, Task> work
        )
        {
            return Deferred(
                (work, arg, parallelOptions, collection),
                async (streams, context, cancellationToken) =>
                {
                    using var linked = CancellationTokenSource.CreateLinkedTokenSource(
                        cancellationToken,
                        context.parallelOptions.CancellationToken
                    );

                    var parallelOptions = new ParallelOptions
                    {
                        CancellationToken = linked.Token,
                        MaxDegreeOfParallelism = context.parallelOptions.MaxDegreeOfParallelism,
                        TaskScheduler = context.parallelOptions.TaskScheduler,
                    };

                    await Parallel.ForEachAsync(
                        collection,
                        parallelOptions,
                        async (item, cancellationToken) =>
                            await context.work(streams, context.arg, item, cancellationToken)
                    );
                }
            );
        }

        /// <summary>
        /// Creates a job that represents a deferred task, which can be started by calling
        /// <see cref="DeferredTaskJob.StartJob"/>.
        /// The job will consume and process each item in <paramref name="collection"/>.
        /// </summary>
        /// <typeparam name="TArg"></typeparam>
        /// <typeparam name="TColl"></typeparam>
        /// <param name="arg"></param>
        /// <param name="collection"></param>
        /// <param name="parallelOptions"></param>
        /// <param name="work"></param>
        /// <returns></returns>
        public static DeferredTaskJob ForEach<TArg, TColl>(
            TArg arg,
            IEnumerable<TColl> collection,
            ParallelOptions parallelOptions,
            Func<IPowerShellStreams, TArg, TColl, CancellationToken, Task> work
        )
        {
            return ForEach(arg, EnumerateCollectionAsync(collection), parallelOptions, work);

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
            static async IAsyncEnumerable<TColl> EnumerateCollectionAsync(IEnumerable<TColl> coll)
            {
                foreach (var item in coll)
                {
                    yield return item;
                }
            }
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously
        }
#endif
    }
}
