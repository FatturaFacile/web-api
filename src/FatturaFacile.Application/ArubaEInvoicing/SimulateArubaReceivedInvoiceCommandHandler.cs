// <copyright file="SimulateArubaReceivedInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="SimulateArubaReceivedInvoiceCommand"/>: Aruba publishes a FatturaPA file addressed to the company, and the invoice is
/// copied to the company as the synchronisation would do, ready to be imported.
/// </summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The company of the request.</param>
/// <param name="simulator">The hooks of the in-process Aruba service.</param>
/// <param name="storage">The file storage.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a simulation.")]
public sealed class SimulateArubaReceivedInvoiceCommandHandler(
    IRepository<ArubaTransmission> transmissions,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IArubaSimulator simulator,
    ArubaFileStorage storage,
    ArubaTransmissionPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SimulateArubaReceivedInvoiceCommand, ArubaTransmissionDto>
{
    private const string FallbackCountry = "IT";

    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(SimulateArubaReceivedInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaTransmissionDto> HandleCoreAsync(SimulateArubaReceivedInvoiceCommand request, CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var country = (request.Country ?? tenant?.Country ?? FallbackCountry).ToUpperInvariant();
        var named = request.VatCode is not null || request.FiscalCode is not null;
        var vatCode = named ? request.VatCode : tenant?.VatNumber;
        var fiscalCode = named ? request.FiscalCode : tenant?.FiscalCode;
        var received = (await transmissions.ListAsync(t => t.Direction == ArubaDirections.In, cancellationToken).ConfigureAwait(false)).Count + 1;
        var counter = received.ToString("D5", CultureInfo.InvariantCulture);
        var number = "SIM-" + counter;
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var xml = Encoding.UTF8.GetBytes(ArubaSimulatedInvoiceXml.Build(country, vatCode, fiscalCode, number, today));
        var remote = simulator.PublishReceivedInvoice(new ArubaSimulatedInvoice(
            $"IT{ArubaSimulatedInvoiceXml.SupplierVatCode}_{counter}.xml",
            "SIM-SDI-" + counter,
            xml,
            new ArubaPartyDto(ArubaSimulatedInvoiceXml.SupplierName, ArubaSimulatedInvoiceXml.SupplierVatCode, FiscalCode: null),
            new ArubaPartyDto(named ? null : tenant?.Name, vatCode, fiscalCode),
            number,
            today,
            ArubaSimulatedInvoiceXml.Total));
        var now = clock.UtcNow;
        var transmission = new ArubaTransmission
        {
            Direction = ArubaDirections.In,
            ArubaId = remote.Id,
            Filename = remote.Filename,
            SdiId = remote.SdiId,
            Status = remote.Status,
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
            Source = ArubaTransmissionSources.Simulator,
            ArubaCreatedAt = remote.CreatedAt,
            ArubaUpdatedAt = remote.UpdatedAt,
            LastSyncedAt = now,
        };
        transmission.XmlPath = await storage.SaveAsync("invoices", $"{transmission.Id:N}.xml", xml, cancellationToken).ConfigureAwait(false);
        await transmissions.AddAsync(transmission, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(transmission, cancellationToken).ConfigureAwait(false);
    }
}
