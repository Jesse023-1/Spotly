using Spotly.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spotly.Shared.Models
{
    public static class BookingRules
    {
        public static readonly TimeSpan CancelNotice = TimeSpan.FromHours(24);

        public static bool CanCancel(BookingStatus status, DateTime start, DateTime now)
        {
            if (status != BookingStatus.Pending && status != BookingStatus.Approved)
                return false;

            return start - now >= CancelNotice;
        }
    }
}
