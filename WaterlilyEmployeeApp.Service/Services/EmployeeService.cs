using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using WaterlilyEmployeeApp.Repository;
using WaterlilyEmployeeApp.Repository.Interfaces;
using WaterlilyEmployeeApp.Repository.Repositories;
using WaterlilyEmployeeApp.Service.Helpers;
using WaterlilyEmployeeApp.Service.Interfaces;

namespace WaterlilyEmployeeApp.Service.Services
{
    /// <summary>
    /// Business logic layer for employee operations.
    /// All data access is delegated to the repository layer.
    /// Caching is applied at this layer to minimise unnecessary DB round-trips.
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        // Cache key constants – centralised so invalidation is consistent.
        private const string EmployeeListCacheKey = "EmployeeList";
        private const string EmployeeByIdCacheKeyPrefix = "Employee_";

        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService()
        {
            _employeeRepository = new EmployeeRepository();
        }

        /// <summary>
        /// Returns all employees, using the 5-minute rolling cache.
        /// On the first call (or after cache expiry) the repository is queried;
        /// subsequent calls within the window are served from memory.
        /// </summary>
        public IEnumerable<Employee> GetAllEmployees()
        {
            // CacheHelper.Cached wraps the DB call in a 5-minute MemoryCache entry.
            return CacheHelper.Cached(
                EmployeeListCacheKey,
                () => _employeeRepository.GetAll().ToList());
        }

        /// <summary>
        /// Returns a single employee by primary key.
        /// Uses a long-lived (infinite) cache entry since individual records
        /// change far less frequently than the list.
        /// </summary>
        /// <param name="id">The employee's primary key.</param>
        public Employee GetEmployeeById(int id)
        {
            return CacheHelper.CachedLong(
                EmployeeByIdCacheKeyPrefix + id,
                () => _employeeRepository.GetById(id));
        }

        /// <summary>
        /// Persists a new employee and invalidates the employee-list cache
        /// so the next read reflects the newly added record.
        /// </summary>
        /// <param name="employee">The employee entity to add.</param>
        public void AddEmployee(Employee employee)
        {
            _employeeRepository.Add(employee);
            InvalidateCache();          // list is now stale
        }

        /// <summary>
        /// Updates an existing employee record and invalidates both the list
        /// and the individual-record cache entries for that employee.
        /// </summary>
        /// <param name="employee">The employee entity with updated values.</param>
        public void UpdateEmployee(Employee employee)
        {
            _employeeRepository.Update(employee);
            InvalidateCache(employee.Id);   // list + per-id entry are stale
        }

        /// <summary>
        /// Deletes an employee by id and invalidates the relevant cache entries.
        /// </summary>
        /// <param name="id">The primary key of the employee to remove.</param>
        public void DeleteEmployee(int id)
        {
            _employeeRepository.Delete(id);
            InvalidateCache(id);            // list + per-id entry are stale
        }

        // ── Private helpers ───────────────────────────────────────────────────

        /// <summary>
        /// Removes the employee list cache entry, and optionally the per-id entry,
        /// after any write operation so the next read is always fresh.
        /// </summary>
        /// <param name="id">Optional employee id whose per-record cache should also be removed.</param>
        private static void InvalidateCache(int? id = null)
        {
            var cache = MemoryCache.Default;

            if (cache.Contains(EmployeeListCacheKey))
                cache.Remove(EmployeeListCacheKey);

            if (id.HasValue)
            {
                string perIdKey = EmployeeByIdCacheKeyPrefix + id.Value;
                if (cache.Contains(perIdKey))
                    cache.Remove(perIdKey);
            }
        }
    }
}

