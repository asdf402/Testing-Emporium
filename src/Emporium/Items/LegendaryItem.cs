namespace Emporium.Items
{
    public class LegendaryItem : Item
    {
        public new const int Quantity = 1;
        public new const int SellIn = 0;

        public LegendaryItem(
            string name,
            string suffix,
            int quality,
            DateOnly added,
            decimal initialPrice,
            string priceFormula)
            : base(name, quality, Quantity, added, SellIn, initialPrice, priceFormula)
        {
            this.Suffix = suffix;
        }

        public string Suffix { get; private set; }
    }
}
