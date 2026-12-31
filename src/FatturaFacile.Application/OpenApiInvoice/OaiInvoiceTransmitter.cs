// <copyright file="OaiInvoiceTransmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>
/// Transmits a claimed invoice. Only a rate limit (429) is tried again later: after any other failure the service may hold
/// the document already, so it is never submitted twice without a person asking for it.
/// </summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="documents">The sales documents, to hold back the internal ones.</param>
public sealed class OaiInvoiceTransmitter(
    OaiStore store,
    OaiGatewayClient gateway,
    OaiInvoices invoices,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IRepository<Invoice> documents)
{
    private static readonly int[] BackoffSeconds = [30, 120, 600, 1800];

    /// <summary>Gets how long a claim is honoured before the transmission counts as interrupted.</summary>
    public static TimeSpan ClaimTimeout { get; } = TimeSpan.FromMinutes(10);

    /// <summary>Sends an invoice and saves the outcome.</summary>
    /// <param name="row">The tracked invoice, claimed and saved by the caller.</param>
    /// <param name="signatureUser">The user of the signature service; never stored.</param>
    /// <param name="signaturePassword">The password of the signature service; never stored.</param>
    /// <param name="queued">Whether a rate limited call is tried again by the worker.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The refusal, or <see langword="null"/> when the service accepted the invoice.</returns>
    public Task<OaiException?> TransmitAsync(OaiInvoice row, string? signatureUser, string? signaturePassword, bool queued, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return TransmitCoreAsync(row, signatureUser, signaturePassword, queued, cancellationToken);
    }

    private async Task<OaiException?> TransmitCoreAsync(OaiInvoice row, string? signatureUser, string? signaturePassword, bool queued, CancellationToken cancellationToken)
    {
        if (Guid.TryParse(row.LocalInvoiceId, out var localId)
            && await documents.AnyAsync(i => i.Id == localId && i.ExcludedFromSdi, cancellationToken).ConfigureAwait(false))
        {
            var internalDocument = new OaiException(422, "sdi_excluded", SdiErrors.InternalDocument);
            await invoices.FailAsync(row, internalDocument.Code, internalDocument.Message, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return internalDocument;
        }

        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        OaiGatewayTarget target;
        try
        {
            target = gateway.Open(setting);
        }
        catch (OaiException refusal)
        {
            await invoices.FailAsync(row, refusal.Code, refusal.Message, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return refusal;
        }

        row.Attempts++;
        var request = string.Equals(row.Country, OaiCountries.Italy, StringComparison.Ordinal)
            ? OaiGatewayRequest.SendItalianInvoice(row.XmlPayload ?? string.Empty, signatureUser, signaturePassword)
            : OaiGatewayRequest.SendInvoice(row.Country, JsonNode.Parse(row.RequestPayloadJson ?? "{}")!.AsObject());
        var reply = await gateway.TrySendAsync(target, request, cancellationToken).ConfigureAwait(false);
        OaiException? failure = null;
        if (reply.IsSuccess)
        {
            row.TransmittedAt = clock.UtcNow;
            row.ErrorCode = null;
            row.ErrorMessage = null;
            row.ClaimedAt = null;
            row.NextAttemptAt = null;
            var answer = reply.Record;
            if (string.Equals(row.State, OaiInvoiceStates.Queued, StringComparison.Ordinal) && OaiInvoiceStates.FromRemote(OaiText.Read(answer, "state")) is null)
            {
                // The service accepted it without telling a state: it must not be picked up again.
                answer["state"] = OaiInvoiceStates.New;
            }

            await invoices.ApplyAndRecordAsync(row, answer, OaiInvoiceEventSources.Api, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            failure = OaiErrors.FromReply(reply);
            if (queued && reply.Status == 429 && row.Attempts <= BackoffSeconds.Length)
            {
                row.ErrorCode = failure.Code;
                row.ErrorMessage = OaiText.Cut(reply.ErrorMessage, 2000);
                row.ClaimedAt = null;
                row.NextAttemptAt = clock.UtcNow.AddSeconds(BackoffSeconds[row.Attempts - 1]);
            }
            else
            {
                await invoices.FailAsync(row, failure.Code, reply.ErrorMessage, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return failure;
    }
}
