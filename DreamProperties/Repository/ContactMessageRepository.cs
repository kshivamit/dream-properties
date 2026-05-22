
using DreamProperties.Context;
using DreamProperties.Models;

namespace DreamProperties.Repository
{
    public class ContactMessageRepository : IContactMessageRepository
    {
        private readonly AppDBContext _context;
        public ContactMessageRepository(AppDBContext context)
        {
            _context = context;
        }
        public async Task SaveContactMessages(ContactMessage contactMessage)
        {
            //await _context.SaveContactMessageAsync
            //    (contactMessage.Name, contactMessage.Phone, contactMessage.Email, 
            //    contactMessage.Subject, contactMessage.Message);
            if (contactMessage == null) {
                throw new ArgumentNullException(nameof(contactMessage));
            }
            _context.ContactMessage.Add(contactMessage);
            await _context.SaveChangesAsync();
        }
    }
}
