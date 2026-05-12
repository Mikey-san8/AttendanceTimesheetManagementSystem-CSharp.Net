using ATSM.Client.Models.Table;
using System.Data;

namespace ATSM.Client.Handlers
{
    public class TablePaginationHandler(PaginationState state, Func<Task> reload)
    {
        public async Task SearchAsync(string term)
        {
            state.SearchTerm = term;
            state.CurrentPage = 1;

            await reload();
        }

        public async Task SortAsync((string column, string direction) sortInfo)
        {
            state.SortColumn = sortInfo.column;
            state.SortDirection = sortInfo.direction;

            await reload();
        }

        public async Task ChangePageAsync(int page)
        {
            state.CurrentPage = page;

            await reload();
        }

        public async Task ChangePageSizeAsync(int size)
        {
            state.PageSize = size;
            state.CurrentPage = 1;

            await reload();
        }
    }
}
