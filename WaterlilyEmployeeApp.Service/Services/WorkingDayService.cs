using System;
using System.Collections.Generic;
using System.Linq;
using WaterlilyEmployeeApp.Repository;
using WaterlilyEmployeeApp.Repository.Interfaces;
using WaterlilyEmployeeApp.Repository.Repositories;
using WaterlilyEmployeeApp.Service.Helpers;
using WaterlilyEmployeeApp.Service.Interfaces;

namespace WaterlilyEmployeeApp.Service.Services
{
    public class WorkingDayService : IWorkingDayService
    {
        private readonly IPublicHolidayRepository _publicHolidayRepository;

        public WorkingDayService()
        {
            _publicHolidayRepository = new PublicHolidayRepository();
        }

        public int CalculateWorkingDays(DateTime startDate, DateTime endDate)
        {
            // Validation
            if (startDate > endDate)
                throw new ArgumentException("Start date cannot be after end date.");

            if (startDate.DayOfWeek == DayOfWeek.Saturday ||
                startDate.DayOfWeek == DayOfWeek.Sunday)
            {
                throw new ArgumentException("Starting date should be a weekday.");
            }

            // Cache the holiday list for 5 minutes
            List<PublicHoliday> holidays = CacheHelper.Cached(
                "PublicHolidayList",
                () => _publicHolidayRepository.GetAll().ToList());

            // Built-in delegate
            Func<DateTime, bool> isWorkingDay = date =>
            {
                bool isWeekend =
                    date.DayOfWeek == DayOfWeek.Saturday ||
                    date.DayOfWeek == DayOfWeek.Sunday;

                bool isHoliday = holidays.Any(h =>
                    h.HolidayDate.HasValue &&
                    h.HolidayDate.Value.Date == date.Date);

                return !isWeekend && !isHoliday;
            };

            int workingDays = 0;

            // Inclusive calculation
            for (DateTime current = startDate.Date;
                 current <= endDate.Date;
                 current = current.AddDays(1))
            {
                if (isWorkingDay(current))
                {
                    workingDays++;
                }
            }

            return workingDays;
        }
    }
}