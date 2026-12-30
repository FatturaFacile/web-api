// <copyright file="GetOmniThreadComplianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="GetOmniThreadComplianceQuery"/>.</summary>
/// <param name="threads">The conversation rules.</param>
/// <param name="compliance">The compliance rules.</param>
/// <param name="register">The consent register.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="consents">The consents.</param>
public sealed class GetOmniThreadComplianceQueryHandler(OmniThreads threads, OmniCompliance compliance, OmniConsents register, IRepository<OmniMessagingAccount> accounts, IRepository<OmniContactConsent> consents)
    : IRequestHandler<GetOmniThreadComplianceQuery, OmniComplianceDto>
{
    private const string NotApplicable = "not_applicable";

    /// <inheritdoc/>
    public Task<OmniComplianceDto> Handle(GetOmniThreadComplianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? WarningKey(string reason)
    {
        var name = reason switch
        {
            "opted_out" => "opted_out_blocked",
            "ch_marketing_opt_in_required" or "it_marketing_opt_in_required" or "intl_marketing_opt_in_required" => "marketing_opt_in_required",
            "ch_no_relationship" or "it_no_relationship" or "intl_no_relationship" => "no_customer_relationship",
            "ch_not_mobile" or "it_not_mobile" => "invalid_mobile_number",
            "it_alias_spoofing_blocked" or "it_alias_unregistered" or "it_alias_unregistered_numeric_fallback" => "alias_not_registered",
            _ => null,
        };
        return name is null ? null : "omnichannel.compliance." + name;
    }

    private static string AliasStatus(OmniComplianceReport report, OmniMessagingAccount account)
    {
        var applies = report.Strategy is OmniItalianTelecomStrategy && OmniChannelTypes.IsSms(account.ChannelType) && !string.IsNullOrEmpty(account.AlphanumericSenderId);
        var registered = OmniItalianTelecomStrategy.IsAliasRegistered(account.AgcomAliasRegistrationCode) ? "registered" : "unregistered";
        return applies ? registered : NotApplicable;
    }

    private async Task<OmniComplianceDto> HandleCoreAsync(GetOmniThreadComplianceQuery request, CancellationToken cancellationToken)
    {
        var thread = await threads.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var key = OmniConsents.Key(thread.RecipientPhoneE164, thread.RecipientTelegramChatId);
        var stored = await consents.ListAsync(c => c.PhoneE164 == key, cancellationToken).ConfigureAwait(false);
        var shown = stored.OrderBy(c => c.ChannelType, StringComparer.Ordinal).Select(register.Present).ToList();
        var account = thread.AccountId is { } accountId ? await accounts.GetByIdAsync(accountId, cancellationToken).ConfigureAwait(false) : null;
        if (account is not { IsDeleted: false })
        {
            return new OmniComplianceDto { Jurisdiction = "INTL", Strategy = "generic", AliasStatus = NotApplicable, Consents = shown };
        }

        var relationship = thread.LinkedEntityId is not null || thread.LastInboundAt is not null;
        var utility = await compliance.CheckAsync(thread, account, isTransactional: true, relationship, cancellationToken).ConfigureAwait(false);
        var marketing = await compliance.CheckAsync(thread, account, isTransactional: false, relationship, cancellationToken).ConfigureAwait(false);
        var reasons = utility.Decision.Reason is { } reason ? utility.Decision.Warnings.Append(reason) : utility.Decision.Warnings;
        return new OmniComplianceDto
        {
            Jurisdiction = utility.Strategy.Jurisdiction,
            Strategy = utility.Strategy.Code,
            UtilityAllowed = utility.Decision.Allowed,
            MarketingAllowed = marketing.Decision.Allowed,
            OptedOut = utility.OptedOut,
            AliasStatus = AliasStatus(utility, account),
            Warnings = [.. reasons.Select(WarningKey).OfType<string>().Distinct(StringComparer.Ordinal)],
            Consents = shown,
        };
    }
}
