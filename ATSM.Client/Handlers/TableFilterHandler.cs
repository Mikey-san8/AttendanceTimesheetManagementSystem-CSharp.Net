using System;
using System.Collections.Generic;
using ATSM.Client.Models.Table;

namespace ATSM.Client.Handlers
{
    public class TableFilterHandler(PaginationFilter filter, Func<Task> reload)
    {
        public TableFilterHandler SetDateRange(DateTime? from, DateTime? to)
        {
            filter.From = from;
            filter.To = to;
            return this;
        }

        public TableFilterHandler SetClockInRange(DateTime? from, DateTime? to)
        {
            filter.ClockInFrom = from;
            filter.ClockInTo = to;
            return this;
        }

        public TableFilterHandler SetClockOutRange(DateTime? from, DateTime? to)
        {
            filter.ClockOutFrom = from;
            filter.ClockOutTo = to;
            return this;
        }

        public TableFilterHandler SetBreakStartRange(DateTime? from, DateTime? to)
        {
            filter.BreakStartFrom = from;
            filter.BreakStartTo = to;
            return this;
        }

        public TableFilterHandler SetBreakEndRange(DateTime? from, DateTime? to)
        {
            filter.BreakEndFrom = from;
            filter.BreakEndTo = to;
            return this;
        }

        public TableFilterHandler SetDurationRange(decimal? min, decimal? max)
        {
            filter.MinDuration = min;
            filter.MaxDuration = max;
            return this;
        }

        public TableFilterHandler SetStatus(string status)
        {
            filter.Status = status;
            return this;
        }

        public TableFilterHandler ResetAll()
        {
            filter.From = DateTime.Now.AddYears(-1);
            filter.To = DateTime.Now;
            filter.ClockInFrom = null;
            filter.ClockInTo = null;
            filter.ClockOutFrom = null;
            filter.ClockOutTo = null;
            filter.BreakStartFrom = null;
            filter.BreakStartTo = null;
            filter.BreakEndFrom = null;
            filter.BreakEndTo = null;
            filter.MinDuration = null;
            filter.MaxDuration = null;
            filter.Status = string.Empty;
            return this;
        }

        public async Task ApplyAndReload()
        {
            await reload();
        }

        public async Task UpdateAsync(Action<TableFilterHandler> configure)
        {
            configure(this);
            await ApplyAndReload();
        }
    }
}