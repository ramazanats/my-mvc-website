using Microsoft.AspNetCore.Mvc;
using website.Services;

public class ContactController : Controller
{
    private readonly EmailService _emailService;

    public ContactController(EmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Send(string name, string email, string message)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
        {
            TempData["Error"] = "Lütfen tüm alanları doldurunuz.";
            return RedirectToAction("Index");
        }

        var subject = $"Site İletişim Formu - {name}";
        var body = $"<p><strong>Gönderen:</strong> {name} ({email})</p><p>{message}</p>";

        _ = _emailService.SendEmailAsync("cccmoonstarccc@gmail.com", subject, body);

        TempData["Success"] = "Mesajınız alındı. Teşekkürler!";
        return RedirectToAction("Index", "Home");
    }
}
