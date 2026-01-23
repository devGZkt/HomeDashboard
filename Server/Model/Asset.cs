public class Asset
{
    public int ID { get; set; }
    public string Symbol { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Quantity { get; set; }
    public string Currency { get; set; }
}

public enum AssetType
{
    Stock,
    Etf,
    Crypto,
    Commoditiy,
    BankAcc,
    Cash,
    RealEstate
}