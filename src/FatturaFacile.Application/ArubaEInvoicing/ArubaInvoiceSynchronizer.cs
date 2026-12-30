// <copyright file="ArubaInvoiceSynchronizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Aligns the company with Aruba. The issued invoices that wait for a final state read their state and notifications; the invoices Aruba
/// received for the company (found by its VAT number or fiscal code) are copied as transmissions with their file, ready to be imported.
/// Nothing is imported automatically: that is a decision of the user.
/// </summary>
/// <param name="gateway">The Aruba gateway.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The company of the request.</param>
/// <param name="refresher">Reads the state of an invoice.</param>
/// <param name="recorder">Stores the notifications.</param>
/// <param name="storage">The file storage.</param>
/// <param name="configurations">The configuration of the company.</param>
/// <param name="clock">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a synchronisation.")]
public sealed class ArubaInvoiceSynchronizer(
    IArubaGateway gateway,
    IRepository<ArubaTransmission> transmissions,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ArubaTransmissionRefresher refresher,
    ArubaNotificationRecorder recorder,
    ArubaFileStorage storage,
    ArubaConfigurationStore configurations,
    IDateTimeProvider clock)
{
    private const int PageSize = 100;

    /// <summary>Aligns the company with Aruba; the caller saves.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What changed.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The connection is disabled.</exception>
    public async Task<ArubaSyncResultDto> SyncAsync(CancellationToken cancellationToken)
    {
        var configuration = await configurations.FindEnabledAsync(cancellationToken).ConfigureAwait(false);
        var (updated, notifications) = await AlignIssuedAsync(cancellationToken).ConfigureAwait(false);
        var created = await CopyReceivedAsync(cancellationToken).ConfigureAwait(false);
        if (configuration is not null)
        {
            var now = clock.UtcNow;
            configuration.LastSyncOutAt = now;
            configuration.LastSyncInAt = now;
            configurations.Update(configuration);
        }

        return new ArubaSyncResultDto(created, updated, notifications);
    }

    private static (string? Vat, string? FiscalCode) ReceiverKey(Tenant? tenant)
    {
        if (tenant is null)
        {
            return (null, null);
        }

        if (!string.IsNullOrWhiteSpace(tenant.VatNumber))
        {
            return (tenant.VatNumber, null);
        }

        return (null, string.IsNullOrWhiteSpace(tenant.FiscalCode) ? null : tenant.FiscalCode);
    }

    private async Task<(int Updated, int Notifications)> AlignIssuedAsync(CancellationToken cancellationToken)
    {
        var updated = 0;
        var added = 0;
        var issued = await transmissions.ListAsync(t => t.Direction == ArubaDirections.Out && t.ArubaId != null, cancellationToken).ConfigureAwait(false);
        foreach (var transmission in issued.Where(t => !ArubaInvoiceStatuses.IsFinal(t.Status)))
        {
            var before = transmission.Status;
            await refresher.RefreshAsync(transmission, cancellationToken).ConfigureAwait(false);
            var files = await gateway.ListNotificationsAsync(transmission.ArubaId!, ArubaDirections.Out, cancellationToken).ConfigureAwait(false);
            var recorded = await recorder.RecordAsync(transmission, files, cancellationToken).ConfigureAwait(false);
            added += recorded;
            if (recorded > 0 || !string.Equals(before, transmission.Status, StringComparison.Ordinal))
            {
                updated++;
            }

            transmissions.Update(transmission);
        }

        return (updated, added);
    }

    private async Task<int> CopyReceivedAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var (vat, fiscalCode) = ReceiverKey(tenant);
        if (vat is null && fiscalCode is null)
        {
            return 0;
        }

        var known = (await transmissions.ListAsync(t => t.Direction == ArubaDirections.In && t.ArubaId != null, cancellationToken).ConfigureAwait(false))
            .Select(t => t.ArubaId)
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        var created = 0;
        var page = 1;
        ArubaRemotePage result;
        do
        {
            var search = new ArubaInvoiceSearch(
                ArubaDirections.In,
                CreationStartDate: null,
                CreationEndDate: null,
                page,
                PageSize,
                SenderCountry: null,
                SenderVatCode: null,
                SenderFiscalCode: null,
                ReceiverCountry: null,
                vat,
                fiscalCode,
                Status: null,
                DocumentType: null,
                ModifiedStartDate: null,
                ModifiedEndDate: null);
            result = await gateway.FindInvoicesAsync(search, cancellationToken).ConfigureAwait(false);
            foreach (var remote in result.Content.Where(r => known.Add(r.Id)))
            {
                await transmissions.AddAsync(await CopyAsync(remote, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
                created++;
            }

            page++;
        }
        while (page <= result.TotalPages);

        return created;
    }

    private async Task<ArubaTransmission> CopyAsync(ArubaRemoteInvoice remote, CancellationToken cancellationToken)
    {
        var transmission = new ArubaTransmission
        {
            Direction = ArubaDirections.In,
            ArubaId = remote.Id,
            Filename = remote.Filename,
            SdiId = remote.SdiId,
            Status = remote.Status,
            StatusCode = remote.StatusCode,
            StatusDescription = remote.StatusDescription,
            DocType = remote.DocType,
            InvoiceType = remote.InvoiceType,
            SenderDescription = remote.Sender.Description,
            SenderVatCode = remote.Sender.VatCode,
            SenderFiscalCode = remote.Sender.FiscalCode,
            ReceiverDescription = remote.Receiver.Description,
            ReceiverVatCode = remote.Receiver.VatCode,
            ReceiverFiscalCode = remote.Receiver.FiscalCode,
            InvoiceNumber = remote.InvoiceNumber,
            InvoiceDate = remote.InvoiceDate,
            TotalDocument = remote.TotalDocument,
            IsSigned = remote.IsSigned,
            PddAvailable = remote.PddAvailable,
            Source = ArubaTransmissionSources.Sync,
            ArubaCreatedAt = remote.CreatedAt,
            ArubaUpdatedAt = remote.UpdatedAt,
            LastSyncedAt = clock.UtcNow,
        };
        var file = await gateway.GetInvoiceFileAsync(remote.Id, ArubaDirections.In, ArubaDownloadTypes.Xml, cancellationToken).ConfigureAwait(false);
        if (file is null)
        {
            transmission.SyncErrorCode = "aruba_document_unavailable";
            transmission.SyncErrorDescription = "The invoice file is not available at Aruba.";
        }
        else
        {
            transmission.XmlPath = await storage.SaveAsync("invoices", $"{transmission.Id:N}.xml", file, cancellationToken).ConfigureAwait(false);
        }

        return transmission;
    }
}
