// <copyright file="SdiInvoiceTransmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.FiscalEngine.Xml;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Invoices;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Transmits a sales invoice to SDI. The invoice is claimed in a short transaction, so that two requests cannot send it
/// twice, the channel is called outside it and the outcome, success or failure, is committed before any error is
/// reported.
/// </summary>
/// <param name="stores">The records of a transmission.</param>
/// <param name="gateway">The channel.</param>
/// <param name="sequence">The progressive sequence.</param>
/// <param name="envelopes">The envelope recorder.</param>
/// <param name="events">The document events.</param>
/// <param name="preflight">The preventive XML pipeline of the fiscal engine.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a transmission.")]
public sealed class SdiInvoiceTransmitter(
    SdiTransmissionStores stores,
    ISdiGateway gateway,
    ISdiProgressiveSequence sequence,
    FpaEnvelopeRecorder envelopes,
    IDocumentEventRecorder events,
    XmlPreflightPipeline preflight,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    private const string PublicAdministrationFormat = "FPA12";
    private const string XmlField = "xml";
    private const string SchemaName = "fatturapa";

    /// <summary>
    /// Sends the invoice for the first time, or again after a failure. A file the channel never accepted keeps its name.
    /// </summary>
    /// <param name="source">The invoice as it is now.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The state of the invoice and its envelope.</returns>
    /// <exception cref="RequestValidationException">The invoice cannot be sent.</exception>
    /// <exception cref="UpstreamFailureException">The channel refused the file.</exception>
    public Task<SdiTransmissionOutcome> SendAsync(FatturaPaSource source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        EnsureEligible(source);
        return SendFirstAsync(source, cancellationToken);
    }

    /// <summary>
    /// Sends the corrected invoice of a rejected envelope under a new name and links the new envelope to the rejected one.
    /// </summary>
    /// <param name="rejected">The rejected envelope.</param>
    /// <param name="source">The invoice as it is now.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The state of the invoice and the new envelope.</returns>
    /// <exception cref="RequestValidationException">The invoice cannot be sent.</exception>
    /// <exception cref="UpstreamFailureException">The channel refused the file.</exception>
    public Task<SdiTransmissionOutcome> ResendAsync(FpaDocument rejected, FatturaPaSource source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rejected);
        ArgumentNullException.ThrowIfNull(source);
        EnsureEligible(source);
        EnsureMasterData(source);
        return TransmitAsync(source, rejected, cancellationToken);
    }

    private static void EnsureEligible(FatturaPaSource source)
    {
        if (!source.Profile.SendingEnabled)
        {
            throw SdiErrors.Invoice(["SDI transmission is disabled for this tenant."]);
        }

        if (source.ExcludedFromSdi)
        {
            throw SdiErrors.Invoice([SdiErrors.InternalDocument]);
        }

        var invoice = source.Invoice;
        if (!string.Equals(invoice.Jurisdiction, Invoice.JurisdictionItaly, StringComparison.Ordinal)
            || invoice.IsProforma
            || string.Equals(invoice.InvoiceType, InvoiceTypes.ChQrBill, StringComparison.Ordinal))
        {
            throw SdiErrors.Invoice(["Only Italian electronic invoices can be sent to SDI."]);
        }
    }

    private static RequestValidationException AlreadyTransmitted(SdiInvoiceMetadata metadata) =>
        SdiErrors.Invoice([SdiErrors.AlreadySent(metadata.SdiStatus).Message]);

    private void EnsureMasterData(FatturaPaSource source)
    {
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

    /// <summary>
    /// A public administration file is always checked against the official schema; the others go through the preventive
    /// pipeline of the fiscal engine, which can be switched off by configuration.
    /// </summary>
    /// <param name="format">The transmission format.</param>
    /// <param name="document">The file.</param>
    /// <exception cref="RequestValidationException">The file does not honour the schema.</exception>
    private void EnsureHonoursSchema(string format, string document)
    {
        var errors = string.Equals(format, PublicAdministrationFormat, StringComparison.Ordinal)
            ? FatturaPaSchemaValidator.Errors(document)
            : preflight.Check(SchemaName, document).Errors;
        if (errors.Count > 0)
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [XmlField] = errors });
        }
    }

    private async Task<SdiInvoiceMetadata?> FindMetadataAsync(Guid invoiceId, CancellationToken cancellationToken) =>
        (await stores.Metadata.ListAsync(m => m.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<SdiTransmissionOutcome> SendFirstAsync(FatturaPaSource source, CancellationToken cancellationToken)
    {
        var current = await FindMetadataAsync(source.Invoice.Id, cancellationToken).ConfigureAwait(false);
        if (current?.IsAlreadyTransmitted(clock.UtcNow) == true)
        {
            throw AlreadyTransmitted(current);
        }

        EnsureMasterData(source);
        return await TransmitAsync(source, rejected: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<SdiTransmissionOutcome> TransmitAsync(FatturaPaSource source, FpaDocument? rejected, CancellationToken cancellationToken)
    {
        var claim = await ClaimAsync(source, rejected is not null, cancellationToken).ConfigureAwait(false);
        var result = await gateway.SendAsync(source.Tenant, claim.FileName, claim.Xml, cancellationToken).ConfigureAwait(false);
        var envelope = await RecordAsync(rejected, source, claim, result, cancellationToken).ConfigureAwait(false);
        return result.Accepted
            ? new SdiTransmissionOutcome(claim.Metadata, envelope)
            : throw new UpstreamFailureException(SdiErrors.ProviderCode, result.Error ?? "The SDI channel refused the file.");
    }

    private async Task<SdiTransmissionClaim> ClaimAsync(FatturaPaSource source, bool resubmission, CancellationToken cancellationToken)
    {
        var invoice = source.Invoice;
        var tenantId = source.Tenant.Id;
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await sequence.LockAsync(tenantId, cancellationToken).ConfigureAwait(false);
            var existing = await FindMetadataAsync(invoice.Id, cancellationToken).ConfigureAwait(false);
            var taken = resubmission ? existing?.IsBeingSent(clock.UtcNow) : existing?.IsAlreadyTransmitted(clock.UtcNow);
            if (taken == true)
            {
                throw AlreadyTransmitted(existing!);
            }

            // After a rejection SDI wants a new name, or it answers 00002. A file it never accepted keeps its name.
            var reused = !resubmission && !string.Equals(existing?.SdiStatus, SdiInvoiceStatuses.Rejected, StringComparison.Ordinal)
                ? existing?.FileName
                : null;
            var fileName = reused
                ?? SdiFileNames.ForInvoice(source.Tenant, await sequence.NextAsync(tenantId, cancellationToken).ConfigureAwait(false));
            var xml = FatturaPaWriter.Build(source, SdiFileNames.ProgressiveOf(fileName));
            EnsureHonoursSchema(source.TransmissionFormat, xml);

            // Nothing is tracked before every check passed: a refused invoice leaves no pending change behind.
            var metadata = existing is null
                ? null
                : await stores.Metadata.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
            if (metadata is null)
            {
                metadata = new SdiInvoiceMetadata(invoice.Id);
                metadata.AssignTenant(invoice.TenantId);
                await stores.Metadata.AddAsync(metadata, cancellationToken).ConfigureAwait(false);
            }

            metadata.Claim(source.TransmissionFormat, fileName, clock.UtcNow);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return new SdiTransmissionClaim(metadata, fileName, xml);
        }
    }

    private async Task<FpaDocument> RecordAsync(
        FpaDocument? rejected,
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
            var envelope = await envelopes.RecordTransmissionAsync(source, claim.FileName, claim.Xml, result, cancellationToken).ConfigureAwait(false);
            if (rejected is not null)
            {
                envelope.LinkParent(rejected.Id);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return envelope;
        }
    }
}
