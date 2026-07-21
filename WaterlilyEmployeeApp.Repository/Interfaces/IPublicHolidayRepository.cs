using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaterlilyEmployeeApp.Repository.Interfaces
{
    public interface IPublicHolidayRepository
    {
        IEnumerable<PublicHoliday> GetAll();

      
    }
}
