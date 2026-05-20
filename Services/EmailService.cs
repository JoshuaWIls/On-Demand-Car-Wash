using GreenCarWash.Services.Interfaces;
using System.Net;
using System.Net.Mail;

namespace GreenCarWash.Services
{
    /// <summary>
    /// Sends transactional emails via SMTP using System.Net.Mail.
    /// All SMTP settings are read from appsettings.json (SmtpSettings section).
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly IConfiguration    _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger        = logger;
        }

        public async Task SendWelcomeEmailAsync(string toEmail, string customerName)
        {
            var subject = "Welcome to GreenCarWash!";
            var body = BuildHtmlEmail(
                title:   "Welcome to GreenCarWash!",
                heading: $"Hi {customerName},",
                lines: new[]
                {
                    "Your account has been created successfully.",
                    "You can now book a car wash anytime, anywhere.",
                    "Thank you for joining GreenCarWash!"
                },
                color: "#2E75B6"
            );
            await SendAsync(toEmail, subject, body);
        }

        public async Task SendBookingConfirmationAsync(
            string toEmail, string customerName, int bookingId,
            decimal totalPrice, string location)
        {
            var subject = $"GreenCarWash — Booking #{bookingId} Confirmed";
            var body = BuildHtmlEmail(
                title:   "Booking Confirmed!",
                heading: $"Hi {customerName},",
                lines: new[]
                {
                    $"Your car wash booking <strong>#{bookingId}</strong> has been received.",
                    $"<strong>Location:</strong> {location}",
                    $"<strong>Total Price:</strong> ${totalPrice:F2}",
                    "We are finding a washer for you. You will be notified once a washer accepts.",
                    "Thank you for choosing GreenCarWash!"
                },
                color: "#2E75B6"
            );
            await SendAsync(toEmail, subject, body);
        }

        public async Task SendBookingAcceptedAsync(
            string toEmail, string customerName, string washerName, int bookingId)
        {
            var subject = $"GreenCarWash — Washer Assigned for Booking #{bookingId}";
            var body = BuildHtmlEmail(
                title:   "Washer On the Way!",
                heading: $"Hi {customerName},",
                lines: new[]
                {
                    $"Great news! Your booking <strong>#{bookingId}</strong> has been accepted.",
                    $"<strong>Your Washer:</strong> {washerName}",
                    "Your washer will arrive at the scheduled time.",
                    "Thank you for choosing GreenCarWash!"
                },
                color: "#1D6A2E"
            );
            await SendAsync(toEmail, subject, body);
        }

        public async Task SendBookingCompletedAsync(
            string toEmail, string customerName, int bookingId,
            decimal totalPrice, string? photoUrl = null)
        {
            var subject = $"GreenCarWash — Invoice for Booking #{bookingId}";

            var photoSection = !string.IsNullOrWhiteSpace(photoUrl)
                ? $"<div style='margin:16px 0;text-align:center;'>" +
                  $"<p style='font-size:14px;color:#555;margin-bottom:8px;'>Your washed car:</p>" +
                  $"<img src='{photoUrl}' alt='Washed Car' " +
                  $"style='max-width:100%;border-radius:8px;border:1px solid #eee;'/>" +
                  $"</div>"
                : "";

            var body = BuildHtmlEmail(
                title:   "Your Car is Clean!",
                heading: $"Hi {customerName},",
                lines: new[]
                {
                    $"Your booking <strong>#{bookingId}</strong> has been completed successfully.",
                    $"<strong>Amount Charged:</strong> ${totalPrice:F2}",
                    photoSection,
                    "We hope you love the results! Please leave a review.",
                    "Thank you for choosing GreenCarWash!"
                },
                color: "#1D6A2E"
            );
            await SendAsync(toEmail, subject, body);
        }

        public async Task SendBookingCancelledAsync(
            string toEmail, string customerName, int bookingId)
        {
            var subject = $"GreenCarWash — Booking #{bookingId} Cancelled";
            var body = BuildHtmlEmail(
                title:   "Booking Cancelled",
                heading: $"Hi {customerName},",
                lines: new[]
                {
                    $"Your booking <strong>#{bookingId}</strong> has been cancelled.",
                    "If a payment was made, a refund will be processed within 5-7 business days.",
                    "We hope to see you again soon!"
                },
                color: "#C55A11"
            );
            await SendAsync(toEmail, subject, body);
        }

        public async Task SendWasherNewBookingAlertAsync(
            string toEmail, string washerName, int bookingId, string location)
        {
            var subject = $"GreenCarWash — New Booking Available #{bookingId}";
            var body = BuildHtmlEmail(
                title:   "New Job Available!",
                heading: $"Hi {washerName},",
                lines: new[]
                {
                    $"A new car wash booking <strong>#{bookingId}</strong> is available near you.",
                    $"<strong>Location:</strong> {location}",
                    "Log in to accept this booking before another washer does."
                },
                color: "#2E75B6"
            );
            await SendAsync(toEmail, subject, body);
        }

        public async Task SendPaymentConfirmationAsync(
            string toEmail, string customerName, int bookingId,
            decimal amount, string stripePaymentIntentId)
        {
            var subject = $"GreenCarWash — Payment Confirmed for Booking #{bookingId}";
            var body = BuildHtmlEmail(
                title:   "Payment Successful",
                heading: $"Hi {customerName},",
                lines: new[]
                {
                    $"Your payment for booking <strong>#{bookingId}</strong> was successful.",
                    $"<strong>Amount Charged:</strong> ${amount:F2}",
                    $"<strong>Transaction ID:</strong> {stripePaymentIntentId}",
                    "Please keep this email as your payment receipt.",
                    "Thank you for choosing GreenCarWash!"
                },
                color: "#1D6A2E"
            );
            await SendAsync(toEmail, subject, body);
        }
        public async Task SendPaymentConfirmationToCustomerAsync(
    string toEmail, string customerName, int bookingId,
    decimal originalPrice, decimal discount, decimal amountCharged,
    string transactionId, string? promoCode)
{
    var subject = $"GreenCarWash — Payment Confirmed for Booking #{bookingId}";

    var promoLine = promoCode != null
        ? $"<strong>Promo Code:</strong> {promoCode} — You saved <strong>${discount:F2}</strong>"
        : "";

    var body = BuildHtmlEmail(
        title:   "Payment Confirmed!",
        heading: $"Hi {customerName},",
        lines: new[]
        {
            $"Your payment for booking <strong>#{bookingId}</strong> was successful.",
            $"<strong>Original Price:</strong> ${originalPrice:F2}",
            promoLine,
            $"<strong>Amount Charged:</strong> ${amountCharged:F2}",
            $"<strong>Transaction ID:</strong> {transactionId}",
            "Please keep this email as your payment receipt.",
            "Thank you for choosing GreenCarWash!"
        },
        color: "#1D6A2E"
    );
    await SendAsync(toEmail, subject, body);
}

