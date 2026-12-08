// <copyright file="Tenant.Sdi.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <content>
/// The SDI channel and certified mailbox of the tenant.
/// </content>
public sealed partial class Tenant
{
    /// <summary>Gets the SDI channel.</summary>
    public string? SdiChannel { get; private set; }

    /// <summary>Gets the SMTP host of the certified mailbox.</summary>
    public string? SdiPecSmtpHost { get; private set; }

    /// <summary>Gets the SMTP port.</summary>
    public int? SdiPecSmtpPort { get; private set; }

    /// <summary>Gets the IMAP host of the certified mailbox.</summary>
    public string? SdiPecImapHost { get; private set; }

    /// <summary>Gets the IMAP port.</summary>
    public int? SdiPecImapPort { get; private set; }

    /// <summary>Gets the user name of the certified mailbox.</summary>
    public string? SdiPecUsername { get; private set; }

    /// <summary>Gets the encrypted password of the certified mailbox.</summary>
    public string? SdiPecPassword { get; private set; }

    /// <summary>Gets the dedicated address SDI assigned.</summary>
    public string? SdiPecAddress { get; private set; }

    /// <summary>Gets when the first file left through the certified mailbox.</summary>
    public DateTime? SdiPecFirstSentAt { get; private set; }

    /// <summary>Gets the last SDI file progressive handed out.</summary>
    public int SdiFileCounter { get; }

    /// <summary>
    /// Chooses the SDI channel.
    /// </summary>
    /// <param name="channel">The channel.</param>
    public void ChooseSdiChannel(string? channel) => SdiChannel = Limit(channel, 30, nameof(channel));

    /// <summary>
    /// Sets the servers of the certified mailbox.
    /// </summary>
    /// <param name="smtpHost">The SMTP host.</param>
    /// <param name="smtpPort">The SMTP port.</param>
    /// <param name="imapHost">The IMAP host.</param>
    /// <param name="imapPort">The IMAP port.</param>
    public void ConfigureSdiPecServers(string? smtpHost, int? smtpPort, string? imapHost, int? imapPort)
    {
        SdiPecSmtpHost = Limit(smtpHost, 255, nameof(smtpHost));
        SdiPecSmtpPort = smtpPort;
        SdiPecImapHost = Limit(imapHost, 255, nameof(imapHost));
        SdiPecImapPort = imapPort;
    }

    /// <summary>
    /// Sets the login of the certified mailbox.
    /// </summary>
    /// <param name="username">The user name.</param>
    /// <param name="encryptedPassword">The password, already encrypted.</param>
    public void SetSdiPecLogin(string? username, string? encryptedPassword)
    {
        SdiPecUsername = Limit(username, 255, nameof(username));
        SdiPecPassword = encryptedPassword;
    }

    /// <summary>
    /// Records the state of the certified mail exchange with SDI.
    /// </summary>
    /// <param name="dedicatedAddress">The address SDI assigned.</param>
    /// <param name="firstSentAt">When the first file left.</param>
    public void RecordSdiPecState(string? dedicatedAddress, DateTime? firstSentAt)
    {
        SdiPecAddress = Limit(dedicatedAddress, 255, nameof(dedicatedAddress));
        SdiPecFirstSentAt = firstSentAt;
    }
}
