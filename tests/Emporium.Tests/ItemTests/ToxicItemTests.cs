using Emporium.Items;

namespace Emporium.Tests.ItemTests
{
    public class ToxicItemTests
    {
        [Fact]
        public void ToxicItem_Constructor_Sets_Name_Correctly()
        {
            var addedName = "Rotten Milk";

            var item = new ToxicItem(
                name: addedName,
                quality: 14,
                quantity: 2,
                added: new DateOnly(2026, 01, 07),
                sellIn: 4,
                initialPrice: -2.2m,
                priceFormula: "p + q");

            Assert.Equal(addedName, item.Name);
        }

        [Fact]
        public void ToxicItem_Constructor_Sets_Quality_Correctly()
        {
            var addedQuality = 14;

            var item = new ToxicItem(
                name: "Rotten Milk",
                quality: addedQuality,
                quantity: 2,
                added: new DateOnly(2026, 01, 07),
                sellIn: 4,
                initialPrice: -2.2m,
                priceFormula: "p + q");

            Assert.Equal(addedQuality, item.Quality);
        }

        [Fact]
        public void ToxicItem_Constructor_Sets_Quantity_Correctly()
        {
            var addedQuantity = 2;

            var item = new ToxicItem(
                name: "Rotten Milk",
                quality: 14,
                quantity: addedQuantity,
                added: new DateOnly(2026, 01, 07),
                sellIn: 4,
                initialPrice: -2.2m,
                priceFormula: "p + q");

            Assert.Equal(addedQuantity, item.Quantity);
        }

        [Fact]
        public void ToxicItem_Constructor_Sets_AddedDate_Correctly()
        {
            var addedDate = new DateOnly(2026, 01, 07);

            var item = new ToxicItem(
                name: "Rotten Milk",
                quality: 14,
                quantity: 2,
                added: addedDate,
                sellIn: 4,
                initialPrice: -2.2m,
                priceFormula: "p + q");

            Assert.Equal(addedDate, item.Added);
        }

        [Fact]
        public void ToxicItem_Constructor_Sets_SellIn_Correctly()
        {
            var addedSellIn = 4;

            var item = new ToxicItem(
                name: "Rotten Milk",
                quality: 14,
                quantity: 2,
                added: new DateOnly(2026, 01, 07),
                sellIn: addedSellIn,
                initialPrice: -2.2m,
                priceFormula: "p + q");

            Assert.Equal(addedSellIn, item.SellIn);
        }

        [Fact]
        public void ToxicItem_Constructor_Sets_InitialPrice_Correctly()
        {
            var addedInitialPrice = -2.2m;

            var item = new ToxicItem(
                name: "Rotten Milk",
                quality: 14,
                quantity: 2,
                added: new DateOnly(2026, 01, 07),
                sellIn: 4,
                initialPrice: addedInitialPrice,
                priceFormula: "p + q");

            Assert.Equal(addedInitialPrice, item.InitialPrice);
        }

        public void ToxicItem_Constructor_Sets_PriceFormula_Correctly()
        {
            var addedPriceFormula = "p + q";

            var item = new ToxicItem(
                name: "Rotten Milk",
                quality: 14,
                quantity: 2,
                added: new DateOnly(2026, 01, 07),
                sellIn: 4,
                initialPrice: -2.2m,
                priceFormula: addedPriceFormula);

            Assert.Equal(addedPriceFormula, item.PriceFormula);
        }

        [Fact]
        public void ToxicItem_SetQualityToZero_Should_Throw_ArgumentOutOfRangeException()
        {
            var addedQuality = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new ToxicItem(
                    name: "Rotten Milk",
                    quality: addedQuality,
                    quantity: 14,
                    added: new DateOnly(2026, 01, 07),
                    sellIn: 4,
                    initialPrice: -2.2m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void ToxicItem_SetQualityTo70_Should_Throw_ArgumentOutOfRangeException()
        {
            var addedQuality = 70;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new ToxicItem(
                    name: "Rotten Milk",
                    quality: addedQuality,
                    quantity: 14,
                    added: new DateOnly(2026, 01, 07),
                    sellIn: 4,
                    initialPrice: -2.2m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void ToxicItem_SetQuantityToZero_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedQuantity = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new ToxicItem(
                    name: "Rotten Milk",
                    quality: 14,
                    quantity: addedQuantity,
                    added: new DateOnly(2026, 01, 07),
                    sellIn: 4,
                    initialPrice: -2.2m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void ToxicItem_SetSellInToZero_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedSellIn = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new ToxicItem(
                    name: "Rotten Milk",
                    quality: 14,
                    quantity: 2,
                    added: new DateOnly(2026, 01, 07),
                    sellIn: addedSellIn,
                    initialPrice: -2.2m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void ToxicItem_SetInitialPriceToOne_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedInitialPrice = 1;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new ToxicItem(
                    name: "Rotten Milk",
                    quality: 14,
                    quantity: 2,
                    added: new DateOnly(2026, 01, 07),
                    sellIn: 1,
                    initialPrice: addedInitialPrice,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void ToxicItem_SetPriceFormulaToEmptyString_Shoud_Throw_ArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new ToxicItem(
                    name: "Rotten Milk",
                    quality: 14,
                    quantity: 2,
                    added: new DateOnly(2026, 01, 07),
                    sellIn: 1,
                    initialPrice: 2,
                    priceFormula: string.Empty);
            });
        }
    }
}
