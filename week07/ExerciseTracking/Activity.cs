using System;
using System.Globalization;

public abstract class Activity
{
    private DateTime _date;
    private int _minutes;

    public Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

       protected DateTime Date => _date;
    protected int Minutes => _minutes;

    public abstract double GetDistance(); // kilometers
    public abstract double GetSpeed();    // kph
    public abstract double GetPace();     // minutes per km

        public virtual string GetSummary()
    {
        return string.Format(CultureInfo.InvariantCulture,
            "{0:dd MMM yyyy} {1} ({2} min) - Distance {3:F1} km, Speed {4:F1} kph, Pace: {5:F2} min per km",
            _date, GetType().Name, _minutes, GetDistance(), GetSpeed(), GetPace());
    }
}