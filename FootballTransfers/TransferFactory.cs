
namespace FootballTransfers;

public class TransferFactory
{
    public Transfer CreateNewTransfer(
        Player player,
        Club buyer,
        Club seller,
        decimal sum)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(buyer);
        ArgumentNullException.ThrowIfNull(seller);

        return new Transfer(
            player,
            buyer,
            seller,
            sum,
            TransferStatus.RUMOR);
    }
}
