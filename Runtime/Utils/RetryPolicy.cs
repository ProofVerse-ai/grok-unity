
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Grok.Unity.Utils
{
    /// <summary>
    /// Jittered exponential backoff retry helper.
    /// </summary>
    public static class RetryPolicy
    {
        public static async Task<T> ExecuteAsync<T>(
            Func<Task<T>> action,
            int maxAttempts = 5,
            TimeSpan? initialDelay = null,
            double backoffFactor = 2.0,
            TimeSpan? maxDelay = null,
            Func<Exception, int, bool> shouldRetry = null,
            CancellationToken cancellationToken = default)
        {
            initialDelay ??= TimeSpan.FromMilliseconds(300);
            maxDelay ??= TimeSpan.FromSeconds(8);
            var attempt = 0;
            var rng = new Random();

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    attempt++;
                    return await action();
                }
                catch (Exception ex) when (attempt < maxAttempts && (shouldRetry?.Invoke(ex, attempt) ?? true))
                {
                    var delay = TimeSpan.FromMilliseconds(
                        Math.Min(maxDelay.Value.TotalMilliseconds,
                                 initialDelay.Value.TotalMilliseconds * Math.Pow(backoffFactor, attempt - 1))
                    );
                    // Add +/- 25% jitter
                    var jitterMs = (int)(delay.TotalMilliseconds * 0.25);
                    var jitter = rng.Next(-jitterMs, jitterMs + 1);
                    delay = delay + TimeSpan.FromMilliseconds(jitter);
                    await Task.Delay(delay, cancellationToken);
                }
            }
        }
    }
}
