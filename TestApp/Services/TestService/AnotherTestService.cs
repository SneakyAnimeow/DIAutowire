using DIAutowire.Attributes.Implementation;

namespace TestApp.Services.TestService;

[Autowire("another")]
public partial class AnotherTestService : ITestService
{
    public Task DoSomething(bool emerChuj)
    {
        throw new NotImplementedException();
    }
}