namespace Emporium.Items
{
    public abstract class Item : IItem
    {
        protected Item(
            string name,
            int quality,
            int quantity,
            DateOnly added,
            int sellIn,
            decimal initialPrice,
            string priceFormula)
        {
            this.Name = name;
            this.Quality = quality;
            this.Quantity = quantity;
            this.Added = added;
            this.SellIn = sellIn;
            this.InitialPrice = initialPrice;
            this.PriceFormula = priceFormula;
        }

        public string Name { get; private set; }

        public int Quality { get; private set; }

        public int Quantity { get; private set; }

        public DateOnly Added { get; private set; }

        public int SellIn { get; private set; }

        public decimal InitialPrice { get; private set; }

        public string PriceFormula { get; private set; }
    }
}
