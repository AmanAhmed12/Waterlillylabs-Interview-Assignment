using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;

namespace WaterlilyEmployeeApp.Service.Helpers
{
    public static class CacheHelper
    {
        private static readonly MemoryCache Cache = MemoryCache.Default;

        public static T Cached<T>(string key, Func<T> getItem)
        {
            if (Cache.Contains(key))
            {
                return (T)Cache.Get(key);
            }

            T item = getItem();

            Cache.Add(
                key,
                item,
                DateTimeOffset.Now.AddMinutes(5));

            return item;
        }

        public static T CachedLong<T>(string key, Func<T> getItem)
        {
            if (Cache.Contains(key))
            {
                return (T)Cache.Get(key);
            }

            T item = getItem();

            Cache.Add(
                key,
                item,
                ObjectCache.InfiniteAbsoluteExpiration);

            return item;
        }
    }
}
