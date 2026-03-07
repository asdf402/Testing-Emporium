namespace Emporium.Items
{
    public interface IItem
    {
        string Name { get; }

        int Quality { get; }

        int Quantity { get; }

        DateOnly Added { get; }

        decimal InitialPrice { get; }

        string PriceFormula { get; }

        int SellIn { get; }
    }
}
