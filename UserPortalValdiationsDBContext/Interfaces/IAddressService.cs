// handles address CRUD
using UserPortalValdiationsDBContext.Models;


namespace UserPortalValdiationsDBContext.Services
{
    public interface IAddressService
    {
        List<Address> GetAddressesByUserId(int userId);
        Address GetAddressById(int id);
        void AddAddress(Address address);
        void UpdateAddress(Address address);
        void DeleteAddress(int id);
    }

}
