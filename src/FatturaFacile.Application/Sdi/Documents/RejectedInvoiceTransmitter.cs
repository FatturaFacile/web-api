// <copyright file="RejectedInvoiceTransmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Invoices;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Sends the corrected invoice of a rejected envelope again. The invoice is claimed in a short transaction, the channel
/// is called outside it and the outcome, success or failure, is committed before any error is reported.
/// </summary>
/// <param name="stores">The records of a transmission.</param>
/// <param name="gateway">The channel.</param>
/// <param name="sequence">The progressive sequence.</param>
/// <param name="envelopes">The envelope recorder.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a transmission.")]
public sealed class RejectedInvoiceTransmitter(
    SdiTransmissionStores stores,
    ISdiGateway gateway,
    ISdiProgressiveSequence sequence,
    FpaEnvelopeRecorder envelopes,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Sends the invoice and links the new envelope to the rejected one.
    /// </summary>
    /// <param name="rejected">The rejected envelope.</param>
    /// <param name="source">The invoice as it is now.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The new envelope.</returns>
    /// <exception cref="RequestValidationException">The invoice cannot be sent.</exception>
    /// <exception cref="UpstreamFailureException">The channel refused the file.</exception>
    public Task<FpaDocument> SendAsync(FpaDocument rejected, FatturaPaSource source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rejected);
        ArgumentNullException.ThrowIfNull(source);
        EnsureSendable(source);
        return SendCoreAsync(rejected, source, cancellationToken);
    }

    private static void EnsureHonoursSchema(string document)
    {
        var errors = FatturaPaSchemaValidator.Errors(document);
        if (errors.Count > 0)
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["xml"] = errors });
        }
    }

    private void EnsureSendable(FatturaPaSource source)
    {
        if (!source.Profile.SendingEnabled)
        {
            throw SdiErrors.Invoice(["SDI transmission is disabled for this tenant."]);
        }

        var invoice = source.Invoice;
        if (!string.Equals(invoice.Jurisdiction, Invoice.JurisdictionItaly, StringComparison.Ordinal)
            || invoice.IsProforma
            || string.Equals(invoice.InvoiceType, InvoiceTypes.ChQrBill, StringComparison.Ordinal))
        {
            throw SdiErrors.Invoice(["Only Italian electronic invoices can be sent to SDI."]);
        }

        List<string> errors = [.. SdiMasterDataRules.Errors(source)];
        if (string.Equals(gateway.ChannelFor(source.Tenant), SdiChannels.Pec, StringComparison.Ordinal))
        {
            errors.AddRange(SdiMasterDataRules.CertifiedMailErrors(source));
        }

        if (errors.Count > 0)
        {
            throw SdiErrors.Invoice(errors);
        }
    }

    private async Task<FpaDocument> SendCoreAsync(FpaDocument rejected, FatturaPaSource source, CancellationToken cancellationToken)
    {
        var claim = await ClaimAsync(source, cancellationToken).ConfigureAwait(false);
        var result = await gateway.SendAsync(source.Tenant, claim.FileName, claim.Xml, cancellationToken).ConfigureAwait(false);
        var revision = await RecordAsync(rejected, source, claim, result, cancellationToken).ConfigureAwait(false);
        return result.Accepted
            ? revision
            : throw new UpstreamFailureException(SdiErrors.ProviderCode, result.Error ?? "The SDI channel refused the file.");
    }

    private async Task<SdiTransmissionClaim> ClaimAsync(FatturaPaSource source, CancellationToken cancellationToken)
    {
        var invoice = source.Invoice;
        var tenantId = source.Tenant.Id;
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await sequence.LockAsync(tenantId, cancellationToken).ConfigureAwait(false);
            var existing = (await stores.Metadata.ListAsync(m => m.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (existing?.IsBeingSent(clock.UtcNow) == true)
            {
                throw SdiErrors.Invoice([SdiErrors.AlreadySent(existing.SdiStatus).Message]);
            }

            var metadata = existing is null
                ? null
                : await stores.Metadata.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
            if (metadata is null)
            {
                metadata = new SdiInvoiceMetadata(invoice.Id);
                metadata.AssignTenant(invoice.TenantId);
                await stores.Metadata.AddAsync(metadata, cancellationToken).ConfigureAwait(false);
            }

            // SDI refused the previous file: it wants a new name, or it answers 00002.
            var counter = await sequence.NextAsync(tenantId, cancellationToken).ConfigureAwait(false);
            var fileName = SdiFileNames.ForInvoice(source.Tenant, counter);
            var xml = FatturaPaWriter.Build(source, SdiFileNames.Encode(counter));
            EnsureHonoursSchema(xml);

            metadata.Claim(source.TransmissionFormat, fileName, clock.UtcNow);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return new SdiTransmissionClaim(metadata, fileName, xml);
        }
    }

    private async Task<FpaDocument> RecordAsync(
        FpaDocument rejected,
        FatturaPaSource source,
        SdiTransmissionClaim claim,
        SdiSendResult result,
        CancellationToken cancellationToken)
    {
        var invoice = source.Invoice;
        var log = new SdiOutboundLog(invoice.Id, result.Provider, result.Accepted ? SdiOutboundLog.Success : SdiOutboundLog.Failed);
        log.AssignTenant(invoice.TenantId);
        log.SetDetails(
            claim.FileName,
            result.Identifier,
            result.Accepted ? JsonSerializer.Serialize(new Dictionary<string, object>(StringComparer.Ordinal) { ["file_name"] = claim.FileName, ["accepted"] = true }) : null,
            result.Error);

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            if (result.Identifier is { } identifier)
            {
                claim.Metadata.RecordSent(identifier, claim.Xml, clock.UtcNow);
            }
            else
            {
                claim.Metadata.RecordFailure(claim.Xml);
            }

            await stores.Logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
            Dictionary<string, object?> payload = result.Accepted
                ? new(StringComparer.Ordinal) { ["sdi_uuid"] = result.Identifier, ["file_name"] = claim.FileName }
                : new(StringComparer.Ordinal) { ["error"] = result.Error };
            await events.RecordAsync(DocumentTypes.Invoice, invoice.Id, result.Accepted ? "sent_to_sdi" : "sdi_send_failed", payload, cancellationToken)
                .ConfigureAwait(false);
            var revision = await envelopes.RecordTransmissionAsync(source, claim.FileName, claim.Xml, result, cancellationToken).ConfigureAwait(false);
            revision.LinkParent(rejected.Id);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return revision;
        }
    }
}
