using System;
using System.Runtime.Caching;

namespace WaterlilyEmployeeApp.Service.Helpers
{
    /// <summary>
    /// Provides generic in-memory caching utilities backed by <see cref="MemoryCache"/>.
    /// Two strategies are supported:
    /// <list type="bullet">
    ///   <item><description><c>Cached</c> — short-lived, 5-minute expiry. Use for data that changes regularly (e.g. employee list).</description></item>
    ///   <item><description><c>CachedLong</c> — permanent until the app restarts. Use for near-static data (e.g. public holidays).</description></item>
    /// </list>
    /// The <c>getItem</c> parameter is a <see cref="Func{T}"/> delegate — demonstrating
    /// the use of delegates for deferred/lazy evaluation.
    /// </summary>
    public static class CacheHelper
    {
        private static readonly MemoryCache Cache = MemoryCache.Default;

        /// <summary>
        /// Returns a cached value identified by <paramref name="key"/>.
        /// If the key is absent or expired, <paramref name="getItem"/> is invoked
        /// (via delegate) to fetch the data, which is then cached for <b>5 minutes</b>.
        /// </summary>
        /// <typeparam name="T">The type of the value to cache.</typeparam>
        /// <param name="key">A unique string key for this cache entry.</param>
        /// <param name="getItem">
        ///   A <see cref="Func{T}"/> delegate that produces the value on a cache miss.
        ///   This is only called when the cache does not already hold a valid entry.
        /// </param>
        /// <returns>The cached (or freshly fetched) value.</returns>
        public static T Cached<T>(string key, Func<T> getItem)
        {
            // Return the cached value immediately if it exists.
            if (Cache.Contains(key))
            {
                return (T)Cache.Get(key);
            }

            // Cache miss — invoke the delegate to get the real data.
            T item = getItem();

            // Store with a sliding 5-minute absolute expiry.
            Cache.Add(
                key,
                item,
                DateTimeOffset.Now.AddMinutes(5));

            return item;
        }

        /// <summary>
        /// Returns a cached value identified by <paramref name="key"/> that persists
        /// for the lifetime of the application (no automatic expiry).
        /// Suitable for lookup data that almost never changes (e.g. public holidays).
        /// </summary>
        /// <typeparam name="T">The type of the value to cache.</typeparam>
        /// <param name="key">A unique string key for this cache entry.</param>
        /// <param name="getItem">
        ///   A <see cref="Func{T}"/> delegate invoked only on a cache miss.
        /// </param>
        /// <returns>The cached (or freshly fetched) value.</returns>
        public static T CachedLong<T>(string key, Func<T> getItem)
        {
            if (Cache.Contains(key))
            {
                return (T)Cache.Get(key);
            }

            T item = getItem();

            // ObjectCache.InfiniteAbsoluteExpiration means this entry never expires.
            Cache.Add(
                key,
                item,
                ObjectCache.InfiniteAbsoluteExpiration);

            return item;
        }
    }
}
