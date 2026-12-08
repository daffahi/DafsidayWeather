namespace DafsidayWeather.Web.Services
{
    public static class WeatherIconHelper
    {
        public static string GetIconClass(string condition, bool isDay)
        {
            if (Has(condition, "thunderstorm"))
            {
                return "fa-solid fa-cloud-bolt text-violet-500";
            }

            if (Has(condition, "snow"))
            {
                return "fa-solid fa-snowflake text-cyan-400";
            }

            if (Has(condition, "violent") || Has(condition, "heavy rain"))
            {
                return "fa-solid fa-cloud-showers-heavy text-sky-700";
            }

            if (Has(condition, "rain") || Has(condition, "drizzle"))
            {
                return "fa-solid fa-cloud-rain text-sky-500";
            }

            if (Has(condition, "fog"))
            {
                return "fa-solid fa-smog text-slate-400";
            }

            if (Has(condition, "overcast"))
            {
                return "fa-solid fa-cloud text-slate-500";
            }

            if (Has(condition, "partly cloudy"))
            {
                return isDay
                    ? "fa-solid fa-cloud-sun text-amber-500"
                    : "fa-solid fa-cloud-moon text-indigo-400";
            }

            if (Has(condition, "clear"))
            {
                return isDay
                    ? "fa-solid fa-sun text-amber-500"
                    : "fa-solid fa-moon text-indigo-400";
            }

            return "fa-solid fa-temperature-half text-slate-500";
        }

        private static bool Has(string condition, string keyword)
        {
            return condition.Contains(keyword, StringComparison.OrdinalIgnoreCase);
        }
    }
}