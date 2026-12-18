using Emporium.Items;

namespace Emporium.Tests.ItemTests
{
    public class LegendaryItemTests
    {
        [Fact]
        public void LegendaryItem_Constructor_Sets_Name_Correctly()
        {
            var addedName = "Loaf of Bread";

            var item = new LegendaryItem(
                name: addedName,
                suffix: "of Smiting +8",
                quality: 70,
                added: new DateOnly(2026, 03, 07),
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedName, item.Name);
        }

        [Fact]
        public void LegendaryItem_Constructor_Sets_SellIn_Correctly()
        {
            var addedSuffix = "of Smiting +8";

            var item = new LegendaryItem(
                name: "Loaf of Bread",
                suffix: addedSuffix,
                quality: 70,
                added: new DateOnly(2026, 03, 07),
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedSuffix, item.Suffix);
        }

        [Fact]
        public void LegendaryItem_Constructor_Sets_Quality_Correctly()
        {
            var addedQuality = 70;

            var item = new LegendaryItem(
                name: "Loaf of Bread",
                suffix: "of Smiting +8",
                quality: addedQuality,
                added: new DateOnly(2026, 03, 07),
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedQuality, item.Quality);
        }

        [Fact]
        public void LegendaryItem_Constructor_Sets_AddedDate_Correctly()
        {
            var addedDate = new DateOnly(2026, 03, 07);

            var item = new LegendaryItem(
                name: "Loaf of Bread",
                suffix: "of Smiting +8",
                quality: 70,
                added: addedDate,
                initialPrice: 2.5m,
                priceFormula: "p + q");

            Assert.Equal(addedDate, item.Added);
        }

        [Fact]
        public void LegendaryItem_Constructor_Sets_InitialPrice_Correctly()
        {
            var addedInitialPrice = 2.5m;

            var item = new LegendaryItem(
                name: "Loaf of Bread",
                suffix: "of Smiting +8",
                quality: 70,
                added: new DateOnly(2026, 03, 07),
                initialPrice: addedInitialPrice,
                priceFormula: "p + q");

            Assert.Equal(addedInitialPrice, item.InitialPrice);
        }

        [Fact]
        public void LegendaryItem_Constructor_Sets_PriceFormula_Correctly()
        {
            var addedPriceFormula = "p + q";

            var item = new LegendaryItem(
                name: "Loaf of Bread",
                suffix: "of Smiting +8",
                quality: 70,
                added: new DateOnly(2026, 03, 07),
                initialPrice: 2.5m,
                priceFormula: addedPriceFormula);

            Assert.Equal(addedPriceFormula, item.PriceFormula);
        }

        [Fact]
        public void LegendaryItem_SetQualityToZero_Should_Throw_ArgumentOutOfRangeException()
        {
            var addedQuality = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new LegendaryItem(
                    name: "Loaf of Bread",
                    suffix: "of Smiting +8",
                    quality: addedQuality,
                    added: new DateOnly(2026, 03, 07),
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void LegendaryItem_SetQualityTo70_Should_Throw_ArgumentOutOfRangeException()
        {
            var addedQuality = 70;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new LegendaryItem(
                    name: "Loaf of Bread",
                    suffix: "of Smiting +8",
                    quality: addedQuality,
                    added: new DateOnly(2026, 03, 07),
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void LegendaryItem_SetSellInToZero_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedSellIn = 0;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new LegendaryItem(
                    name: "Loaf of Bread",
                    suffix: "of Smiting +8",
                    quality: 70,
                    added: new DateOnly(2026, 03, 07),
                    initialPrice: 2.5m,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void LegendaryItem_SetInitialPriceToMinus1_Shoud_Throw_ArgumentOutOfRangeException()
        {
            var addedInitialPrice = -10m;

            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new LegendaryItem(
                    name: "Loaf of Bread",
                    suffix: "of Smiting +8",
                    quality: 70,
                    added: new DateOnly(2026, 03, 07),
                    initialPrice: addedInitialPrice,
                    priceFormula: "p + q");
            });
        }

        [Fact]
        public void LegendaryItem_SetPriceFormulaToEmptyString_Shoud_Throw_ArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var item = new LegendaryItem(
                    name: "Loaf of Bread",
                    suffix: "of Smiting +8",
                    quality: 70,
                    added: new DateOnly(2026, 03, 07),
                    initialPrice: 3m,
                    priceFormula: string.Empty);
            });
        }
    }
}
