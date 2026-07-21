using System.Collections.Generic;

namespace WaterlilyEmployeeApp.Repository.Interfaces
{
    /// <summary>
    /// Defines the data-access contract for employee records.
    /// Implemented by <c>EmployeeRepository</c> which uses EF Database-First.
    /// Depending on the interface keeps the service layer decoupled from EF.
    /// </summary>
    public interface IEmployeeRepository
    {
        /// <summary>Returns all employees from the database.</summary>
        IEnumerable<Employee> GetAll();

        /// <summary>Returns the employee matching the given primary key, or <c>null</c>.</summary>
        Employee GetById(int id);

        /// <summary>Inserts a new employee and persists the change immediately.</summary>
        void Add(Employee employee);

        /// <summary>Updates all fields of an existing employee record.</summary>
        void Update(Employee employee);

        /// <summary>Deletes the employee with the given id. No-ops if not found.</summary>
        void Delete(int id);
    }
}

