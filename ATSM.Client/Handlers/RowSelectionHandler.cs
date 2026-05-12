namespace ATSM.Client.Handlers
{
    public class RowSelectionHandler<TItem, TId>(IEnumerable<TItem> items, Func<TItem, bool> isSelected, Func<TItem, TId> idSelector)
    {
        public bool IsAllSelected =>
            items.Any() && items.All(isSelected);

        public int SelectedCount =>
            items.Count(isSelected);

        public List<TId> SelectedIds =>
            [.. items
                .Where(isSelected)
                .Select(idSelector)];
    }
}
