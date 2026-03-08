
namespace Emporium.Items
{
    public class ToxicItem : PerishableItem
    {
        public ToxicItem(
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
    }
}
