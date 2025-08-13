
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Grok.Unity.Util
{
    public static class RetryHelper
    {
        /// <summary>
        /// Retry an async operation with exponential backoff.
        /// </summary>
        public static async Task<T> RetryAsync<T>(Func<Task<T>> operation, int maxAttempts = 3, float initialDelaySeconds = 1f)
        {
            if (maxAttempts < 1) throw new ArgumentOutOfRangeException(nameof(maxAttempts));

            Exception lastError = null;
            float delay = initialDelaySeconds;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    return await operation();
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    Debug.LogWarning($"[RetryHelper] Attempt {attempt} failed: {ex.Message}");
                    if (attempt < maxAttempts)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(delay));
                        delay *= 2f; // exponential
                    }
                }
            }

            throw lastError ?? new Exception("Unknown error in RetryAsync");
        }
    }
}
