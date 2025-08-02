using System.Globalization;
namespace PlanIt.Persistence.Services
{
    public static class DateTimeService
    {
        public static bool IsExpired(this DateTime specificDate)
        {
            return specificDate < DateTime.Now;
        }

        public static string GetShamsiDate(this DateTime specificDate)
        {
            var calendar = new PersianCalendar();
            var persianDate = new DateTime(calendar.GetYear(specificDate), calendar.GetMonth(specificDate), calendar.GetDayOfMonth(specificDate));
            var result = persianDate.ToString("yyyy MMM ddd", CultureInfo.GetCultureInfo("fa-Ir"));
            return result;
        }
    }
}
