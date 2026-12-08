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

    /// <summary>Gets the environment of the API provider, one of <see cref="Sdi.SdiEnvironments.All"/>.</summary>
    public string SdiEnvironment { get; private set; } = Sdi.SdiEnvironments.Production;

    /// <summary>Gets the encrypted JSON of the API provider credentials.</summary>
    public string? SdiApiCredentials { get; private set; }

    /// <summary>Gets the encrypted secret that authenticates the provider webhook.</summary>
    public string? SdiWebhookSecret { get; private set; }

    /// <summary>Gets a value indicating whether outgoing files are signed by the channel.</summary>
    public bool SdiSignOutgoing { get; private set; }

    /// <summary>Gets when the channel was last read.</summary>
    public DateTime? SdiLastPollAt { get; private set; }

    /// <summary>Gets a value indicating whether the recipient address is registered with the revenue agency.</summary>
    public bool AdeTelematicAddressRegistered { get; private set; }

    /// <summary>Gets the day the digital conservation agreement of the revenue agency was accepted.</summary>
    public DateOnly? AdeConservationAgreementAt { get; private set; }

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

    /// <summary>
    /// Chooses the environment of the API provider.
    /// </summary>
    /// <param name="environment">One of <see cref="Sdi.SdiEnvironments.All"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="environment"/> is not supported.</exception>
    public void ChooseSdiEnvironment(string environment) =>
        SdiEnvironment = Sdi.SdiEnvironments.All.Contains(environment, StringComparer.Ordinal)
            ? environment
            : throw new ArgumentOutOfRangeException(nameof(environment), environment, "The SDI environment is not supported.");

    /// <summary>
    /// Stores the secrets of the API provider.
    /// </summary>
    /// <param name="encryptedCredentials">The credentials, already encrypted.</param>
    /// <param name="encryptedWebhookSecret">The webhook secret, already encrypted.</param>
    public void SetSdiProviderSecrets(string? encryptedCredentials, string? encryptedWebhookSecret)
    {
        SdiApiCredentials = encryptedCredentials;
        SdiWebhookSecret = encryptedWebhookSecret;
    }

    /// <summary>
    /// Records the choices about signing and the revenue agency services.
    /// </summary>
    /// <param name="signOutgoing">Whether the channel signs outgoing files.</param>
    /// <param name="telematicAddressRegistered">Whether the recipient address is registered.</param>
    /// <param name="conservationAgreementAt">The day the conservation agreement was accepted.</param>
    public void SetSdiCompliance(bool signOutgoing, bool telematicAddressRegistered, DateOnly? conservationAgreementAt)
    {
        SdiSignOutgoing = signOutgoing;
        AdeTelematicAddressRegistered = telematicAddressRegistered;
        AdeConservationAgreementAt = conservationAgreementAt;
    }

    /// <summary>
    /// Records that the channel has been read.
    /// </summary>
    /// <param name="at">The moment of the read.</param>
    public void RecordSdiPoll(DateTime at) => SdiLastPollAt = at;
}
