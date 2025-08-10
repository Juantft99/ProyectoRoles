using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;
namespace ProyectoRoles.Models
{
    public class EnvioEmail : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            Console.WriteLine($"[EMAIL] Para: {email}\nAsunto: {subject}\nMensaje: {htmlMessage}");
            return Task.CompletedTask;
        }
    }
}
