using DreamProperties.Models;
using DreamProperties.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DreamProperties.Controllers
{
    public class HomeController : Controller
    {
        private readonly IContactMessageRepository _msgrepo;

        public HomeController(IContactMessageRepository contactMessageRepository)
        {
            _msgrepo = contactMessageRepository;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(string name, string phone, string email, string subject, string message)
        {
            var contactMessage = new ContactMessage
            {
                Name = name,
                Phone = phone,
                Email = email,
                Subject = subject,
                Message = message
            };

            await _msgrepo.SaveContactMessages(contactMessage);

            return Json(new {success = true, response = "Your message saved successfully."});
        }


        public IActionResult Privacy()
        {
            return View();
        }

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
