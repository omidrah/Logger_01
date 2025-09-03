using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logger.Core.Entities
{
    public sealed record Sample(
     ChannelId Channel,
     long DeviceTicks,      // تایم‌استمپ دقیق از برد
     DateTime HostUtc,      // زمان دریافت در میزبان
     double Voltage         // مقدار اندازه‌گیری شده
  );

    public sealed record Thresholds(double LowAbs, double HighAbs);
    public static class ThresholdPolicy
    {
        // clamp به ۲–۱۰٪ و تضمین Low < Vsel < High
        public static (double lowerPct, double upperPct, Thresholds abs) Build(double selectedV, double lowerPct, double upperPct)
        {
            double clampLow = Math.Clamp(lowerPct, 2, 10);
            double clampHigh = Math.Clamp(upperPct, 2, 10);

            double lowAbs = selectedV * (1 - clampLow / 100.0);
            double highAbs = selectedV * (1 + clampHigh / 100.0);

            // اگر ورودی نامعتبر بود، پیش‌فرض ۲٪ اعمال شود
            if (!(lowAbs < selectedV)) { clampLow = 2; lowAbs = selectedV * 0.98; }
            if (!(selectedV < highAbs)) { clampHigh = 2; highAbs = selectedV * 1.02; }

            return (clampLow, clampHigh, new Thresholds(lowAbs, highAbs));
        }

        public static bool IsError(double value, Thresholds t) => value < t.LowAbs || value > t.HighAbs;
    }
}
