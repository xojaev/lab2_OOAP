
using FootballTransfers;

var today = DateTime.UtcNow;

// Создание трансферного окна
var window = new TransferWindow(
    today.AddDays(-1),
    today.AddDays(1));

// Создание основных объектов
var regulator = new Regulator("League");

var buyingClub = new Club("North FC", "England");
var sellingClub = new Club("South FC", "England");

var representative = new ClubRepresentative(
    "Alex", buyingClub);

// Репозиторий и сервис
TransferRepository repository =
    new InMemoryTransferRepository();

var service = new TransferService(repository);
var controller = new Controller(service);

// Создание трансфера через представителя клуба
var playerWithClub = new Player(
    "Sam",
    sellingClub,
    new Contract("Active", today.AddYears(1)),
    25_000_000m);

playerWithClub.AcceptTerms(buyingClub, 20_000_000m);

var first = representative.SubmitTransfer(
    controller,
    playerWithClub,
    20_000_000m,
    today,
    window,
    regulator);

// Создание трансфера свободного агента
var freeAgent = new Player(
    "Chris",
    null,
    null,
    2_000_000m);

freeAgent.AcceptTerms(buyingClub, 0m);

var second = representative.SubmitTransfer(
    controller,
    freeAgent,
    0m,
    today,
    window,
    regulator);

// Создание слуха о трансфере через Scout и TransferFactory
var scout = new Scout("John");

var factory = new TransferFactory();

var rumorPlayer = new Player(
    "Michael",
    sellingClub,
    new Contract("Active", today.AddYears(1)),
    15_000_000m);

var rumorTransfer = scout.CreateNewTransfer(
    factory,
    rumorPlayer,
    buyingClub,
    sellingClub,
    12_000_000m);

// Расчёт комиссии
decimal fee = controller.CalculateFee(10_000_000m);

// Вывод результатов
Console.WriteLine("=== Registered transfers ===");

Console.WriteLine(
    $"{first.Player.Name}: {first.Status}");

Console.WriteLine(
    $"{second.Player.Name}: {second.Status}");

Console.WriteLine(
    $"Transfers in this window: {repository.GetByWindow(window).Count}");

Console.WriteLine();

Console.WriteLine("=== Scout and TransferFactory ===");

Console.WriteLine(
    $"Scout: {scout.Name}");

Console.WriteLine(
    $"Rumor player: {rumorTransfer.Player.Name}");

Console.WriteLine(
    $"Rumor status: {rumorTransfer.Status}");

Console.WriteLine();

Console.WriteLine("=== Fee calculation ===");

Console.WriteLine(
    $"Transfer sum: 10,000,000");

Console.WriteLine(
    $"Fee: {fee:N2}");
