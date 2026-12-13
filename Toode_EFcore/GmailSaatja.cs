using System;
using System.Collections.Generic;
using System.Text;
using global::Tooded_EFCore;
using System.Net;
using System.Net.Mail;

namespace Tooded_EFCore;


    public class GmailSaatja : IEmailSaatja
    {
        public void Saada(string saaja, string teema, string sisu, string manusFail)
        {
            string saatja = Environment.GetEnvironmentVariable("damianrud257@gmail.com") ?? "";
            string rakenduseParool = Environment.GetEnvironmentVariable("fwvd zvea tqjl vudz") ?? "";

            if (string.IsNullOrWhiteSpace(saatja) ||
                string.IsNullOrWhiteSpace(rakenduseParool))
            {
                throw new InvalidOperationException("E-posti saatmine pole seadistatud.");
            }

            using var kiri = new MailMessage(saatja, saaja, teema, sisu);
            kiri.Attachments.Add(new Attachment(manusFail));

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(saatja, rakenduseParool),
                EnableSsl = true
            };

            smtp.Send(kiri);
        }
    }
