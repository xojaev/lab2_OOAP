namespace FootballTransfers;

public class Scout
{
    public string Name { get; }

    public Scout(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Scout name is required.", nameof(name));

        Name = name;
    }

    public Transfer CreateNewTransfer(
        TransferFactory factory,
        Player player,
        Club buyer,
        Club seller,
        decimal sum)
    {
        ArgumentNullException.ThrowIfNull(factory);

        return factory.CreateNewTransfer(
            player,
            buyer,
            seller,
            sum);
    }
}
