
namespace Emporium.Items
{
    public class LegendaryItem : Item
    {
        public LegendaryItem(
            string name,
            string suffix,
            int quality,
            int quantity,
            DateOnly added,
            int sellIn,
            decimal initialPrice,
            string priceFormula)
            : base(name, quality, quantity, added, sellIn, initialPrice, priceFormula)
        {
            this.Suffix = suffix;
        }

        public string Suffix { get; private set; }
    }
}
