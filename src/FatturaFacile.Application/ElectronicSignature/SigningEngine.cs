// <copyright file="SigningEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// The ceremony of the recipients and the life of an envelope once it is sent (Laravel "SigningService" with the built-in "native"
/// provider): identity check, signature, refusal, routing to the next recipients, completion, expiry and reminders. The built-in
/// engine issues simple and advanced signatures: a recipient is identified by the personal link and, for the SMS method, by a
/// one-time code; the signature (typed, drawn or a click) and the evidence go to the audit trail. A qualified signature needs a
/// qualified trust service provider and is refused.
/// </summary>
/// <param name="store">The envelopes and recipients.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="storage">The document storage.</param>
/// <param name="mailer">The mail sender.</param>
/// <param name="secrets">The secrets of the recipients.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SigningEngine(
    SigningStore store,
    SignatureAuditTrail audit,
    SignatureStorage storage,
    SignatureMailer mailer,
    SigningSecrets secrets,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>Gets the current instant (UTC).</summary>
    public DateTime UtcNow => clock.GetUtcNow().UtcDateTime;

    /// <summary>Records that the recipient opened the document.</summary>
    /// <param name="link">The signing link.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task; the caller saves.</returns>
    public Task MarkViewedAsync(SigningLink link, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return MarkViewedCoreAsync(link, ip, userAgent, cancellationToken);
    }

    /// <summary>Starts the identity check of the recipient: sends the code for the SMS method, nothing for the others.</summary>
    /// <param name="link">The signing link.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check; the caller saves.</returns>
    public Task<SignatureChallengeDto> ChallengeAsync(SigningLink link, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return ChallengeCoreAsync(link, ip, userAgent, cancellationToken);
    }

    /// <summary>Signs for the recipient.</summary>
    /// <param name="link">The signing link.</param>
    /// <param name="input">What the recipient hands in.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; the caller saves.</returns>
    public Task<SignatureSignResultDto> SignAsync(SigningLink link, SigningInput input, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        ArgumentNullException.ThrowIfNull(input);
        return SignCoreAsync(link, input, ip, userAgent, cancellationToken);
    }

    /// <summary>The recipient declines to sign; the reason is mandatory and ends the envelope.</summary>
    /// <param name="link">The signing link.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="ip">The network address.</param>
    /// <param name="userAgent">The browser.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task; the caller saves.</returns>
    public Task DeclineAsync(SigningLink link, string? reason, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return DeclineCoreAsync(link, reason, ip, userAgent, cancellationToken);
    }

    /// <summary>Gives the link to the first recipients (all of them for parallel routing).</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task; the caller saves.</returns>
    public Task StartRoutingAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return ActivateNextAsync(envelope, cancellationToken);
    }

    /// <summary>Sends the link again to the recipients whose turn it is.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="actor">Who asked.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipients who were reminded; the caller saves.</returns>
    public Task<int> RemindPendingAsync(SignatureEnvelope envelope, SignatureAuditActor actor, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return RemindPendingCoreAsync(envelope, actor, cancellationToken);
    }

    /// <summary>Expires the envelope when its time is over.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the envelope expired now; the caller saves.</returns>
    public Task<bool> ExpireIfDueAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return ExpireIfDueCoreAsync(envelope, cancellationToken);
    }

    /// <summary>Requires the recipient to be able to sign now; an envelope that is past its expiry is closed first.</summary>
    /// <param name="link">The signing link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Exceptions.GoneException">The envelope expired or is closed.</exception>
    /// <exception cref="Domain.Exceptions.ConflictException">The recipient has signed or it is not the turn of the recipient.</exception>
    public Task EnsureCanActAsync(SigningLink link, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);
        return AssertCanActAsync(link.Envelope, link.Recipient, cancellationToken);
    }

    private static bool HasIdentityDocument(IReadOnlyDictionary<string, string> identity) =>
        identity.TryGetValue("id_document_type", out var type) && !string.IsNullOrWhiteSpace(type)
        && identity.TryGetValue("id_document_number", out var number) && !string.IsNullOrWhiteSpace(number);

    private async Task MarkViewedCoreAsync(SigningLink link, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        var (envelope, recipient) = (link.Envelope, link.Recipient);
        if (!SignatureEnvelopeStatuses.IsOpen(envelope.Status) || !SignatureRecipientStatuses.CanAct(recipient.Status) || recipient.ViewedAt is not null)
        {
            return;
        }

        recipient.ViewedAt = UtcNow;
        recipient.Status = SignatureRecipientStatuses.Viewed;
        store.Update(recipient);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.DocumentViewed,
            SignatureAuditActor.Recipient(recipient.Id, ip, userAgent),
            recipient.Id,
            metadata: null,
            envelope.OriginalSha256,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<SignatureChallengeDto> ChallengeCoreAsync(SigningLink link, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        var (envelope, recipient) = (link.Envelope, link.Recipient);
        await AssertCanActAsync(envelope, recipient, cancellationToken).ConfigureAwait(false);
        var result = recipient.AuthMethod switch
        {
            SignatureAuthMethods.EmailLink or SignatureAuthMethods.GraphometricTablet => new SignatureChallengeDto("none", ExpiresAt: null, Channel: null, SandboxCode: null),
            SignatureAuthMethods.SmsOtp => await secrets.SendCodeAsync(envelope, recipient, cancellationToken).ConfigureAwait(false),
            _ => throw SignatureErrors.AuthMethodNotSupported(),
        };
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.ChallengeSent,
            SignatureAuditActor.Recipient(recipient.Id, ip, userAgent),
            recipient.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["method"] = recipient.AuthMethod, ["channel"] = result.Channel, ["type"] = result.Type },
            documentSha256: null,
            cancellationToken).ConfigureAwait(false);
        return result;
    }

    private async Task<SignatureSignResultDto> SignCoreAsync(SigningLink link, SigningInput input, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        var (envelope, recipient) = (link.Envelope, link.Recipient);
        await AssertCanActAsync(envelope, recipient, cancellationToken).ConfigureAwait(false);
        if (!input.ConsentTerms || !input.ConsentLegal)
        {
            throw SignatureErrors.ConsentRequired();
        }

        var identity = input.Identity ?? new Dictionary<string, string>(StringComparer.Ordinal);
        if (string.Equals(envelope.RequiredLevel, SignatureLevels.Fea, StringComparison.Ordinal) && !HasIdentityDocument(identity))
        {
            throw SignatureErrors.IdentityDocumentRequired();
        }

        if (identity.Count > 0)
        {
            secrets.MergeIdentity(recipient, identity);
        }

        recipient.ConsentAt = UtcNow;
        store.Update(recipient);
        var actor = SignatureAuditActor.Recipient(recipient.Id, ip, userAgent);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.ConsentGiven,
            actor,
            recipient.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["recipient_name"] = recipient.FullName, ["consents"] = new[] { "terms", "legal_effect" } },
            documentSha256: null,
            cancellationToken).ConfigureAwait(false);
        try
        {
            VerifyIdentity(recipient, input.Otp);
        }
        catch (Domain.Exceptions.FieldRuleViolationException)
        {
            await FailChallengeAsync(envelope, recipient, actor, cancellationToken).ConfigureAwait(false);
            throw;
        }

        return await ApplySignedAsync(envelope, recipient, actor, input.SignatureData, input.SignatureMethod, cancellationToken).ConfigureAwait(false);
    }

    private async Task DeclineCoreAsync(SigningLink link, string? reason, string? ip, string? userAgent, CancellationToken cancellationToken)
    {
        var (envelope, recipient) = (link.Envelope, link.Recipient);
        await AssertCanActAsync(envelope, recipient, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw SignatureErrors.DeclineReasonRequired();
        }

        var now = UtcNow;
        recipient.Status = SignatureRecipientStatuses.Declined;
        recipient.DeclinedAt = now;
        recipient.DeclineReason = reason.Trim();
        store.Update(recipient);
        await store.CancelOpenAsync(envelope.Id, cancellationToken).ConfigureAwait(false);
        envelope.Status = SignatureEnvelopeStatuses.Declined;
        store.Update(envelope);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.RecipientDeclined,
            SignatureAuditActor.Recipient(recipient.Id, ip, userAgent),
            recipient.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["recipient_name"] = recipient.FullName, ["reason"] = recipient.DeclineReason },
            documentSha256: null,
            cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(envelope.Id, SignatureAuditEvents.EnvelopeDeclined, SignatureAuditActor.System, recipient.Id, metadata: null, documentSha256: null, cancellationToken).ConfigureAwait(false);
        await mailer.ToOwnerAsync("declined", envelope, recipient.FullName, recipient.DeclineReason, cancellationToken).ConfigureAwait(false);
    }

    private async Task<int> RemindPendingCoreAsync(SignatureEnvelope envelope, SignatureAuditActor actor, CancellationToken cancellationToken)
    {
        var count = 0;
        foreach (var recipient in await store.ActingAsync(envelope.Id, cancellationToken).ConfigureAwait(false))
        {
            if (!SignatureRecipientStatuses.CanAct(recipient.Status) || recipient.AccessTokenProtected is null)
            {
                continue;
            }

            await mailer.ToRecipientAsync("reminder", envelope, recipient, secrets.Unprotect(recipient.AccessTokenProtected), cancellationToken).ConfigureAwait(false);
            _ = await audit.RecordAsync(
                envelope.Id,
                SignatureAuditEvents.ReminderSent,
                actor,
                recipient.Id,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["recipient_name"] = recipient.FullName },
                documentSha256: null,
                cancellationToken).ConfigureAwait(false);
            count++;
        }

        if (count > 0)
        {
            envelope.LastReminderAt = UtcNow;
            store.Update(envelope);
        }

        return count;
    }

    private async Task<bool> ExpireIfDueCoreAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        if (!SignatureEnvelopeStatuses.IsOpen(envelope.Status) || envelope.ExpiresAt is not { } expires || expires > UtcNow)
        {
            return false;
        }

        envelope.Status = SignatureEnvelopeStatuses.Expired;
        store.Update(envelope);
        await store.CancelOpenAsync(envelope.Id, cancellationToken).ConfigureAwait(false);

        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.EnvelopeExpired,
            SignatureAuditActor.System,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["expires_at"] = expires.ToString("O", CultureInfo.InvariantCulture) },
            cancellationToken).ConfigureAwait(false);
        await mailer.ToOwnerAsync("expired", envelope, string.Empty, reason: null, cancellationToken).ConfigureAwait(false);
        return true;
    }

    private void VerifyIdentity(SignatureRecipient recipient, string? otp)
    {
        if (string.Equals(recipient.AuthMethod, SignatureAuthMethods.SmsOtp, StringComparison.Ordinal))
        {
            secrets.CheckCode(recipient, otp ?? string.Empty);
        }
        else if (!string.Equals(recipient.AuthMethod, SignatureAuthMethods.EmailLink, StringComparison.Ordinal)
            && !string.Equals(recipient.AuthMethod, SignatureAuthMethods.GraphometricTablet, StringComparison.Ordinal))
        {
            throw SignatureErrors.AuthMethodNotSupported();
        }
    }

    private async Task AssertCanActAsync(SignatureEnvelope envelope, SignatureRecipient recipient, CancellationToken cancellationToken)
    {
        if (await ExpireIfDueAsync(envelope, cancellationToken).ConfigureAwait(false))
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw SignatureErrors.EnvelopeExpired();
        }

        if (string.Equals(envelope.Status, SignatureEnvelopeStatuses.Expired, StringComparison.Ordinal))
        {
            throw SignatureErrors.EnvelopeExpired();
        }

        if (!SignatureEnvelopeStatuses.IsOpen(envelope.Status))
        {
            throw SignatureErrors.LinkClosed();
        }

        if (string.Equals(recipient.Status, SignatureRecipientStatuses.HasSigned, StringComparison.Ordinal))
        {
            throw SignatureErrors.AlreadySigned();
        }

        if (!SignatureRecipientStatuses.CanAct(recipient.Status))
        {
            throw SignatureErrors.NotYourTurn();
        }
    }

    private async Task FailChallengeAsync(SignatureEnvelope envelope, SignatureRecipient recipient, SignatureAuditActor actor, CancellationToken cancellationToken)
    {
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.ChallengeFailed,
            actor,
            recipient.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = "otp" },
            documentSha256: null,
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<SignatureSignResultDto> ApplySignedAsync(
        SignatureEnvelope envelope,
        SignatureRecipient recipient,
        SignatureAuditActor actor,
        string? signatureData,
        string signatureMethod,
        CancellationToken cancellationToken)
    {
        var engine = "native_" + envelope.RequiredLevel.ToLowerInvariant();
        recipient.Status = SignatureRecipientStatuses.HasSigned;
        recipient.SignedAt = UtcNow;
        recipient.SignatureMethod = signatureMethod + ":" + engine;
        recipient.SignatureData = string.IsNullOrEmpty(signatureData) || signatureData.Length > SignatureDefaults.MaxSignatureDataLength ? null : signatureData;
        recipient.OtpHash = null;
        store.Update(recipient);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.IdentityVerified,
            actor,
            recipient.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["method"] = recipient.AuthMethod,
                ["recipient_name"] = recipient.FullName,
                ["identity_check"] = recipient.AuthMethod,
                ["signature_method"] = signatureMethod,
                ["level"] = envelope.RequiredLevel,
                ["jurisdiction"] = envelope.Jurisdiction,
            },
            documentSha256: null,
            cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.RecipientSigned,
            actor,
            recipient.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["recipient_name"] = recipient.FullName,
                ["role"] = recipient.Role,
                ["method"] = engine,
                ["certificate_serial"] = null,
            },
            envelope.OriginalSha256,
            cancellationToken).ConfigureAwait(false);
        await AdvanceAsync(envelope, cancellationToken).ConfigureAwait(false);
        return new SignatureSignResultDto("signed", envelope.Status);
    }

    private async Task AdvanceAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        var acting = await store.ActingAsync(envelope.Id, cancellationToken).ConfigureAwait(false);
        if (acting.All(r => string.Equals(r.Status, SignatureRecipientStatuses.HasSigned, StringComparison.Ordinal)))
        {
            await CompleteAsync(envelope, cancellationToken).ConfigureAwait(false);
            return;
        }

        envelope.Status = SignatureEnvelopeStatuses.PartiallySigned;
        store.Update(envelope);
        await ActivateNextAsync(envelope, cancellationToken).ConfigureAwait(false);
    }

    private async Task ActivateNextAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        var open = (await store.ActingAsync(envelope.Id, cancellationToken).ConfigureAwait(false))
            .Where(r => !string.Equals(r.Status, SignatureRecipientStatuses.HasSigned, StringComparison.Ordinal))
            .ToList();
        if (open.Count == 0)
        {
            return;
        }

        var turn = string.Equals(envelope.RoutingMode, SignatureRoutingModes.Parallel, StringComparison.Ordinal)
            ? open
            : [.. open.Where(r => r.SigningOrder == open.Min(o => o.SigningOrder))];
        foreach (var recipient in turn.Where(r => string.Equals(r.Status, SignatureRecipientStatuses.Waiting, StringComparison.Ordinal)))
        {
            var token = recipient.AccessTokenProtected is null ? SignatureTokens.New() : secrets.Unprotect(recipient.AccessTokenProtected)!;
            recipient.AccessTokenProtected = secrets.Protect(token);
            recipient.AccessTokenHash = SignatureTokens.Hash(token);
            recipient.TokenExpiresAt = envelope.ExpiresAt;
            recipient.Status = SignatureRecipientStatuses.Pending;
            recipient.NotifiedAt = UtcNow;
            store.Update(recipient);
            await mailer.ToRecipientAsync("request", envelope, recipient, token, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CompleteAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        var content = await storage.WorkingAsync(envelope, cancellationToken).ConfigureAwait(false);
        var hash = SignatureDocuments.Sha256(content);
        var path = storage.DirectoryOf(envelope.Id) + "/signed." + SignatureDocuments.Extension(envelope.DocumentFormat);
        await storage.PutAsync(path, content, cancellationToken).ConfigureAwait(false);
        envelope.Status = SignatureEnvelopeStatuses.Completed;
        envelope.CompletedAt = UtcNow;
        envelope.SignedPath = path;
        envelope.SignedSha256 = hash;
        store.Update(envelope);
        _ = await audit.RecordAsync(
            envelope.Id,
            SignatureAuditEvents.EnvelopeSealed,
            SignatureAuditActor.System,
            recipientId: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["format"] = envelope.DocumentFormat },
            hash,
            cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(envelope.Id, SignatureAuditEvents.TimestampUnavailable, SignatureAuditActor.System, recipientId: null, metadata: null, hash, cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(envelope.Id, SignatureAuditEvents.EnvelopeCompleted, SignatureAuditActor.System, recipientId: null, metadata: null, hash, cancellationToken).ConfigureAwait(false);
        foreach (var recipient in await store.RecipientsAsync(envelope.Id, cancellationToken).ConfigureAwait(false))
        {
            await mailer.ToRecipientAsync("completed", envelope, recipient, token: null, cancellationToken).ConfigureAwait(false);
        }
    }
}
