// <copyright file="OmniConsents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The consent register: what each recipient agreed to per channel family.</summary>
/// <param name="consents">The consents.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OmniConsents(IRepository<OmniContactConsent> consents, IDateTimeProvider clock, IMapper mapper)
{
    private const int ReasonLength = 255;

    /// <summary>Gets the key of a recipient in the register.</summary>
    /// <param name="phoneE164">The number.</param>
    /// <param name="telegramChatId">The Telegram chat.</param>
    /// <returns>The number, "tg:chat", or null.</returns>
    public static string? Key(string? phoneE164, string? telegramChatId) =>
        phoneE164 ?? (telegramChatId is null ? null : "tg:" + telegramChatId);

    /// <summary>Gets the tracked consent of a recipient.</summary>
    /// <param name="key">The recipient.</param>
    /// <param name="family">The channel family.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The consent, or null.</returns>
    public async Task<OmniContactConsent?> FindAsync(string key, string family, CancellationToken cancellationToken)
    {
        var rows = await consents.ListAsync(c => c.PhoneE164 == key && c.ChannelType == family, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : await consents.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records an opt-in; a new grant lifts an earlier opt-out. The change is not saved.</summary>
    /// <param name="input">The consent.</param>
    /// <param name="phoneE164">The normalized number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored or new consent.</returns>
    public Task<OmniContactConsent> RecordAsync(OmniConsentInput input, string phoneE164, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(phoneE164);
        return RecordCoreAsync(input, phoneE164, cancellationToken);
    }

    /// <summary>Opts a recipient out because they sent an opt-out keyword. The change is not saved.</summary>
    /// <param name="key">The recipient.</param>
    /// <param name="family">The channel family.</param>
    /// <param name="keyword">What they wrote.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task OptOutByKeywordAsync(string key, string family, string keyword, Guid? contactId, CancellationToken cancellationToken)
    {
        var stored = await FindAsync(key, family, cancellationToken).ConfigureAwait(false);
        var consent = stored ?? new OmniContactConsent { PhoneE164 = key, ChannelType = family };
        consent.ContactId ??= contactId;
        Revoke(consent, keyword, "inbound_keyword");
        if (stored is null)
        {
            await consents.AddAsync(consent, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            consents.Update(consent);
        }
    }

    /// <summary>Opts a tracked consent out: both opt-ins are removed. The change is not saved.</summary>
    /// <param name="consent">The consent.</param>
    /// <param name="reason">The reason.</param>
    public void OptOut(OmniContactConsent consent, string? reason)
    {
        ArgumentNullException.ThrowIfNull(consent);
        Revoke(consent, reason, "operator");
        consents.Update(consent);
    }

    /// <summary>Maps a consent.</summary>
    /// <param name="consent">The consent.</param>
    /// <returns>The view.</returns>
    public OmniConsentDto Present(OmniContactConsent consent) => mapper.Map<OmniConsentDto>(consent);

    private void Revoke(OmniContactConsent consent, string? reason, string source)
    {
        consent.UtilityOptIn = false;
        consent.MarketingOptIn = false;
        consent.OptedOutAt = clock.UtcNow;
        consent.OptOutReason = reason is { Length: > ReasonLength } ? reason[..ReasonLength] : reason;
        consent.ConsentSource = source;
        consent.RecordedAt = clock.UtcNow;
    }

    private async Task<OmniContactConsent> RecordCoreAsync(OmniConsentInput input, string phoneE164, CancellationToken cancellationToken)
    {
        var family = input.ChannelType!;
        var stored = await FindAsync(phoneE164, family, cancellationToken).ConfigureAwait(false);
        var consent = stored ?? new OmniContactConsent { PhoneE164 = phoneE164, ChannelType = family };
        consent.ContactId = input.ContactId ?? consent.ContactId;
        consent.UtilityOptIn = input.UtilityOptIn!.Value;
        consent.MarketingOptIn = input.MarketingOptIn!.Value;
        consent.ConsentSource = input.ConsentSource!;
        consent.RecordedAt = clock.UtcNow;
        if (consent.UtilityOptIn || consent.MarketingOptIn)
        {
            consent.OptedOutAt = null;
            consent.OptOutReason = null;
        }

        if (stored is null)
        {
            await consents.AddAsync(consent, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            consents.Update(consent);
        }

        return consent;
    }
}
