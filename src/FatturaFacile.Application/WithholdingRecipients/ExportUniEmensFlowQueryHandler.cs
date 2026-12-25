// <copyright file="ExportUniEmensFlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="ExportUniEmensFlowQuery"/>: one PosGS entry per compensation with INPS contributions.</summary>
/// <param name="flow">The monthly flow.</param>
/// <param name="profiles">The recipients.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class ExportUniEmensFlowQueryHandler(
    RecipientMonthFlow flow,
    IRepository<RecipientProfile> profiles,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
    : IRequestHandler<ExportUniEmensFlowQuery, WithholdingExportFile>
{
    /// <inheritdoc/>
    public Task<WithholdingExportFile> Handle(ExportUniEmensFlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Month!, cancellationToken);
    }

    private static string Money(decimal amount) => amount.ToString("0.00", CultureInfo.InvariantCulture);

    private static XElement Entry(RecipientSettlement settlement, RecipientProfile? profile) => new(
        "PosGS",
        new XElement("CodiceFiscale", WithholdingXml.Clean(profile?.TaxCode)),
        new XElement("Nominativo", WithholdingXml.Clean(profile?.DisplayName)),
        new XElement(
            "TipoRapporto",
            string.Equals(settlement.Regime, RecipientRegimes.AmateurSports, StringComparison.Ordinal) ? "SportDilettantistico" : "LavoroAutonomoOccasionale"),
        new XElement("DataPagamento", settlement.PaymentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        new XElement("Compenso", Money(settlement.GrossAmount)),
        new XElement("ImponibileContributivo", Money(settlement.InpsBase)),
        new XElement("ContributoTotale", Money(settlement.InpsTotal)),
        new XElement("QuotaLavoratore", Money(settlement.InpsWorker)),
        new XElement("QuotaCommittente", Money(settlement.InpsCompany)));

    private async Task<WithholdingExportFile> HandleCoreAsync(string month, CancellationToken cancellationToken)
    {
        var rows = (await flow.SettlementsAsync(month, cancellationToken).ConfigureAwait(false)).Where(s => s.UniemensRequired).ToList();
        var ids = rows.Select(s => s.RecipientProfileId).Distinct().ToList();
        var owners = (await profiles.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var root = new XElement(
            "UniEmens",
            new XElement("Periodo", month),
            new XElement(
                "Committente",
                new XElement("Denominazione", WithholdingXml.Clean(string.IsNullOrWhiteSpace(tenant?.LegalName) ? tenant?.Name : tenant.LegalName)),
                new XElement("CodiceFiscale", WithholdingXml.Clean(tenant?.FiscalCode))),
            new XElement("ListaPosGS", rows.Select(s => Entry(s, owners.GetValueOrDefault(s.RecipientProfileId)))));
        return new WithholdingExportFile(Encoding.UTF8.GetBytes(WithholdingXml.Write(root)), "application/xml", "uniemens-" + month + ".xml");
    }
}
