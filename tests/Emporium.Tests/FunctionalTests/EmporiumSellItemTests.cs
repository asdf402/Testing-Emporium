using Emporium.Items;

namespace Emporium.Tests.FunctionalTests
{
    public class EmporiumSellItemTests
    {
        [Fact]
        public void SellItem_When_Toxic_Item_Is_Sold_On_Added_Date_Should_Throw_InvalidOperationException()
        {
            var emporium = new Emporium();
            var addedDate = new DateOnly(2024, 5, 3);

            var item = new ToxicItem(
                name: "Spoiled Milk",
                quality: 10,
                quantity: 9,
                added: addedDate,
                sellIn: 4,
                initialPrice: -2.5m,
                priceFormula: "p + q");

            emporium.Items.Add(item);
            Assert.Throws<InvalidOperationException>(() =>
                emporium.SellItem(item, 1, addedDate));
        }

        [Fact]
        public void SellItem_When_Toxic_Item_Is__Not_Sold_On_Added_Date_Is_Allowed()
        {
            var emporium = new Emporium();
            var addedDate = new DateOnly(2024, 5, 3);

            var item = new ToxicItem(
                name: "Spoiled Milk",
                quality: 10,
                quantity: 9,
                added: addedDate,
                sellIn: 4,
                initialPrice: -2.5m,
                priceFormula: "p + q");

            emporium.Items.Add(item);
            Assert.Throws<InvalidOperationException>(() =>
                emporium.SellItem(item, 1, new DateOnly(2024, 5, 4)));
        }

        [Fact]
        public void SellItem_When_Requested_Quantity_Is_Zero_Should_Throw_ArgumentOutOfRangeException()
        {
            var emporium = new Emporium();
            var addedDate = new DateOnly(2024, 5, 3);

            var item = new NormalItem(
                name: "Milk",
                quality: 10,
                quantity: 9,
                added: addedDate,
                sellIn: 4,
                initialPrice: -2.5m,
                priceFormula: "p + q");

            emporium.Items.Add(item);
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                emporium.SellItem(item, 0, addedDate));
        }

        [Fact]
        public void SellItem_Should_Lower_Quantity_Of_Sold_Item()
        {
            var emporium = new Emporium();
            var addedDate = new DateOnly(2024, 5, 3);

            var item = new NormalItem(
                name: "Milk",
                quality: 10,
                quantity: 9,
                added: addedDate,
                sellIn: 4,
                initialPrice: -2.5m,
                priceFormula: "p + q");

            emporium.Items.Add(item);
            emporium.SellItem(item, 2, addedDate);

            Assert.Equal(7, item.Quantity);
        }

        [Fact]
        public void SellItem_When_Requested_Quantity_Is_Bigger_Then_Stocked_Should_Throw_ArgumentOutOfRangeException()
        {
            var emporium = new Emporium();
            var addedDate = new DateOnly(2024, 5, 3);

            var item = new NormalItem(
                name: "Milk",
                quality: 10,
                quantity: 4,
                added: addedDate,
                sellIn: 4,
                initialPrice: -2.5m,
                priceFormula: "p + q");

            emporium.Items.Add(item);
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                emporium.SellItem(item, 6, addedDate));
        }
    }
}
