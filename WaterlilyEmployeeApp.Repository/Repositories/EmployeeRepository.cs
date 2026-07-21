using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WaterlilyEmployeeApp.Repository.Interfaces;

namespace WaterlilyEmployeeApp.Repository.Repositories
{
    /// <summary>
    /// EF Database-First repository for the Employee entity.
    /// All database operations go through the <see cref="WaterlilyDBEntities"/> DbContext,
    /// keeping SQL completely out of the controller and service layers.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly WaterlilyDBEntities _context;

        public EmployeeRepository()
        {
            _context = new WaterlilyDBEntities();
        }

        /// <summary>
        /// Returns all employee records via a LINQ query against the EF context.
        /// Results are materialised to a <see cref="System.Collections.Generic.List{T}"/>
        /// so the DB connection is not held open after the call returns.
        /// </summary>
        public IEnumerable<Employee> GetAll()
        {
            // LINQ projection — EF translates this to: SELECT * FROM dbo.Employee
            return _context.Employees.ToList();
        }

        /// <summary>
        /// Finds a single employee by primary key using EF's optimised Find() method.
        /// Returns <c>null</c> if no matching record exists.
        /// </summary>
        /// <param name="id">The employee's primary key (identity int).</param>
        public Employee GetById(int id)
        {
            // DbSet.Find() checks the identity map first, then hits the DB if needed.
            return _context.Employees.Find(id);
        }

        /// <summary>
        /// Inserts a new employee record and immediately persists the change.
        /// </summary>
        /// <param name="employee">The populated Employee entity to insert.</param>
        public void Add(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();     // unit of work committed immediately
        }

        /// <summary>
        /// Marks the supplied entity as modified so EF generates an UPDATE statement
        /// covering all columns on the next <c>SaveChanges</c> call.
        /// </summary>
        /// <param name="employee">The employee entity with updated field values.</param>
        public void Update(Employee employee)
        {
            // Attach the detached entity and flag it as modified.
            _context.Entry(employee).State = EntityState.Modified;
            _context.SaveChanges();
        }

        /// <summary>
        /// Deletes the employee with the given id.
        /// Silently no-ops if the id does not exist.
        /// </summary>
        /// <param name="id">The primary key of the employee to remove.</param>
        public void Delete(int id)
        {
            Employee employee = _context.Employees.Find(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }
        }
    }
}

