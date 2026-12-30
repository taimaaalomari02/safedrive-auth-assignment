using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
    public class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 2525;
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string FromEmail { get; set; } = "noreply@safedrive.local";
        public string FromName { get; set; } = "SafeDrive";
    }
}
