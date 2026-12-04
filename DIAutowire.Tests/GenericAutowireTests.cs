using DIAutowire.Attributes.Implementation;
using DIAutowire.Attributes.Interface;
using DIAutowire.Extensions;
using DIAutowire.Tests.Generics.Support;
using Microsoft.Extensions.DependencyInjection;

namespace DIAutowire.Tests.Generics;

public class GenericEntity
{
    public int Id { get; set; }
}

public class OtherGenericEntity
{
    public int Id { get; set; }
}

// A pre-existing interface the generic repository also implements.
public interface IEntityStore<TEntity>
    where TEntity : class
{
    TEntity? Find(int id);
}

// The declaration from the bug report: a generic partial class with a type constraint
// that also implements its own generic interface.
[Repository]
[Autowire(ServiceLifetime.Scoped)]
public partial class BaseRepository<TEntity> : IEntityStore<TEntity>
    where TEntity : class
{
    public TEntity? Find(int id) => default;

    public void Add(TEntity entity)
    {
    }
}

// A generic class with only [Autowire] should self-register as an open generic.
[Autowire(ServiceLifetime.Singleton)]
public class GenericCache<TEntity>
    where TEntity : class
{
}

// Generic class with several constraints.
[Service]
[Autowire(ServiceLifetime.Transient)]
public partial class ConstrainedService<TEntity, TKey>
    where TEntity : class, new()
    where TKey : struct
{
    public TEntity Create() => new();

    public TKey Key => default;
}

// Keyed open-generic registration.
[Repository]
[Autowire("entities", ServiceLifetime.Singleton)]
public partial class KeyedRepository<TEntity>
    where TEntity : class, new()
{
    public TEntity Create() => new();
}

// Pre-existing generic interface marked as a component; the implementation only
// has [Autowire], so it is registered against that open generic interface.
[Repository]
public interface IGenericComponentStore<TEntity>
    where TEntity : class
{
    TEntity? Get(int id);
}

[Autowire(ServiceLifetime.Transient)]
public class GenericComponentStore<TEntity> : IGenericComponentStore<TEntity>
    where TEntity : class
{
    public TEntity? Get(int id) => default;
}

// A generic class implementing a generated generic interface directly.
[Service]
public partial class GeneratedGenericService<TValue>
{
    public TValue? Value => default;
}

[Autowire(ServiceLifetime.Transient)]
public class GeneratedGenericServiceImplementation<TEntity> : IGeneratedGenericService<TEntity>
    where TEntity : class
{
    public TEntity? Value => default;
}

// Uses a type from a different namespace so the generated interface must inherit
// the using directive from this file to use the short type name.
[Service]
[Autowire(ServiceLifetime.Transient)]
public partial class ExternalTypeService
{
    public ExternalPayload Echo(ExternalPayload payload) => payload;
}

public class GenericAutowireTests
{
    [Fact]
    public void DIAutowire_RegistersOpenGenericRepository()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var repository = scope.ServiceProvider.GetService<IBaseRepository<GenericEntity>>();
        var otherRepository = scope.ServiceProvider.GetService<IBaseRepository<OtherGenericEntity>>();

        Assert.NotNull(repository);
        Assert.NotNull(otherRepository);
        Assert.IsType<BaseRepository<GenericEntity>>(repository);
        Assert.NotSame(repository, otherRepository);
    }

    [Fact]
    public void DIAutowire_OpenGenericRepositoryIsScoped()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var first = scope.ServiceProvider.GetService<IBaseRepository<GenericEntity>>();
        var second = scope.ServiceProvider.GetService<IBaseRepository<GenericEntity>>();

        Assert.NotNull(first);
        Assert.Same(first, second);
    }

    [Fact]
    public void DIAutowire_RegistersOpenGenericSelfService()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        var cache = provider.GetService<GenericCache<GenericEntity>>();

        Assert.NotNull(cache);
        Assert.IsType<GenericCache<GenericEntity>>(cache);
    }

    [Fact]
    public void DIAutowire_RegistersGenericServiceWithConstraints()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        var service = provider.GetService<IConstrainedService<GenericEntity, int>>();

        Assert.NotNull(service);
        Assert.IsType<ConstrainedService<GenericEntity, int>>(service);
    }

    [Fact]
    public void DIAutowire_RegistersKeyedOpenGenericService()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        var keyed = provider.GetKeyedService<IKeyedRepository<GenericEntity>>("entities");

        Assert.NotNull(keyed);
        Assert.IsType<KeyedRepository<GenericEntity>>(keyed);
        Assert.Null(provider.GetService<IKeyedRepository<GenericEntity>>());
    }

    [Fact]
    public void DIAutowire_GenericRepositoryImplementsUserInterface()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        var repository = scope.ServiceProvider.GetService<IBaseRepository<GenericEntity>>();

        Assert.NotNull(repository);
        Assert.IsAssignableFrom<IEntityStore<GenericEntity>>(repository);
    }

    [Fact]
    public void DIAutowire_RegistersAgainstPreExistingGenericComponentInterface()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        var store = provider.GetService<IGenericComponentStore<GenericEntity>>();

        Assert.NotNull(store);
        Assert.IsType<GenericComponentStore<GenericEntity>>(store);
    }

    [Fact]
    public void DIAutowire_RegistersGenericImplementationOfGeneratedInterface()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        var service = provider.GetService<IGeneratedGenericService<GenericEntity>>();

        Assert.NotNull(service);
        Assert.IsType<GeneratedGenericServiceImplementation<GenericEntity>>(service);

        // The class implementing the generated interface is only registered via it.
        Assert.Null(provider.GetService<GeneratedGenericServiceImplementation<GenericEntity>>());
    }

    [Fact]
    public void DIAutowire_GeneratedInterfaceInheritsUsingDirectives()
    {
        var services = new ServiceCollection();
        services.DIAutowire();
        var provider = services.BuildServiceProvider();

        var service = provider.GetService<IExternalTypeService>();

        Assert.NotNull(service);
        Assert.IsType<ExternalTypeService>(service);

        var payload = new ExternalPayload { Value = "payload" };
        Assert.Same(payload, service.Echo(payload));
    }
}
