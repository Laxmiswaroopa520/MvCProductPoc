namespace TransientScopedSingleton.Services
{
    using TransientScopedSingleton.Interfaces;
    public class TransientService:IServiceId
    {
        public string Id { get; } = Guid.NewGuid().ToString();  //unique id
    }
}