public async Task SendPaymentConfirmationToWasherAsync(
    string toEmail, string washerName, int bookingId, decimal amountCharged)
{
    var subject = $"GreenCarWash — Payment Received for Booking #{bookingId}";
    var body = BuildHtmlEmail(
        title:   "Payment Received",
        heading: $"Hi {washerName},",
        lines: new[]
        {
            $"The customer has successfully paid for booking <strong>#{bookingId}</strong>.",
            $"<strong>Amount Paid:</strong> ${amountCharged:F2}",
            "Your earnings for this job have been recorded.",
            "Thank you for your great work!"
        },
        color: "#2E75B6"
    );
    await SendAsync(toEmail, subject, body);
}

        // ── Private Helpers ───────────────────────────────────────────────────

        private async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            var host      = _configuration["SmtpSettings:Host"]      ?? "smtp.gmail.com";
            var port      = int.Parse(_configuration["SmtpSettings:Port"] ?? "587");
            var username  = _configuration["SmtpSettings:Username"]  ?? "";
            var password  = _configuration["SmtpSettings:Password"]  ?? "";
            var fromEmail = _configuration["SmtpSettings:FromEmail"] ?? username;
            var fromName  = _configuration["SmtpSettings:FromName"]  ?? "GreenCarWash";

            try
            {
                using var client = new SmtpClient(host, port)
                {
                    Credentials    = new NetworkCredential(username, password),
                    EnableSsl      = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network
                };

                using var message = new MailMessage
                {
                    From       = new MailAddress(fromEmail, fromName),
                    Subject    = subject,
                    Body       = htmlBody,
                    IsBodyHtml = true
                };

                message.To.Add(toEmail);
                await client.SendMailAsync(message);
                _logger.LogInformation("[EMAIL] Sent '{Subject}' to {Email}", subject, toEmail);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[EMAIL] Failed to send '{Subject}' to {Email}", subject, toEmail);
            }
        }

        private static string BuildHtmlEmail(
            string title, string heading, string[] lines, string color = "#2E75B6")
        {
            var bodyLines = string.Join("", lines.Select(l =>
                $"<p style='margin:8px 0;font-size:15px;color:#333;'>{l}</p>"));

            return $@"
<!DOCTYPE html>
<html>
<head><meta charset='utf-8'></head>
<body style='font-family:Arial,sans-serif;background:#f4f4f4;margin:0;padding:0;'>
  <table width='100%' cellpadding='0' cellspacing='0'>
    <tr>
      <td align='center' style='padding:30px 0;'>
        <table width='600' cellpadding='0' cellspacing='0'
               style='background:#ffffff;border-radius:8px;
                      box-shadow:0 2px 8px rgba(0,0,0,0.1);overflow:hidden;'>
          <tr>
            <td style='background:{color};padding:28px 32px;'>
              <h1 style='margin:0;color:#ffffff;font-size:24px;'>{title}</h1>
              <p style='margin:4px 0 0;color:#e0e0e0;font-size:13px;'>GreenCarWash — On-Demand Car Wash</p>
            </td>
          </tr>
          <tr>
            <td style='padding:32px;'>
              <p style='margin:0 0 16px;font-size:16px;font-weight:bold;color:#222;'>{heading}</p>
              {bodyLines}
            </td>
          </tr>
          <tr>
            <td style='background:#f9f9f9;padding:16px 32px;border-top:1px solid #eee;'>
              <p style='margin:0;font-size:12px;color:#999;'>
                &copy; {DateTime.UtcNow.Year} GreenCarWash. All rights reserved.<br/>
                This is an automated email — please do not reply.
              </p>
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>";
        }
    }
}