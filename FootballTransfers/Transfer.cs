
using System.Text.Json.Serialization;

namespace FootballTransfers;

public class Transfer
{
    public Guid Id { get; }
    public Player Player { get; }
    public Club? SellingClub { get; }
    public Club BuyingClub { get; }
    public decimal Price { get; }
    public TransferStatus Status { get; private set; }
    public TransferWindow Window { get; }
    public DateTime Date { get; }

    // Основной конструктор трансфера
    public Transfer(
        Player player,
        Club? sellingClub,
        Club buyingClub,
        decimal price,
        DateTime date,
        TransferWindow window)
        : this(
            Guid.NewGuid(),
            player,
            sellingClub,
            buyingClub,
            price,
            TransferStatus.PendingApproval,
            window,
            date)
    {
    }

    // Конструктор для создания слуха через TransferFactory
    public Transfer(
        Player player,
        Club buyingClub,
        Club? sellingClub,
        decimal price,
        TransferStatus status)
        : this(
            Guid.NewGuid(),
            player,
            sellingClub,
            buyingClub,
            price,
            status,
            new TransferWindow(
                DateTime.UtcNow,
                DateTime.UtcNow),
            DateTime.UtcNow)
    {
    }

    // Конструктор для восстановления объекта из базы данных
    [JsonConstructor]
    public Transfer(
        Guid id,
        Player player,
        Club? sellingClub,
        Club buyingClub,
        decimal price,
        TransferStatus status,
        TransferWindow window,
        DateTime date)
    {
        if (id == Guid.Empty)
            throw new ArgumentException(
                "Transfer ID cannot be empty.", nameof(id));

        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(buyingClub);
        ArgumentNullException.ThrowIfNull(window);

        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price));

        Id = id;
        Player = player;
        SellingClub = sellingClub;
        BuyingClub = buyingClub;
        Price = price;
        Status = status;
        Window = window;
        Date = date;
    }

    // Изменение статуса трансфера
    public bool SetStatus(TransferStatus status)
    {
        if (Status == status)
            return false;

        bool validTransition = Status switch
        {
            TransferStatus.RUMOR =>
                status == TransferStatus.PendingApproval ||
                status == TransferStatus.AGREED ||
                status == TransferStatus.CANCELLED ||
                status == TransferStatus.Rejected ||
                status == TransferStatus.Registered,

            TransferStatus.PendingApproval =>
                status == TransferStatus.AGREED ||
                status == TransferStatus.CANCELLED ||
                status == TransferStatus.Rejected ||
                status == TransferStatus.Registered,

            TransferStatus.AGREED =>
                status == TransferStatus.Registered ||
                status == TransferStatus.CANCELLED ||
                status == TransferStatus.Rejected,

            _ => false
        };

        if (!validTransition)
            return false;

        Status = status;
        return true;
    }
}
