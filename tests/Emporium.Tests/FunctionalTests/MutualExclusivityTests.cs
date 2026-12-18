using Emporium.Items;

namespace Emporium.Tests.FunctionalTests
{
    public class MutualExclusivityTests
    {
        [Fact]
        public void Create_VintageItem_With_Negative_Price_Should_Be_ToxicItem()
        {
            var emporium = new Emporium();

            emporium.AddPerishableItem(
                name: "Vintage Cheese",
                quality: 10,
                quantity: 5,
                added: new DateOnly(2026, 03, 07),
                initialPrice: -5m,
                priceFormula: "p + q",
                sellIn: 4);

            var item = Assert.Single(emporium.Items);
            Assert.IsType<ToxicItem>(item);
        }

        [Fact]
        public void Create_LimitedItem_With_Negative_Price_Should_Be_ToxicItem()
        {
            var emporium = new Emporium();

            emporium.AddPerishableItem(
                name: "Limited Ticket",
                quality: 10,
                quantity: 5,
                added: new DateOnly(2026, 03, 07),
                initialPrice: -50m,
                priceFormula: "p + q",
                sellIn: 4);

            var item = Assert.Single(emporium.Items);
            Assert.IsType<ToxicItem>(item);
        }
    }
}
