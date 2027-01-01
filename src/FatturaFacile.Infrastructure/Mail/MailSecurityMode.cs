// <copyright file="MailSecurityMode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>How the connection to the mail server is protected.</summary>
public enum MailSecurityMode
{
    /// <summary>The connection must be upgraded with STARTTLS (the default, normally port 587).</summary>
    StartTls = 0,

    /// <summary>TLS from the first byte (normally port 465).</summary>
    SslOnConnect = 1,

    /// <summary>STARTTLS when the server offers it, otherwise clear text.</summary>
    Auto = 2,

    /// <summary>Clear text, for a relay on the same host or private network only.</summary>
    None = 3,
}
