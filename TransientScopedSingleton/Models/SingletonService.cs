namespace TransientScopedSingleton.Services
{
    using TransientScopedSingleton.Interfaces;
    public class SingletonService:IServiceId
    {
        public string Id { get; } = Guid.NewGuid().ToString();
    }
}
