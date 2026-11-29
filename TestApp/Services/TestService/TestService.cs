using DIAutowire.Attributes.Implementation;
using DIAutowire.Attributes.Interface;

namespace TestApp.Services.TestService;

/// <summary>
/// Jakiś tam se serwis
/// </summary>
[Autowire("jeden")]
[Adapter]
public partial class TestService
{
    /// <summary>
    /// Dokumentacja tej jebanej funkcji
    /// <param name="emerChuj">emer chujem jest</param>
    /// </summary>
    public async Task DoSomething(bool emerChuj)
    {
        Console.WriteLine("Jakaś tam domyślna implementacja blah blah blah...");
        await Task.CompletedTask;
    }
}