using Emporium;
using Emporium.Items;

namespace Emporium.Tests.FunctionalTests
{
    public class EmporiumAddItemTests
    {
        [Fact]
        public void AddPerishableItem_Adds_NormalItem_When_Input_Is_Valid()
        {
            var emporium = new Emporium();

            emporium.AddPerishableItem(
                name: "Bread",
                quality: 10,
                quantity: 5,
                added: new DateOnly(2026, 3, 1),
                initialPrice: 2.5m,
                priceFormula: "p + q",
                sellIn: 4);

            var item = Assert.Single(emporium.Items);
            Assert.IsType<NormalItem>(item);
        }

        [Fact]
        public void AddPerishableItem_Adds_ToxicItem_When_Input_Is_Valid()
        {
            var emporium = new Emporium();

            emporium.AddPerishableItem(
                name: "Rotten Milk",
                quality: 10,
                quantity: 2,
                added: new DateOnly(2026, 4, 4),
                initialPrice: -3.2m,
                priceFormula: "p + q",
                sellIn: 1);

            var item = Assert.Single(emporium.Items);
            Assert.IsType<ToxicItem>(item);
        }

        [Fact]
        public void AddPerishableItem_Adds_AgedItem_When_Input_Is_Valid()
        {
            var emporium = new Emporium();

            emporium.AddPerishableItem(
                name: "Vintage Head",
                quality: 10,
                quantity: 2,
                added: new DateOnly(2000, 4, 4),
                initialPrice: 3.9m,
                priceFormula: "p + q",
                sellIn: 30);

            var item = Assert.Single(emporium.Items);
            Assert.IsType<AgedItem>(item);
        }

        [Fact]
        public void AddPerishableItem_Adds_LimitedItem_When_Input_Is_Valid()
        {
            var emporium = new Emporium();

            emporium.AddPerishableItem(
                name: "Limited Leg",
                quality: 10,
                quantity: 2,
                added: new DateOnly(2026, 4, 4),
                initialPrice: 3.9m,
                priceFormula: "p + q",
                sellIn: 300);

            var item = Assert.Single(emporium.Items);
            Assert.IsType<LimitedItem>(item);
        }

        [Fact]
        public void AddLegendaryItem_Adds_LegendaryItem_When_Input_Is_Valid()
        {
            var emporium = new Emporium();

            emporium.AddLegendaryItem(
                name: "Legendary Coffee",
                suffix: "of the Ancients",
                quality: 10,
                added: new DateOnly(1900, 4, 4),
                initialPrice: 3.9m,
                priceFormula: "p + q");

            var item = Assert.Single(emporium.Items);
            Assert.IsType<LegendaryItem>(item);
        }
    }
}
