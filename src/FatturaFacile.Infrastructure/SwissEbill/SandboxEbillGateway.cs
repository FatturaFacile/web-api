// <copyright file="SandboxEbillGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// A deterministic simulator of the eBill network for development and tests: no outbound call is made.
/// </summary>
/// <remarks>
/// UID and IBAN: an odd last digit is an enrolled participant (UID: B2B, IBAN: B2C), an even one is not enrolled.
/// Email: "suspended" in the local part is suspended, "optin" is pending opt-in, "ebill" is an enrolled B2C user.
/// Participant id: any id with a valid Biller ID checksum is an enrolled B2B participant.
/// </remarks>
/// <param name="timeProvider">The clock driving the simulated lifecycle; the system clock when omitted.</param>
public sealed class SandboxEbillGateway(TimeProvider? timeProvider = null) : IEbillGateway
{
    private const int LatencyMs = 12;
    private const int SeedDigits = 14;
    private const int TransactionRandomLength = 12;
    private const string TransactionAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private readonly ConcurrentDictionary<string, SandboxTransaction> transactions = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, SandboxTransaction> submissions = new(StringComparer.Ordinal);
    private readonly TimeProvider clock = timeProvider ?? TimeProvider.System;

    /// <summary>
    /// Derives a stable, valid 17 digit participant id from a seed.
    /// </summary>
    /// <param name="seed">The seed.</param>
    /// <returns>The participant id.</returns>
    public static string ParticipantIdFor(string seed)
    {
        ArgumentNullException.ThrowIfNull(seed);
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(seed)));
        var digits = new string([.. hash.Where(char.IsAsciiDigit).Take(SeedDigits)]);
        var body = "41" + digits.PadRight(SeedDigits, '0');
        return body + (char)('0' + BillerIdValidator.CheckDigit(body));
    }

    /// <inheritdoc/>
    public Task<EbillConnectionResult> TestConnectionAsync(EbillGatewayTarget target, CancellationToken cancellationToken) =>
        Task.FromResult(new EbillConnectionResult(Reachable: true, Authenticated: true, LatencyMs, "Sandbox simulator ready", "sandbox"));

    /// <inheritdoc/>
    public Task<ParticipantRecord?> LookupParticipantAsync(EbillGatewayTarget target, ParticipantLookupCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        return Task.FromResult(criteria.Type switch
        {
            EbillLookupTypes.Uid => EndsWithOddDigit(criteria.Value)
                ? Enrolled(ParticipantIdFor(criteria.Value), EbillChannelTypes.B2bEnterprise, "Sandbox AG") with { Uid = criteria.Value }
                : null,
            EbillLookupTypes.Iban => EndsWithOddDigit(criteria.Value)
                ? Enrolled(ParticipantIdFor(criteria.Value), EbillChannelTypes.B2cPrivate, "Sandbox Private")
                : null,
            EbillLookupTypes.ParticipantId => BillerIdValidator.IsValid(criteria.Value)
                ? Enrolled(criteria.Value, EbillChannelTypes.B2bEnterprise, "Sandbox Participant")
                : null,
            EbillLookupTypes.Email => ByEmail(criteria.Value),
            _ => null,
        });
    }

    /// <inheritdoc />
    public Task<EbillReceipt> SubmitAsync(EbillGatewayTarget target, EbillSubmission submission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(submission);
        if (submissions.TryGetValue(submission.IdempotencyKey, out var known))
        {
            return Task.FromResult(new EbillReceipt(known.Id, known.SubmittedAt));
        }

        if (!IsWellFormed(submission.Xml))
        {
            throw new EbillGatewayException("The sandbox rejected a payload that is not well-formed XML.", 400, "schema_rejected");
        }

        if (!BillerIdValidator.IsValid(submission.BillerId))
        {
            throw new EbillGatewayException("The sandbox rejected an unknown biller id.", 403, "unknown_biller");
        }

        var id = "SBX-" + RandomNumberGenerator.GetString(TransactionAlphabet, TransactionRandomLength);
        var transaction = submissions.GetOrAdd(
            submission.IdempotencyKey,
            static (_, seed) => new SandboxTransaction(seed.Id, seed.SubmittedAt, seed.Recipient),
            (Id: id, SubmittedAt: clock.GetUtcNow().UtcDateTime, Recipient: submission.RecipientId));
        _ = transactions.TryAdd(transaction.Id, transaction);
        return Task.FromResult(new EbillReceipt(transaction.Id, transaction.SubmittedAt));
    }

    /// <inheritdoc />
    public Task RecallAsync(EbillGatewayTarget target, string transactionId, CancellationToken cancellationToken)
    {
        var transaction = Require(transactionId);
        if (Events(transaction).Any(n => string.Equals(n.Type, EbillNotificationTypes.Approved, StringComparison.Ordinal) || string.Equals(n.Type, EbillNotificationTypes.Rejected, StringComparison.Ordinal)))
        {
            throw new EbillGatewayException("The debtor already decided on this invoice.", 409, "already_decided");
        }

        transactions[transaction.Id] = transaction with { RecalledAt = clock.GetUtcNow().UtcDateTime };
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<EbillNotification>> FetchStatusAsync(EbillGatewayTarget target, string transactionId, CancellationToken cancellationToken) =>
        Task.FromResult(Events(Require(transactionId)));

    private static bool IsWellFormed(string xml)
    {
        try
        {
            _ = XDocument.Parse(xml);
            return true;
        }
        catch (XmlException)
        {
            return false;
        }
    }

    private static bool EndsWithOddDigit(string value)
    {
        var last = value.LastOrDefault(char.IsAsciiDigit);
        return last != default && int.IsOddInteger(last - '0');
    }

    private static ParticipantRecord Enrolled(string id, string channel, string name) => new(id, EbillParticipantStatuses.Enrolled, channel, name);

    private static ParticipantRecord? ByEmail(string email)
    {
        var at = email.IndexOf('@', StringComparison.Ordinal);
        var local = at > 0 ? email[..at] : email;
        string? status = null;
        if (local.Contains("suspended", StringComparison.OrdinalIgnoreCase))
        {
            status = EbillParticipantStatuses.Suspended;
        }
        else if (local.Contains("optin", StringComparison.OrdinalIgnoreCase))
        {
            status = EbillParticipantStatuses.PendingOptIn;
        }
        else if (local.Contains("ebill", StringComparison.OrdinalIgnoreCase))
        {
            status = EbillParticipantStatuses.Enrolled;
        }

        return status is null
            ? null
            : new ParticipantRecord(ParticipantIdFor(email), status, EbillChannelTypes.B2cPrivate, "Sandbox User", Uid: null, email);
    }

    private SandboxTransaction Require(string transactionId)
    {
        ArgumentNullException.ThrowIfNull(transactionId);
        return transactions.TryGetValue(transactionId, out var transaction)
            ? transaction
            : throw new EbillGatewayException($"Unknown sandbox transaction [{transactionId}].", 404, "unknown_transaction");
    }

    /// <summary>
    /// The last digit of the recipient decides: 9 the debtor rejects, 8 stays in the e-banking, otherwise approved.
    /// </summary>
    /// <param name="transaction">The simulated transaction.</param>
    /// <returns>The notifications emitted so far.</returns>
    private IReadOnlyList<EbillNotification> Events(SandboxTransaction transaction)
    {
        var id = transaction.Id;
        var submitted = transaction.SubmittedAt;
        if (transaction.RecalledAt is { } recalledAt)
        {
            return [new EbillNotification($"sbx-{id}-cancelled", EbillNotificationTypes.Cancelled, id, recalledAt)];
        }

        var elapsed = clock.GetUtcNow().UtcDateTime - submitted;
        var events = new List<EbillNotification>();
        if (elapsed >= TimeSpan.FromMinutes(1))
        {
            events.Add(new EbillNotification($"sbx-{id}-delivered", EbillNotificationTypes.Delivered, id, submitted.AddMinutes(1)));
        }

        if (elapsed < TimeSpan.FromMinutes(3) || (transaction.Recipient.Length > 0 && transaction.Recipient[^1] == '8'))
        {
            return events;
        }

        events.Add(transaction.Recipient.Length > 0 && transaction.Recipient[^1] == '9'
            ? new EbillNotification($"sbx-{id}-rejected", EbillNotificationTypes.Rejected, id, submitted.AddMinutes(3))
            {
                RejectionCode = "AMOUNT_MISMATCH",
                RejectionReason = "The amount does not match the order.",
            }
            : new EbillNotification($"sbx-{id}-approved", EbillNotificationTypes.Approved, id, submitted.AddMinutes(3))
            {
                ScheduledPaymentDate = DateOnly.FromDateTime(submitted.AddDays(5)),
            });
        return events;
    }
}
