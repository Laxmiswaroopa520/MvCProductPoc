using System.Collections.Generic;
using System.Linq;
using UserPortalValdiationsDBContext.Data;
using UserPortalValdiationsDBContext.Interfaces;
using UserPortalValdiationsDBContext.Models;

namespace UserPortalValdiationsDBContext.Services
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _db;

        public ContactService(ApplicationDbContext db)
        {
            _db = db;
        }

        public List<ContactModel> GetAllContacts()
        {
            return _db.Contacts.ToList();
        }

        public void AddContact(ContactModel model)
        {
            _db.Contacts.Add(model);
            _db.SaveChanges();
        }
    }
}
