
using System.Text.Json.Serialization;

namespace FootballTransfers;

public class TransferWindow
{
    public Guid Id { get; }
    public string Name { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }

    // Создание окна без указания названия
    public TransferWindow(DateTime startDate, DateTime endDate)
        : this(
            Guid.NewGuid(),
            "Unnamed",
            startDate,
            endDate)
    {
    }

    // Создание окна с названием
    public TransferWindow(
        string name,
        DateTime startDate,
        DateTime endDate)
        : this(
            Guid.NewGuid(),
            name,
            startDate,
            endDate)
    {
    }

    // Совместимость с прежним конструктором
    public TransferWindow(
        Guid id,
        DateTime startDate,
        DateTime endDate)
        : this(id, "Unnamed", startDate, endDate)
    {
    }

    // Конструктор для JSON
    [JsonConstructor]
    public TransferWindow(
        Guid id,
        string name,
        DateTime startDate,
        DateTime endDate)
    {
        if (id == Guid.Empty)
            throw new ArgumentException(
                "Window ID cannot be empty.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Window name is required.", nameof(name));

        if (endDate < startDate)
            throw new ArgumentException(
                "End date must not precede start date.",
                nameof(endDate));

        Id = id;
        Name = name;
        StartDate = startDate;
        EndDate = endDate;
    }

    public bool IsOpen(DateTime date)
    {
        return date >= StartDate && date <= EndDate;
    }
}
