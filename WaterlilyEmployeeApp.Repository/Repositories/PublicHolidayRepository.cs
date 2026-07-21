using System.Collections.Generic;
using System.Linq;
using WaterlilyEmployeeApp.Repository.Interfaces;

namespace WaterlilyEmployeeApp.Repository.Repositories
{
    /// <summary>
    /// EF Database-First repository for the PublicHoliday lookup table.
    /// Holiday records are seeded once in the database and rarely change,
    /// making this an ideal candidate for long-lived caching in the service layer.
    /// </summary>
    public class PublicHolidayRepository : IPublicHolidayRepository
    {
        private readonly WaterlilyDBEntities _context;

        public PublicHolidayRepository()
        {
            _context = new WaterlilyDBEntities();
        }

        /// <summary>
        /// Returns all public holiday records from the database.
        /// The list is used by <c>WorkingDayService</c> to exclude holidays from
        /// the working-day count. Results are eagerly loaded via <c>ToList()</c>.
        /// </summary>
        public IEnumerable<PublicHoliday> GetAll()
        {
            // EF translates this to: SELECT * FROM dbo.PublicHoliday
            return _context.PublicHolidays.ToList();
        }
    }
}

