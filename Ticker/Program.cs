Console.WriteLine("Ticker App Started - Hot Reload Test");

var counter = 0;
var message = "Tick";

while (true)
{
    counter++;
    var result = Calculate(counter);
    
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message} #{counter} | Result: {result}");
    
    Thread.Sleep(2000);
}

int Calculate(int value)
{
    return value * 2; 
}