// <copyright file="MailOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Mail;

/// <summary>
/// The installation mail server (configuration section "Mail"). Mail is sent only when a host and a sender address are set;
/// otherwise every mailer keeps its behaviour without a transport.
/// </summary>
public sealed class MailOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Mail";

    /// <summary>Gets or sets the host name of the SMTP server; blank disables mail.</summary>
    public string? Host { get; set; }

    /// <summary>Gets or sets the port.</summary>
    public int Port { get; set; } = 587;

    /// <summary>Gets or sets how the connection is protected.</summary>
    public MailSecurityMode Security { get; set; } = MailSecurityMode.StartTls;

    /// <summary>Gets or sets the user name; blank sends without authentication.</summary>
    public string? Username { get; set; }

    /// <summary>Gets or sets the password. It is never logged.</summary>
    public string? Password { get; set; }

    /// <summary>Gets or sets the sender address.</summary>
    public string? FromAddress { get; set; }

    /// <summary>Gets or sets the sender name.</summary>
    public string FromName { get; set; } = "Fattura Facile";

    /// <summary>Gets or sets the seconds one step of the delivery may take.</summary>
    public int TimeoutSeconds { get; set; } = 15;

    /// <summary>
    /// Gets or sets the address of the web application the links of the messages point to. When blank, "App:FrontendUrl" and
    /// then "Reports:FrontendUrl" are used.
    /// </summary>
    public string? FrontendUrl { get; set; }

    /// <summary>Gets a value indicating whether a server is configured.</summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(Host);
}
