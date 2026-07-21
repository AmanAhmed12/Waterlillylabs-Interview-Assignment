using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WaterlilyEmployeeApp.Repository.Interfaces;

namespace WaterlilyEmployeeApp.Repository.Repositories
{
    public class PublicHolidayRepository : IPublicHolidayRepository
    {
        private readonly WaterlilyDBEntities _context;

        public PublicHolidayRepository()
        {
            _context = new WaterlilyDBEntities();
        }

        public IEnumerable<PublicHoliday> GetAll()
        {
            return _context.PublicHolidays.ToList();
        }

      
    }
}
