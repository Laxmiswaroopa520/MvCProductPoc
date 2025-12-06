namespace TransientScopedSingleton.Services
{
    using TransientScopedSingleton.Interfaces;
    public class ScopedService:IServiceId
    {
        public string Id { get; } = Guid.NewGuid().ToString();
    }
}
