// <copyright file="ExportAdeDonationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DonorCertificates;

/// <summary>
/// Handles <see cref="ExportAdeDonationsQuery"/>. Donations that are not deductible or whose donor has no tax code are left out
/// and counted. The element names are a reference layout: they are to be checked against the technical specifications in force.
/// </summary>
/// <param name="gate">The capability gate.</param>
/// <param name="donations">The donations.</param>
/// <param name="donors">The donors.</param>
/// <param name="jurisdiction">The jurisdiction.</param>
/// <param name="protector">The protector of the donor data.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ExportAdeDonationsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDonation> donations,
    IRepository<AssociationDonor> donors,
    AssociationJurisdiction jurisdiction,
    ISecretProtector protector,
    TimeProvider timeProvider)
    : IRequestHandler<ExportAdeDonationsQuery, AdeDonationsFileDto>
{
    /// <inheritdoc/>
    public Task<AdeDonationsFileDto> Handle(ExportAdeDonationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static XElement Line(AssociationDonation donation) => new(
        "Erogazione",
        new XElement("DataErogazione", donation.ReceivedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        new XElement("TipoErogazione", string.Equals(donation.Kind, "in_kind", StringComparison.Ordinal) ? "NATURA" : "DENARO"),
        new XElement("ModalitaPagamento", (donation.PaymentChannel ?? "bank_transfer").ToUpperInvariant()),
        new XElement("Importo", Money(donation.Amount)));

    private async Task<AdeDonationsFileDto> HandleCoreAsync(ExportAdeDonationsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(await jurisdiction.CurrentAsync(cancellationToken).ConfigureAwait(false), AssociationJurisdiction.Italy, StringComparison.Ordinal))
        {
            throw AssociationErrors.RuleViolation("association_finance.ade_only_it", "The communication exists only for Italy.");
        }

        var company = await jurisdiction.CompanyAsync(cancellationToken).ConfigureAwait(false);
        var fiscalCode = company.FiscalCode ?? company.VatNumber
            ?? throw AssociationErrors.RuleViolation("association_finance.ade_fiscal_code_missing", "The company has no fiscal code.");
        var settings = await jurisdiction.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var first = new DateOnly(request.Year, 1, 1);
        var last = new DateOnly(request.Year, 12, 31);
        var all = await donations.ListAsync(
            d => d.Status == "recorded" && d.DonorId != null && d.ReceivedOn >= first && d.ReceivedOn <= last,
            cancellationToken).ConfigureAwait(false);
        var ids = all.Select(d => d.DonorId!.Value).Distinct().ToList();
        var codes = (await donors.ListAsync(d => ids.Contains(d.Id), cancellationToken).ConfigureAwait(false))
            .Where(d => d.TaxCodeProtected is not null)
            .ToDictionary(d => d.Id, d => protector.Unprotect(d.TaxCodeProtected!).ToUpperInvariant());
        var included = all.Where(d => d.IsTaxDeductible && codes.ContainsKey(d.DonorId!.Value)).OrderBy(d => d.ReceivedOn).ThenBy(d => d.Id).ToList();
        var byDonor = included.GroupBy(d => codes[d.DonorId!.Value], StringComparer.Ordinal).ToList();
        var excluded = all.Count - included.Count;
        var document = new XDocument(new XElement(
            "ComunicazioneErogazioniLiberali",
            new XElement(
                "Intestazione",
                new XElement("CodiceFiscaleEnte", fiscalCode),
                new XElement("DenominazioneEnte", company.LegalName),
                new XElement("QualificaEnte", (settings.EtsStatus ?? "ETS").ToUpperInvariant()),
                new XElement("AnnoImposta", request.Year),
                new XElement("DataGenerazione", DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                new XElement("NumeroEroganti", byDonor.Count),
                new XElement("NumeroErogazioni", included.Count),
                new XElement("ImportoTotale", Money(included.Sum(d => d.Amount))),
                new XElement("ErogazioniEscluse", excluded)),
            new XElement(
                "Erogazioni",
                byDonor.Select(group => new XElement(
                    "Erogante",
                    new XElement("CodiceFiscale", group.Key),
                    group.Select(Line),
                    new XElement("TotaleErogazioni", Money(group.Sum(d => d.Amount))))))));
        var xml = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + document;
        var file = new AssociationFileDto(
            Encoding.UTF8.GetBytes(xml),
            "application/xml; charset=utf-8",
            string.Create(CultureInfo.InvariantCulture, $"erogazioni-liberali-{request.Year}.xml"));
        return new AdeDonationsFileDto(file, byDonor.Count, included.Count, excluded);
    }
}
