namespace Emporium.Items
{
    public class PerishableItem : Item
    {
        public PerishableItem(
            string name,
            int quality,
            int quantity,
            DateOnly added,
            int sellIn,
            decimal initialPrice,
            string priceFormula)
            : base(name, quality, quantity, added, sellIn, initialPrice, priceFormula)
        {
        }

        public DateOnly SellByDate { get; private set; }
    }
}
