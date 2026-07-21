using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaterlilyEmployeeApp.Service.Interfaces
{
    public interface IWorkingDayService
    {
        int CalculateWorkingDays(DateTime startDate, DateTime endDate);
    }
}
