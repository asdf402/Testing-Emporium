using Emporium.Items;

namespace Emporium.Tests.FunctionalTests
{
    public class EmporiumExportToCsvTests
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
        };

        [Fact]
        public void ExportToCsv_Returns_Correctly_Formatted_String()
        {
            var emporium = new Emporium();
            var csv = emporium.ExportToCsv(this.items);
            var expectedCsv = "Name,Quality,Quantity,Added,SellIn,InitialPrice,PriceFormula" + Environment.NewLine +
                              "Bread,4,5,2025-07-07,6,6.66,p * q" + Environment.NewLine;
            Assert.Equal(expectedCsv, csv);
        }

        [Fact]
        public void ExportToCsv_Should_Return_Empty_String_When_No_Item_Exist()
        {
            var emporium = new Emporium();

            var result = emporium.ExportToCsv(this.items);

            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void ExportToCsv_Should_Use_Dot_As_Decimal_Separator()
        {
            var emporium = new Emporium();

            var result = emporium.ExportToCsv(this.items);

            Assert.Contains("6.66", result);
        }
    }
}
