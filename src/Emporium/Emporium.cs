using Emporium.Items;

namespace Emporium
{
    public class Emporium
    {
        public Emporium()
        {
            this.Items = new List<IItem>();
            this.ToxicItemCount = 0;
        }

        public List<IItem> Items { get; set; }

        public uint ToxicItemCount { get; set; }

        public void AddLegendaryItem(
            string name,
            string suffix,
            int quality,
            DateOnly added,
            decimal initialPrice,
            string priceFormula)
        {
            if (quality == 70)
            {
                this.Items.Add(new LegendaryItem(
                    name,
                    suffix,
                    quality,
                    added,
                    initialPrice,
                    priceFormula));
            }
            else
            {
                throw new ArgumentOutOfRangeException("items quality is too low");
            }
        }

        public void AddPerishableItem(
            string name,
            int quality,
            int quantity,
            DateOnly added,
            decimal initialPrice,
            string priceFormula,
            int sellIn)
        {
            if (initialPrice < 0)
            {
                this.Items.Add(new ToxicItem(
                    name,
                    quality,
                    quantity,
                    added,
                    sellIn,
                    initialPrice,
                    priceFormula));
            }
            else if (name.StartsWith("Limited"))
            {
                this.Items.Add(new LimitedItem(
                    name,
                    quality,
                    quantity,
                    added,
                    sellIn,
                    initialPrice,
                    priceFormula));
            }
            else if (name.StartsWith("Vintage"))
            {
                this.Items.Add(new AgedItem(
                    name,
                    quality,
                    quantity,
                    added,
                    sellIn,
                    initialPrice,
                    priceFormula));
            }
            else
            {
                this.Items.Add(new NormalItem(
                    name,
                    quality,
                    quantity,
                    added,
                    sellIn,
                    initialPrice,
                    priceFormula));
            }
        }

        public List<IItem> SortItem(List<IItem> items, SortOption sortOption, SortDirection sortDirection)
        {
            switch (sortOption)
            {
                case SortOption.Name:
                    items.OrderBy(item => item.Name)
                         .ToList();
                    break;
                case SortOption.Quality:
                    items.OrderBy(item => item.Quality)
                         .ToList();
                    break;
                case SortOption.Price:
                    items.OrderBy(item => this.CalculatePrice(item));
                    break;
                case SortOption.SellIn:
                    items.OrderBy(item => item.SellIn);
                    break;
            }

            if (sortDirection == SortDirection.Descending)
            {
                items.Reverse();
            }

            return items;
        }

        public string ExportToCsv(List<IItem> items)
        {
            // todo: implement CSV export system (returns string formated for csv, does not create a csv document)
            return string.Empty;
        }

        public void SellItem(IItem item, int quantity, DateOnly added)
        {
            // todo: implement item selling system (decrease quantity, calculate profit, etc.)
        }

        public void UpdateQuality(DateOnly currentDate)
        {
            // todo: implement system to update quality of item
        }



        private decimal CalculatePrice(IItem item)
        {
            // todo: implement price calculation
            return 3;
        }

        private void RemoveDisintegratedItem()
        {
            // todo: logic to remove all disintegratable items
        }
    }
}
