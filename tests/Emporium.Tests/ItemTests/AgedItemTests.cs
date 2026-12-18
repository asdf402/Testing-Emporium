using Emporium.Items;

namespace Emporium.Tests.ItemTests
{
    public class AgedItemTests
    {
        [Fact]
        public void AgedItem_Constructor_Sets_Name_Correctly()
        {
            var addedName = "Vintage Cheese";

            var item = new AgedItem(
                name: addedName,
                quality: 10,
                quantity: 5,
                added: new DateOnly(2026, 03, 07),
                sellIn: 4,
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedName, item.Name);
        }

        [Fact]
        public void AgedItem_Constructor_Sets_Quality_Correctly()
        {
            var addedQuality = 10;

            var item = new AgedItem(
                name: "Vintage Cheese",
                quality: addedQuality,
                quantity: 5,
                added: new DateOnly(2026, 03, 07),
                sellIn: 4,
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedQuality, item.Quality);
        }

        [Fact]
        public void AgedItem_Constructor_Sets_Quantity_Correctly()
        {
            var addedQuantity = 5;

            var item = new AgedItem(
                name: "Vintage Cheese",
                quality: 10,
                quantity: addedQuantity,
                added: new DateOnly(2026, 03, 07),
                sellIn: 4,
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedQuantity, item.Quantity);
        }

        [Fact]
        public void AgedItem_Constructor_Sets_AddedDate_Correctly()
        {
            var addedDate = new DateOnly(2026, 03, 07);

            var item = new AgedItem(
                name: "Vintage Cheese",
                quality: 10,
                quantity: 5,
                added: addedDate,
                sellIn: 4,
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedDate, item.Added);
        }

        [Fact]
        public void AgedItem_Constructor_Sets_SellIn_Correctly()
        {
            var addedSellIn = 4;

            var item = new AgedItem(
                name: "Vintage Cheese",
                quality: 10,
                quantity: 5,
                added: new DateOnly(2026, 03, 07),
                sellIn: addedSellIn,
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedSellIn, item.SellIn);
        }

        [Fact]
        public void AgedItem_Constructor_Sets_InitialPrice_Correctly()
        {
            var addedInitialPrice = 2.5m;

            var item = new AgedItem(
                name: "Vintage Cheese",
                quality: 10,
                quantity: 5,
                added: new DateOnly(2026, 03, 07),
                sellIn: 4,
                initialPrice: addedInitialPrice,
                priceFormula: "p + q");

            Assert.Equal(addedInitialPrice, item.InitialPrice);
        }

        [Fact]
        public void AgedItem_Constructor_Sets_PriceFormula_Correctly()
        {
            var addedPriceFormula = "p + q";

            var item = new AgedItem(
                name: "Vintage Cheese",
                quality: 10,
                quantity: 5,
                added: new DateOnly(2026, 03, 07),
                sellIn: 4,
                initialPrice: 2.5m,
                priceFormula: addedPriceFormula);

            Assert.Equal(addedPriceFormula, item.PriceFormula);
        }

        [Fact]
        public void AgedItem_SetNameToLowercase_Should_Throw_ArgumentException()
        {
            var addedName = "vintage Cheese";

            Assert.Throws<ArgumentException>(() =>
            {
                var item = new AgedItem(
                    name: addedName,
                    quality: 8,
                    quantity: 10,
                    added: new DateOnly(2026, 03, 07),
                    sellIn: 4,
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void AgedItem_SetQualityToZero_Should_Throw_ArgumentOutOfRangeException()
        {
            var addedQuality = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new AgedItem(
                    name: "Vintage Cheese",
                    quality: addedQuality,
                    quantity: 10,
                    added: new DateOnly(2026, 03, 07),
                    sellIn: 4,
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void AgedItem_SetQualityTo70_Should_Throw_ArgumentOutOfRangeException()
        {
            var addedQuality = 70;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new AgedItem(
                    name: "Vintage Cheese",
                    quality: addedQuality,
                    quantity: 10,
                    added: new DateOnly(2026, 03, 07),
                    sellIn: 4,
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void AgedItem_SetQuantityToZero_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedQuantity = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new AgedItem(
                    name: "Vintage Cheese",
                    quality: 10,
                    quantity: addedQuantity,
                    added: new DateOnly(2026, 03, 07),
                    sellIn: 4,
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void AgedItem_SetSellInToZero_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedSellIn = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new AgedItem(
                    name: "Vintage Cheese",
                    quality: 10,
                    quantity: 5,
                    added: new DateOnly(2026, 03, 07),
                    sellIn: addedSellIn,
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void AgedItem_SetInitialPriceToMinus1_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedInitialPrice = -10;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new AgedItem(
                    name: "Vintage Cheese",
                    quality: 10,
                    quantity: 5,
                    added: new DateOnly(2026, 03, 07),
                    sellIn: 3,
                    initialPrice: addedInitialPrice,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void AgedItem_SetPriceFormulaToEmptyString_Shoud_Throw_ArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new AgedItem(
                    name: "Vintage Cheese",
                    quality: 10,
                    quantity: 5,
                    added: new DateOnly(2026, 03, 07),
                    sellIn: 3,
                    initialPrice: 7,
                    priceFormula: string.Empty);
            });
        }
    }
}
