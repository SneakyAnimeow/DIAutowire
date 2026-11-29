using DIAutowire.Attributes.Implementation;
using DIAutowire.Attributes.Interface;
using DIAutowire.Helpers;
using TestApp.Services.TestService;
using DIAutowire.Attributes.Method;

namespace TestApp.Services;

[Service]
[Autowire(ServiceLifetime.Singleton)]
public partial class SomeSingleton
{
    private readonly ITestService _testService;

    public SomeSingleton(ServiceResolver<ITestService> testServiceResolver)
    {
        // ehh skurywysn zapomniał XD
        _testService = testServiceResolver.ResolveScoped("jeden").Component;
        // _testService = testServiceResolver.Resolve("Jeden");
    }

    [Autorun]
    public void Init()
    {
        Console.WriteLine("SomeSingleton Initialized via Autorun!");
    }
}
