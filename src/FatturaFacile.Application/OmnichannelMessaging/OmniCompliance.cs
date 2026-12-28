// <copyright file="OmniCompliance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Asks the telecom strategy of a recipient whether a message may leave through an account.</summary>
/// <param name="consents">The consent register.</param>
/// <param name="accounts">The account rules.</param>
/// <param name="country">The company country.</param>
/// <param name="options">The deployment settings.</param>
public sealed class OmniCompliance(OmniConsents consents, OmniAccounts accounts, OmniTenantCountry country, IOptions<OmnichannelOptions> options)
{
    /// <summary>Evaluates a message to the customer of a conversation.</summary>
    /// <param name="thread">The conversation.</param>
    /// <param name="account">The account that would send.</param>
    /// <param name="isTransactional">Whether the message is utility or authentication.</param>
    /// <param name="hasRelationship">Whether there is an existing customer relationship.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The strategy, its verdict and whether the customer opted out.</returns>
    public Task<OmniComplianceReport> CheckAsync(OmniConversationThread thread, OmniMessagingAccount account, bool isTransactional, bool hasRelationship, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(thread);
        ArgumentNullException.ThrowIfNull(account);
        return CheckCoreAsync(thread, account, isTransactional, hasRelationship, cancellationToken);
    }

    private async Task<OmniComplianceReport> CheckCoreAsync(OmniConversationThread thread, OmniMessagingAccount account, bool isTransactional, bool hasRelationship, CancellationToken cancellationToken)
    {
        var phone = OmniChannelTypes.IsTelegram(account.ChannelType) ? null : thread.RecipientPhoneE164;
        var key = OmniConsents.Key(thread.RecipientPhoneE164, thread.RecipientTelegramChatId);
        var consent = key is null ? null : await consents.FindAsync(key, OmniChannelTypes.Family(account.ChannelType), cancellationToken).ConfigureAwait(false);
        var strategy = OmniTelecomStrategies.Resolve(phone, await country.GetAsync(cancellationToken).ConfigureAwait(false));
        var numeric = accounts.Credentials(account).GetValueOrDefault(OmniCredentialKeys.NumericSender) ?? options.Value.CertifiedNumericSender;
        var context = new OmniComplianceContext(
            phone,
            account.ChannelType,
            isTransactional,
            consent?.UtilityOptIn ?? false,
            consent?.MarketingOptIn ?? false,
            consent?.OptedOutAt is not null,
            hasRelationship)
        {
            AlphanumericSenderId = account.AlphanumericSenderId,
            AgcomRegistrationCode = account.AgcomAliasRegistrationCode,
            CertifiedNumericSender = numeric,
        };
        return new OmniComplianceReport(strategy, strategy.Evaluate(context), context.OptedOut);
    }
}
