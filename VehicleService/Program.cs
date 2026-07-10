Console.WriteLine("================================");
Console.WriteLine("          CAR SERVICE");
Console.WriteLine("================================");
Console.WriteLine();

string ownerName = "Radek";
string carBrand = "Mercedes";
string carModel = "W211";
int productionYear = 2004;
int mileage = 320_000;

decimal partsCost = 800m;
decimal laborCost = 400m;
decimal totalCost = partsCost + laborCost;

Console.WriteLine($"Właściciel: {ownerName}");
Console.WriteLine($"Samochód: {carBrand} {carModel}");
Console.WriteLine($"Rok produkcji: {productionYear}");
Console.WriteLine($"Przebieg: {mileage} km");
Console.WriteLine($"Koszt części: {partsCost} zł");
Console.WriteLine($"Koszt robocizny: {laborCost} zł");
Console.WriteLine($"Łączny koszt: {totalCost} zł");
