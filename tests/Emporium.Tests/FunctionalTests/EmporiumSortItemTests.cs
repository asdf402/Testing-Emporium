using Emporium.Items;

namespace Emporium.Tests.FunctionalTests
{
    public class EmporiumSortItemTests
    {
        private List<IItem> items = new List<IItem>()
        {
            new NormalItem(
                name: "Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                sellIn: 6,
                initialPrice: 6.66m,
                priceFormula: "p * q"),

            new AgedItem(
                name: "Vintage Leaf",
                quality: 14,
                quantity: 2,
                added: new DateOnly(1924, 1, 21),
                sellIn: 100,
                initialPrice: 300m,
                priceFormula: "p + q"),

            new NormalItem(
                name: "Milk",
                quality: 6,
                quantity: 15,
                added: new DateOnly(2024, 3, 17),
                sellIn: 61,
                initialPrice: 1.99m,
                priceFormula: "p * q + 2"),
        };

        [Fact]
        public void SortItem_Should_Sort_By_Name_Ascending()
        {
            var emporium = new Emporium();

            var result = emporium.SortItem(this.items, SortOption.Name, SortDirection.Ascending);

            Assert.Equal("Bread", result[0].Name);
            Assert.Equal("Milk", result[1].Name);
            Assert.Equal("Vintage Leaf", result[2].Name);
        }

        [Fact]
        public void SortItem_Should_Sort_By_Name_Descending()
        {
            var emporium = new Emporium();

            var result = emporium.SortItem(this.items, SortOption.Name, SortDirection.Descending);

            Assert.Equal("Vintage Leaf", result[2].Name);
            Assert.Equal("Milk", result[1].Name);
            Assert.Equal("Bread", result[0].Name);
        }

        [Fact]
        public void SortItem_Should_Sort_By_Quality_Ascending()
        {
            var emporium = new Emporium();

            var result = emporium.SortItem(this.items, SortOption.Quality, SortDirection.Ascending);

            Assert.Equal(4, result[0].Quality);
            Assert.Equal(6, result[1].Quality);
            Assert.Equal(14, result[2].Quality);
        }

        [Fact]
        public void SortItem_Should_Sort_By_Price_Ascending()
        {
            var emporium = new Emporium();

            var result = emporium.SortItem(this.items, SortOption.Price, SortDirection.Ascending);

            Assert.Equal(1.99m, result[0].InitialPrice);
            Assert.Equal(6.66m, result[1].InitialPrice);
            Assert.Equal(300m, result[2].InitialPrice);
        }

        [Fact]
        public void SortItem_Should_Sort_By_SellIn_Ascending()
        {
            var emporium = new Emporium();

            var result = emporium.SortItem(this.items, SortOption.SellIn, SortDirection.Ascending);

            Assert.Equal(2, result[0].SellIn);
            Assert.Equal(6, result[1].SellIn);
            Assert.Equal(61, result[2].SellIn);
        }
    }
}
