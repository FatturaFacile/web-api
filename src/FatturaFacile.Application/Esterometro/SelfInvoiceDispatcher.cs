// <copyright file="SelfInvoiceDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Transmits the file of a self-invoice to SDI (Laravel "SelfInvoiceSdiDispatcherService::dispatch"): the file is built and
/// validated, the VAT registers are posted, the file gets a new SDI name, the channel is called outside any transaction and the
/// outcome, success or failure, is committed before any error is reported. Do not call it inside a transaction.
/// </summary>
/// <param name="finalizer">The builder of the file.</param>
/// <param name="tenants">The company.</param>
/// <param name="gateway">The channel.</param>
/// <param name="sequence">The progressive sequence of the file names.</param>
/// <param name="envelopes">The envelope recorder.</param>
/// <param name="logs">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="logger">The logger.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a transmission.")]
public sealed class SelfInvoiceDispatcher(
    SelfInvoiceFinalizer finalizer,
    SelfInvoiceTenants tenants,
    ISdiGateway gateway,
    ISdiProgressiveSequence sequence,
    SelfInvoiceEnvelopeRecorder envelopes,
    IRepository<SelfInvoiceSdiLog> logs,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    ILogger<SelfInvoiceDispatcher> logger)
{
    private static readonly string[] Sendable =
    [
        SelfInvoiceStatuses.Draft,
        SelfInvoiceStatuses.Validated,
        SelfInvoiceStatuses.PendingSend,
        SelfInvoiceStatuses.RejectedNs,
        SelfInvoiceStatuses.FailedTransmission,
    ];

    /// <summary>Sends the self-invoice.</summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="BusinessRuleViolationException">The self-invoice was sent or cancelled, or its file is not valid.</exception>
    /// <exception cref="Exceptions.UpstreamFailureException">The channel refused the file.</exception>
    public Task DispatchAsync(SelfInvoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return Sendable.Contains(invoice.Status, StringComparer.Ordinal)
            ? DispatchCoreAsync(invoice, cancellationToken)
            : throw EsterometroErrors.InvalidStateTransition(invoice.Status, SelfInvoiceStatuses.SentToSdi);
    }

    private async Task<(string FileName, string Xml, string PreviousStatus)> PrepareAsync(SelfInvoice invoice, Domain.Platform.Tenant tenant, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await sequence.LockAsync(tenant.Id, cancellationToken).ConfigureAwait(false);
            var counter = await sequence.NextAsync(tenant.Id, cancellationToken).ConfigureAwait(false);
            var fileName = SdiFileNames.ForInvoice(tenant, counter);
            invoice.SdiProgressive = SdiFileNames.ProgressiveOf(fileName);
            await finalizer.ValidateAndBuildAsync(invoice, reconcileVat: true, cancellationToken).ConfigureAwait(false);
            var previous = invoice.Status;
            invoice.Status = SelfInvoiceStatuses.PendingSend;
            invoice.SdiStatus = SdiTransmissionStatuses.PendingSend;
            invoice.SdiFilename = fileName;
            invoice.SignedStoragePath = null;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return (fileName, invoice.XmlContent ?? string.Empty, previous);
        }
    }

    private async Task DispatchCoreAsync(SelfInvoice invoice, CancellationToken cancellationToken)
    {
        var tenant = await tenants.RequireAsync(cancellationToken).ConfigureAwait(false);
        var (fileName, xml, previousStatus) = await PrepareAsync(invoice, tenant, cancellationToken).ConfigureAwait(false);
        SdiSendResult result;
        try
        {
            result = await gateway.SendAsync(tenant, fileName, xml, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException failure)
        {
            result = new SdiSendResult(string.Empty, Identifier: null, failure.Message);
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await RecordOutcomeAsync(invoice, fileName, xml, previousStatus, result, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        if (!result.Accepted)
        {
            throw EsterometroErrors.SdiDispatchFailed(result.Error ?? "The SDI channel refused the file.");
        }
    }

    private async Task RecordOutcomeAsync(SelfInvoice invoice, string fileName, string xml, string previousStatus, SdiSendResult result, CancellationToken cancellationToken)
    {
        if (result.Identifier is { } identifier)
        {
            invoice.Status = SelfInvoiceStatuses.SentToSdi;
            invoice.SdiStatus = SdiTransmissionStatuses.SentToSdi;
            invoice.SdiIdentificativo = identifier.Length > 0 ? identifier : invoice.SdiIdentificativo;
            invoice.SentAt = clock.UtcNow;
            invoice.RejectedAt = null;
            invoice.RejectionCode = null;
            invoice.RejectionDescription = null;
            await logs.AddAsync(
                new SelfInvoiceSdiLog
                {
                    SelfInvoiceId = invoice.Id,
                    EventType = "SENT_TO_SDI",
                    FromStatus = previousStatus,
                    ToStatus = SelfInvoiceStatuses.SentToSdi,
                    SdiIdentificativo = identifier,
                    SdiFilename = fileName,
                    RawPayload = JsonSerializer.Serialize(new Dictionary<string, string?>(StringComparer.Ordinal) { ["provider"] = result.Provider, ["uuid"] = identifier }),
                },
                cancellationToken).ConfigureAwait(false);
        }
        else
        {
            invoice.Status = SelfInvoiceStatuses.FailedTransmission;
            invoice.SdiStatus = SdiTransmissionStatuses.FailedTransmission;
            invoice.RejectionDescription = result.Error;
            await logs.AddAsync(
                new SelfInvoiceSdiLog
                {
                    SelfInvoiceId = invoice.Id,
                    EventType = "TRANSMISSION_FAILED",
                    FromStatus = previousStatus,
                    ToStatus = SelfInvoiceStatuses.FailedTransmission,
                    SdiFilename = fileName,
                    ErrorDescription = result.Error,
                },
                cancellationToken).ConfigureAwait(false);
        }

        // The envelope is bookkeeping for the receipts: a failure to write it never turns an accepted transmission into a failed one.
        try
        {
            _ = await envelopes.RecordAsync(invoice, fileName, xml, result, cancellationToken).ConfigureAwait(false);
        }
        catch (IOException failure)
        {
            EsterometroLog.EnvelopeFailed(logger, failure, invoice.Id);
        }
    }
}
