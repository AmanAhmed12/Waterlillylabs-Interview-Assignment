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
    /// <summary>
    /// Business logic for calculating the number of working days between two dates.
    /// A working day is any day that is:
    ///   (a) not a Saturday or Sunday, AND
    ///   (b) not a public holiday stored in the PublicHolidays table.
    /// Both the start date and end date are inclusive in the count.
    /// </summary>
    public class WorkingDayService : IWorkingDayService
    {
        private readonly IPublicHolidayRepository _publicHolidayRepository;

        public WorkingDayService()
        {
            _publicHolidayRepository = new PublicHolidayRepository();
        }

        /// <summary>
        /// Calculates the number of working days between two dates (inclusive).
        /// The start date must be a weekday (Mon–Fri); otherwise an exception is thrown.
        /// Public holidays are fetched from the repository and cached for 5 minutes
        /// to avoid repeated DB hits during the same session.
        /// </summary>
        /// <param name="startDate">The first day of the range (must be Mon–Fri).</param>
        /// <param name="endDate">The last day of the range (inclusive).</param>
        /// <returns>Count of working days within the range.</returns>
        /// <exception cref="ArgumentException">
        ///   Thrown when startDate is after endDate, or startDate falls on a weekend.
        /// </exception>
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