using Emporium.Items;

namespace Emporium.Tests.FunctionalTests
{
    public class EmporiumUpdateQualityTests
    {
        private Emporium emporium = new Emporium();

        private List<IItem> items = new List<IItem>()
        {
            new NormalItem(
                name: "Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                initialPrice: 6.66m,
                priceFormula: "p * q",
                sellIn: 6),

            new LegendaryItem(
                name: "Bread",
                suffix: "of the old times",
                quality: 70,
                added: new DateOnly(2025, 7, 7),
                initialPrice: 6.66m,
                priceFormula: "p * q"),

            new AgedItem(
                name: "Vintage Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                sellIn: 6,
                initialPrice: 6.66m,
                priceFormula: "p * q"),
        };

        private List<IItem> toxicItems = new List<IItem>()
        {
            new ToxicItem(
                name: "Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                sellIn: 6,
                initialPrice: -6.66m,
                priceFormula: "p * q"),

            new NormalItem(
                name: "Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                initialPrice: 6.66m,
                priceFormula: "p * q",
                sellIn: 6),

            new AgedItem(
                name: "Vintage Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                sellIn: 6,
                initialPrice: 6.66m,
                priceFormula: "p * q"),
        };

        private List<IItem> oneNormalItems = new List<IItem>()
        {
            new NormalItem(
                name: "Bread",
                quality: 1,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                initialPrice: 6.66m,
                priceFormula: "p * q",
                sellIn: 6),
        };

        private List<IItem> twoToxicItems = new List<IItem>()
        {
            new NormalItem(
                name: "Bread",
                quality: 1,
                quantity: 10,
                added: new DateOnly(2025, 7, 7),
                initialPrice: 6.66m,
                priceFormula: "p * q",
                sellIn: 6),

            new ToxicItem(
                name: "Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                sellIn: 6,
                initialPrice: -6.66m,
                priceFormula: "p * q"),

            new ToxicItem(
                name: "Bread",
                quality: 4,
                quantity: 5,
                added: new DateOnly(2025, 7, 7),
                sellIn: 6,
                initialPrice: -6.66m,
                priceFormula: "p * q"),
        };

        [Fact]
        public void UpdateQuality_Should_Decrease_NormalItem_Quality_By_One_Before_sellIn()
        {
            this.emporium.Items = this.items;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 8));

            Assert.Equal(3, this.emporium.Items[0].Quality);
        }

        [Fact]
        public void UpdateQuality_Should_Decrease_NormalItem_Quality_By_Two_After_sellIn()
        {
            this.emporium.Items = this.items;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 20));

            Assert.Equal(2, this.emporium.Items[0].Quality);
        }

        [Fact]
        public void UpdateQuality_Should_Increase_AgedItem_Quality_By_One_Before_sellIn()
        {
            this.emporium.Items = this.items;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 8));

            Assert.Equal(5, this.emporium.Items[2].Quality);
        }

        [Fact]
        public void UpdateQuality_Should_Decrease_AgedItem_Quality_By_One_After_sellIn()
        {
            this.emporium.Items = this.items;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 28));

            Assert.Equal(3, this.emporium.Items[2].Quality);
        }

        [Fact]
        public void UpdateQuality_Should_Not_Influence_LegendaryItem()
        {
            this.emporium.Items = this.items;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 28));

            Assert.Equal(70, this.emporium.Items[1].Quality);
        }

        [Fact]
        public void UpdateQuality_Should_Increase_ToxicItem_Quality_For_Each_Day()
        {
            this.emporium.Items = this.toxicItems;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 9));

            Assert.Equal(6, this.emporium.Items[0].Quality);
        }

        [Fact]
        public void UpdateQuality_Should_Decrease_NormalItem_Twice_As_Fast_When_One_Toxic_Item_Is_Contained()
        {
            this.emporium.Items = this.toxicItems;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 8));

            Assert.Equal(2, this.emporium.Items[1].Quality);
        }

        [Fact]
        public void UpdateQuality_Should_Make_AgedItem_Decrease_Like_Normal_Item_When_One_Toxic_Item_Is_Contained()
        {
            this.emporium.Items = this.oneNormalItems;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 8));

            Assert.Empty(this.emporium.Items);
        }

        [Fact]
        public void UpdateQuality_Should_Decrease_NormalItem_By_Four_When_Two_Toxic_Items_Are_Contained()
        {
            this.emporium.Items = this.twoToxicItems;

            this.emporium.UpdateQuality(new DateOnly(2025, 7, 8));

            Assert.Equal(6, this.emporium.Items[0].Quality);
        }
    }
}
