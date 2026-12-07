namespace Spotly.Models
{
    public class CalendarViewModel
    {
        public const int HourHeight = 52;

        public bool IsMonth { get; set; }
        public DateTime Date { get; set; }
        public DateTime Today { get; set; }
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public DateTime Previous { get; set; }
        public DateTime Next { get; set; }
        public string Title { get; set; } = string.Empty;
        public ResourceCategory? Category { get; set; }
        public int? ResourceId { get; set; }
        public bool IsAdmin { get; set; }
        public List<Resource> Resources { get; set; } = new();
        public List<CalendarBooking> Bookings { get; set; } = new();
        public List<CalendarDay> Days { get; set; } = new();
        public int StartHour { get; set; } = 8;
        public int EndHour { get; set; } = 18;

        public static DateTime StartOfWeek(DateTime date) =>
            date.Date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

        public static CalendarViewModel ForRange(bool isMonth, DateTime date, DateTime today)
        {
            var model = new CalendarViewModel { IsMonth = isMonth, Date = date.Date, Today = today.Date };

            if (isMonth)
            {
                var first = new DateTime(date.Year, date.Month, 1);
                model.From = StartOfWeek(first);
                model.To = StartOfWeek(first.AddMonths(1).AddDays(-1)).AddDays(7);
                model.Previous = first.AddMonths(-1);
                model.Next = first.AddMonths(1);
                model.Title = first.ToString("MMMM yyyy");
            }
            else
            {
                model.From = StartOfWeek(date);
                model.To = model.From.AddDays(7);
                model.Previous = model.From.AddDays(-7);
                model.Next = model.From.AddDays(7);
                model.Title = WeekTitle(model.From, model.To.AddDays(-1));
            }

            return model;
        }

        public static string WeekTitle(DateTime first, DateTime last)
        {
            if (first.Year != last.Year)
                return $"{first:MMM d, yyyy} – {last:MMM d, yyyy}";
            if (first.Month != last.Month)
                return $"{first:MMM d} – {last:MMM d, yyyy}";
            return $"{first:MMM d} – {last:d, yyyy}";
        }

        public void BuildDays()
        {
            Days.Clear();
            for (var day = From; day < To; day = day.AddDays(1))
            {
                var blocks = Bookings
                    .Where(b => b.Start < day.AddDays(1) && day < b.End)
                    .Select(b => new CalendarBlock
                    {
                        Booking = b,
                        Start = b.Start < day ? day : b.Start,
                        End = b.End > day.AddDays(1) ? day.AddDays(1) : b.End
                    })
                    .OrderBy(b => b.Start)
                    .ThenByDescending(b => b.End)
                    .ToList();

                AssignLanes(blocks);

                Days.Add(new CalendarDay
                {
                    Date = day,
                    IsToday = day == Today,
                    InRange = !IsMonth || day.Month == Date.Month,
                    Blocks = blocks
                });
            }

            if (!IsMonth)
            {
                var blocks = Days.SelectMany(d => d.Blocks).ToList();
                if (blocks.Count > 0)
                {
                    StartHour = Math.Min(StartHour, blocks.Min(b => b.Start.Hour));
                    EndHour = Math.Max(EndHour, blocks.Max(b => b.End == b.End.Date && b.End > b.Start ? 24 : (int)Math.Ceiling(b.End.TimeOfDay.TotalHours)));
                }
            }
        }

        private static void AssignLanes(List<CalendarBlock> blocks)
        {
            var group = new List<CalendarBlock>();
            var laneEnds = new List<DateTime>();
            var groupEnd = DateTime.MinValue;

            foreach (var block in blocks)
            {
                if (group.Count > 0 && block.Start >= groupEnd)
                {
                    group.ForEach(b => b.Lanes = laneEnds.Count);
                    group.Clear();
                    laneEnds.Clear();
                }

                var lane = laneEnds.FindIndex(end => end <= block.Start);
                if (lane < 0)
                {
                    lane = laneEnds.Count;
                    laneEnds.Add(block.End);
                }
                else
                {
                    laneEnds[lane] = block.End;
                }

                block.Lane = lane;
                group.Add(block);
                if (block.End > groupEnd) groupEnd = block.End;
            }

            group.ForEach(b => b.Lanes = laneEnds.Count);
        }

        public double TopOf(CalendarBlock block, DateTime day) =>
            (block.Start - day.AddHours(StartHour)).TotalHours * HourHeight;

        public double HeightOf(CalendarBlock block) =>
            Math.Max((block.End - block.Start).TotalHours * HourHeight, 22);
    }

    public class CalendarDay
    {
        public DateTime Date { get; set; }
        public bool IsToday { get; set; }
        public bool InRange { get; set; }
        public List<CalendarBlock> Blocks { get; set; } = new();
    }

    public class CalendarBlock
    {
        public CalendarBooking Booking { get; set; } = new();
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public int Lane { get; set; }
        public int Lanes { get; set; } = 1;
    }
}
