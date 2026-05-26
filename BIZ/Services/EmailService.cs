using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BIZ.Services
{
    /// <summary>
    /// Servicio para el envío de correos electrónicos utilizando SMTP.
    /// </summary>
    public class EmailService
    {
        /// <summary>
        /// Servidor SMTP utilizado para el envío de correos.
        /// </summary>
        public string SmtpServer;

        /// <summary>
        /// Usuario de autenticación SMTP (normalmente el correo emisor).
        /// </summary>
        public string SmtpUser;

        /// <summary>
        /// Contraseña del usuario SMTP.
        /// </summary>
        public string SmtpPassword;

        /// <summary>
        /// Nombre que aparecerá como remitente en los correos enviados.
        /// </summary>
        public string SmtpSenderName;

        /// <summary>
        /// Puerto utilizado para la conexión SMTP.
        /// </summary>
        public int SmtpPort { get; private set; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="EmailService"/> con los parámetros de configuración SMTP.
        /// </summary>
        /// <param name="smptServer">Servidor SMTP.</param>
        /// <param name="smtpUser">Usuario SMTP.</param>
        /// <param name="smtpPassword">Contraseña SMTP.</param>
        /// <param name="smtpSenderName">Nombre del remitente.</param>
        /// <param name="smtpPort">Puerto SMTP.</param>
        public EmailService(string smptServer, string smtpUser, string smtpPassword, string smtpSenderName, int smtpPort)
        {
            SmtpServer = smptServer;
            SmtpUser = smtpUser;
            SmtpPassword = smtpPassword;
            SmtpSenderName = smtpSenderName;
            SmtpPort = smtpPort;
        }

        /// <summary>
        /// Último mensaje de error generado por el servicio.
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Envía un correo electrónico a una lista de destinatarios.
        /// </summary>
        /// <param name="titulo">Asunto del correo.</param>
        /// <param name="cuerpo">Cuerpo del mensaje.</param>
        /// <param name="destinatarios">Lista de direcciones de correo de los destinatarios.</param>
        /// <param name="esHTML">Indica si el cuerpo del mensaje es HTML. Por defecto es texto plano.</param>
        /// <returns>Devuelve <c>true</c> si el correo se envió correctamente; en caso contrario, <c>false</c>.</returns>
        /// <remarks>
        /// Si ocurre un error durante el envío, la propiedad <see cref="Error"/> contendrá el mensaje de error.
        /// </remarks>
        public async Task<bool> EnviarEmail(string titulo, string cuerpo, List<string> destinatarios, bool esHTML = false)
        {
            try
            {
                var mensaje = new MimeMessage();
                mensaje.From.Add(new MailboxAddress(SmtpSenderName, SmtpUser));
                if (destinatarios.Count > 0)
                {
                    foreach (var destinatario in destinatarios)
                    {
                        mensaje.To.Add(new MailboxAddress("", destinatario));
                    }
                    mensaje.Subject = titulo;
                    if (esHTML)
                    {
                        mensaje.Body = new TextPart() { Text = cuerpo };
                    }
                    else
                    {
                        mensaje.Body = new TextPart("HTML") { Text = cuerpo };
                    }
                    Error = "";
                    using (var client = new SmtpClient())
                    {
                        await client.ConnectAsync(SmtpServer);
                        await client.AuthenticateAsync(SmtpUser, SmtpPassword);
                        await client.SendAsync(mensaje);
                        await client.DisconnectAsync(true);
                    }
                    return true;
                }
                else
                {
                    Error = "La lista de destinatarios esta vacia";
                    return false;
                }

            }
            catch (Exception ex)
            {
                Error = ex.Message;
                return false;
            }
        }
    }
}
