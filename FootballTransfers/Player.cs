
using System.Text.Json.Serialization;

namespace FootballTransfers;

public class Player : Person
{
    public Club? CurrentClub { get; }
    public Contract? CurrentContract { get; }
    public decimal MarketValue { get; }

    public Guid? AcceptedBuyerId { get; private set; }
    public decimal? AcceptedPrice { get; private set; }

    // Обычное создание игрока
    public Player(
        string name,
        Club? currentClub,
        Contract? currentContract,
        decimal marketValue)
        : this(
            Guid.NewGuid(),
            name,
            currentClub,
            currentContract,
            marketValue,
            null,
            null)
    {
    }

    // Восстановление игрока из JSON
    [JsonConstructor]
    public Player(
        Guid id,
        string name,
        Club? currentClub,
        Contract? currentContract,
        decimal marketValue,
        Guid? acceptedBuyerId,
        decimal? acceptedPrice)
        : base(id, name)
    {
        if (marketValue < 0)
            throw new ArgumentOutOfRangeException(nameof(marketValue));

        if (acceptedPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(acceptedPrice));

        CurrentClub = currentClub;
        CurrentContract = currentContract;
        MarketValue = marketValue;

        AcceptedBuyerId = acceptedBuyerId;
        AcceptedPrice = acceptedPrice;
    }

    // Игрок принимает условия покупки
    public void AcceptTerms(Club buyingClub, decimal price)
    {
        ArgumentNullException.ThrowIfNull(buyingClub);

        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));

        AcceptedBuyerId = buyingClub.Id;
        AcceptedPrice = price;
    }

    // Проверка согласия игрока на конкретный трансфер
    public bool HasAcceptedTerms(Transfer transfer)
    {
        ArgumentNullException.ThrowIfNull(transfer);

        return AcceptedBuyerId == transfer.BuyingClub.Id
            && AcceptedPrice == transfer.Price;
    }

    public override string GetRole()
    {
        return "Player";
    }
}
