using DIAutowire.Attributes.Implementation;
using DIAutowire.Attributes.Method;
using DIAutowire.Attributes.Interface;

namespace TestApp.Services;

/// <summary>
/// This is a test service that will be autowired.
/// </summary>
[Autowire]
public partial class MyService
{
    /// <summary>
    /// Test Hello!
    /// </summary>
    /// <returns></returns>
    public string GetGreeting() => "Hello, World!";
    
    [Autorun]
    public void Init()
    {
        Console.WriteLine("MyService Initialized via method Autorun!");
    }

    [Autorun]
    public Task Run()
    {
        Console.WriteLine("MyService Run executed via class Autorun!");
        return Task.CompletedTask;
    }
}
