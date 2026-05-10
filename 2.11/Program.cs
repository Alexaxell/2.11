namespace _2._11
{
    class Program
    {
        static async Task Main()
        {
            using var cts = new CancellationTokenSource(); var task = DoWorkAsync(cts.Token);
            // annulla dopo 2 secondi  
            cts.CancelAfter(2000);
            await task;
            Console.WriteLine("Operazione terminata con successo");
        }
        static async Task DoWorkAsync(CancellationToken token)
        {
            for (int i = 0; i < 100; i++)
            {
                token.ThrowIfCancellationRequested(); await Task.Delay(200);
            }
        }
    }
}    
