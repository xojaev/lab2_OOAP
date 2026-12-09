
namespace FootballTransfers;

public class Regulator
{
    public string Name { get; }
    public bool RegistrationEnabled { get; }

    public Regulator(
        string name,
        bool registrationEnabled = true)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Name is required.", nameof(name));

        Name = name;
        RegistrationEnabled = registrationEnabled;
    }

    public TransferStatus Register(Transfer transfer)
    {
        ArgumentNullException.ThrowIfNull(transfer);

        if (!RegistrationEnabled)
            return TransferStatus.Rejected;

        if (!transfer.Window.IsOpen(transfer.Date))
            return TransferStatus.Rejected;

        if (transfer.Status == TransferStatus.CANCELLED ||
            transfer.Status == TransferStatus.Rejected)
        {
            return TransferStatus.Rejected;
        }

        return TransferStatus.Registered;
    }
}
