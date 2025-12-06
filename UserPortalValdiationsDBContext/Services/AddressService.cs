using UserPortalValdiationsDBContext.Models;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Data;

namespace UserPortalValdiationsDBContext.Services
{
    public class AddressService : IAddressService
    {
        private readonly ApplicationDbContext _db;

        public AddressService(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<Address> GetAddressesByUserId(int userId) =>
            _db.Addresses.Where(a => a.UserId == userId).ToList();

        public Address GetAddressById(int id) => _db.Addresses.Find(id);

        public void AddAddress(Address address)
        {
            _db.Addresses.Add(address);
            _db.SaveChanges();
        }

        public void UpdateAddress(Address address)
        {
            var existing = _db.Addresses.Find(address.Id);
            if (existing != null)
            {
                existing.Line1 = address.Line1;
                existing.City = address.City;
                existing.State = address.State;
                existing.Pin = address.Pin;
                _db.Addresses.Update(existing);
                _db.SaveChanges();
            }
        }

        public void DeleteAddress(int id)
        {
            var addr = _db.Addresses.Find(id);
            if (addr != null)
            {
                _db.Addresses.Remove(addr);
                _db.SaveChanges();
            }
        }
    }
}
