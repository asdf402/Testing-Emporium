
namespace Emporium.Items
{
    public class NormalItem : PerishableItem
    {
        public NormalItem(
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
