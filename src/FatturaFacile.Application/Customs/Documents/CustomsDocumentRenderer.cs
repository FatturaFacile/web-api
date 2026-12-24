// <copyright file="CustomsDocumentRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.CrossBorder;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.Customs.Documents;

/// <summary>Renders the PDF documents of a declaration.</summary>
/// <param name="pdf">The PDF renderer.</param>
/// <param name="composer">The settings of the company.</param>
/// <param name="invoiceLinks">The linked invoices.</param>
/// <param name="tenants">The companies.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="originTexts">The preferential origin texts.</param>
/// <param name="clock">The clock.</param>
public sealed class CustomsDocumentRenderer(
    ITabularPdfRenderer pdf,
    CustomsMessageComposer composer,
    CustomsInvoiceLinks invoiceLinks,
    IRepository<Tenant> tenants,
    IRepository<Contact> contacts,
    CustomsOriginTextReader originTexts,
    IDateTimeProvider clock)
{
    private const string None = "-";
    private const string ContentType = "application/pdf";

    private static readonly HashSet<string> CarriagePaid = new(["CPT", "CIP", "DAP", "DPU", "DDP", "CFR", "CIF"], StringComparer.Ordinal);

    private static readonly HashSet<string> InsurancePaid = new(["CIP", "CIF", "DAP", "DPU", "DDP"], StringComparer.Ordinal);

    /// <summary>Renders a document.</summary>
    /// <param name="kind">The document, see <see cref="CustomsDocumentKinds"/>.</param>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="pair">The language pair.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<CustomsFile> RenderAsync(string kind, CustomsDeclaration declaration, IReadOnlyList<CustomsDeclarationItem> lines, string pair, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(pair);
        return RenderCoreAsync(kind, declaration, lines, pair, cancellationToken);
    }

    private static string Day(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? None;

    private static string Number(decimal value) => value.ToString("0.###", CultureInfo.InvariantCulture);

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Count(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static string Identification(Contact? contact) => contact?.EoriNumber ?? contact?.UidNumber ?? contact?.VatNumber ?? None;

    private static string ExporterIdentification(CustomsDocumentContext context) =>
        context.Settings.TraderIdentificationNumber ?? context.Tenant.EoriNumber ?? context.Tenant.UidNumber ?? None;

    private static string? Incoterm(CustomsDocumentContext context)
    {
        var code = context.Declaration.Incoterms ?? context.Invoice?.Incoterm;
        return code is null ? null : $"{code} {context.Invoice?.IncotermPlace}".Trim();
    }

    private static List<string> Parties(CustomsDocumentContext context, string pair)
    {
        var importer = context.Consignee ?? context.Importer;
        var identification = CustomsDocumentLabels.Both(pair, "identification");
        return
        [
            $"{CustomsDocumentLabels.Both(pair, "exporter")}: {context.Tenant.LegalName} - {identification}: {ExporterIdentification(context)}",
            $"{CustomsDocumentLabels.Both(pair, "importer")}: {importer?.DisplayName ?? None} - {identification}: {Identification(importer)}",
        ];
    }

    /// <summary>The statistical total when stated, otherwise the invoice net plus the carriage and insurance the Incoterm leaves out.</summary>
    /// <param name="context">The data of the document.</param>
    /// <returns>The value, or <see langword="null"/> when it cannot be worked out.</returns>
    private static decimal? CustomsValue(CustomsDocumentContext context)
    {
        if (context.Declaration.TotalStatisticalValue > 0)
        {
            return context.Declaration.TotalStatisticalValue;
        }

        var code = context.Declaration.Incoterms ?? context.Invoice?.Incoterm;
        if (context.Invoice is not { } invoice || !Incoterms.IsValid(code))
        {
            return null;
        }

        var freight = CarriagePaid.Contains(code!) ? 0m : Math.Max(invoice.FreightAmount ?? 0m, 0m);
        var insurance = InsurancePaid.Contains(code!) ? 0m : Math.Max(invoice.InsuranceAmount ?? 0m, 0m);
        return Math.Round(invoice.TotalNet + freight + insurance, 2, MidpointRounding.AwayFromZero);
    }

    private static IReadOnlyList<string> CopyRow(CustomsDeclarationItem line) =>
    [
        Count(line.LineNumber),
        line.Description,
        line.CommodityCode,
        line.StatisticalCode?.ToString(CultureInfo.InvariantCulture) ?? None,
        line.OriginCountry ?? None,
        $"{Count(line.PackageQuantity)} {line.PackagingType}".Trim(),
        Number(line.GrossMass),
        Number(line.NetMass),
        Amount(line.StatisticalValue),
    ];

    private static IReadOnlyList<string> PackingRow(CustomsDeclarationItem line) =>
        [Count(line.LineNumber), line.Description, line.OriginCountry ?? None, Count(line.PackageQuantity), Number(line.NetMass), Number(line.GrossMass)];

    private static IReadOnlyList<string> ProFormaRow(CustomsDeclarationItem line) =>
    [
        Count(line.LineNumber),
        line.Description,
        line.CommodityCode,
        line.OriginCountry ?? None,
        Count(line.PackageQuantity),
        Number(line.NetMass),
        Number(line.GrossMass),
        Amount(line.StatisticalValue),
    ];

    private static TabularPdfDocument DeclarationCopy(CustomsDocumentContext context)
    {
        var declaration = context.Declaration;
        var mrn = declaration.Mrn is null ? None : string.Create(CultureInfo.InvariantCulture, $"{declaration.Mrn} / {declaration.MrnVersion}");
        var subtitle = $"Internal copy from {context.Tenant.LegalName}. This is not a customs document.";
        var rows = context.Lines.Select(CopyRow).ToList();
        IReadOnlyList<string> footer =
        [
            $"Totals: packages {Count(declaration.TotalPackages)}, gross kg {Number(declaration.TotalGrossMass)}, net kg {Number(declaration.TotalNetMass)}, statistical value {Amount(declaration.TotalStatisticalValue)}",
            $"Status: {declaration.Status} - MRN: {mrn}",
            $"Dispatch country: {declaration.DispatchCountry ?? None} - Destination country: {declaration.DestinationCountry ?? None}",
            $"Consignor: {context.Consignor?.DisplayName ?? None} - Consignee: {context.Consignee?.DisplayName ?? None}",
            $"Customs office: {declaration.CustomsOfficeNumber ?? None} - Incoterms: {declaration.Incoterms ?? None}",
            string.Create(CultureInfo.InvariantCulture, $"Transport: {declaration.TransportMode} {declaration.TransportationNumber} - Reference: {declaration.TraderReference ?? None}"),
        ];
        var title = $"{char.ToUpperInvariant(declaration.DeclarationType[0])}{declaration.DeclarationType[1..]} declaration {declaration.TraderDeclarationNumber}";
        return new TabularPdfDocument(title, subtitle, ["#", "Description", "Tariff no.", "Key", "Origin", "Packages", "Gross kg", "Net kg", "Stat. value"], rows, footer);
    }

    private static TabularPdfDocument PackingList(CustomsDocumentContext context, string pair)
    {
        string L(string key) => CustomsDocumentLabels.Both(pair, key);
        var declaration = context.Declaration;
        var rows = context.Lines.Select(PackingRow).ToList();
        var footer = new List<string>
        {
            $"{L("total")}: {L("packages")} {Count(declaration.TotalPackages)}, {L("net")} {Number(declaration.TotalNetMass)}, {L("gross")} {Number(declaration.TotalGrossMass)}",
        };
        footer.AddRange(Parties(context, pair));
        footer.Add($"{L("invoice")}: {context.Invoice?.InvoiceNumber ?? declaration.TraderDeclarationNumber}");
        footer.Add($"{L("incoterms")}: {Incoterm(context) ?? None}");
        footer.Add($"{L("mrn")}: {declaration.Mrn ?? None}");
        return new TabularPdfDocument(L("packing_title"), declaration.TraderDeclarationNumber, ["#", L("description"), L("origin"), L("packages"), L("net"), L("gross")], rows, footer);
    }

    private TabularPdfDocument TransitSheet(CustomsDocumentContext context, string pair)
    {
        var declaration = context.Declaration;
        if (string.Equals(declaration.TransitDocumentType, CustomsTransitDocumentTypes.None, StringComparison.Ordinal))
        {
            throw CustomsErrors.NoTransitDocument();
        }

        string L(string key) => CustomsDocumentLabels.Both(pair, key);
        var overdue = declaration.TransitDeadlineOn < DateOnly.FromDateTime(clock.UtcNow);
        var open = overdue ? "overdue" : "open";
        var status = declaration.TransitDischargedAt is { } at
            ? $"{L("discharged")} ({Day(DateOnly.FromDateTime(at))})"
            : L(open);
        IReadOnlyList<IReadOnlyList<string>> rows =
        [
            [L("transit_document"), declaration.TransitDocumentType],
            [L("mrn"), declaration.Mrn ?? None],
            [L("guarantee"), declaration.TransitGuaranteeReference ?? None],
            [L("departure_office"), declaration.TransitDepartureOffice ?? None],
            [L("destination_office"), declaration.TransitDestinationOffice ?? None],
            [L("border"), declaration.BorderCrossing ?? None],
            [L("deadline"), Day(declaration.TransitDeadlineOn)],
            [L("discharge"), status],
        ];
        return new TabularPdfDocument(L("transit_title"), declaration.TraderDeclarationNumber, [string.Empty, string.Empty], rows, [context.Tenant.LegalName]);
    }

    private async Task<TabularPdfDocument> ProFormaAsync(CustomsDocumentContext context, string pair, CancellationToken cancellationToken)
    {
        string L(string key) => CustomsDocumentLabels.Both(pair, key);
        var declaration = context.Declaration;
        var invoice = context.Invoice;
        var currency = invoice?.Currency ?? context.Tenant.DefaultCurrency;
        var rows = context.Lines.Select(ProFormaRow).ToList();
        var footer = new List<string>
        {
            $"{L("total_value")}: {Amount(declaration.TotalStatisticalValue)} {currency} - {L("packages")} {Count(declaration.TotalPackages)}, {L("net")} {Number(declaration.TotalNetMass)}, {L("gross")} {Number(declaration.TotalGrossMass)}",
        };
        footer.AddRange(Parties(context, pair));
        footer.Add($"{L("invoice")}: {invoice?.InvoiceNumber ?? declaration.TraderDeclarationNumber} - {L("date")}: {Day(invoice?.Date ?? declaration.DeclaredOn)}");
        footer.Add($"{L("incoterms")}: {Incoterm(context) ?? None} - {L("mrn")}: {declaration.Mrn ?? None}");
        var value = CustomsValue(context);
        footer.Add($"{L("customs_value")}: {(value is { } amount ? Amount(amount) : None)} {currency}");

        if (invoice is not null)
        {
            var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
            footer.Add($"{L("regime")}: {CrossBorderVatRegimeResolver.Resolve(context.Tenant.Country, contact?.Country).Regime}");
            var texts = await originTexts.ReadAsync(context, invoice, contact, pair, cancellationToken).ConfigureAwait(false);
            if (texts.Count > 0)
            {
                footer.Add(L("preferential_origin"));
                footer.AddRange(texts);
            }
        }

        IReadOnlyList<string> headers = ["#", L("description"), L("hs_code"), L("origin"), L("packages"), L("net"), L("gross"), $"{L("value")} ({currency})"];
        return new TabularPdfDocument(L("title"), declaration.TraderDeclarationNumber, headers, rows, footer);
    }

    private async Task<Contact?> ContactAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } value ? await contacts.GetByIdAsync(value, cancellationToken).ConfigureAwait(false) : null;

    private async Task<CustomsFile> RenderCoreAsync(string kind, CustomsDeclaration declaration, IReadOnlyList<CustomsDeclarationItem> lines, string pair, CancellationToken cancellationToken)
    {
        var tenantId = declaration.TenantId ?? Guid.Empty;
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw CustomsErrors.DeclarationNotFound();
        var linked = await invoiceLinks.LinkedAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        var context = new CustomsDocumentContext(
            declaration,
            lines,
            tenant,
            await composer.SettingsAsync(cancellationToken).ConfigureAwait(false),
            await ContactAsync(declaration.ConsignorContactId, cancellationToken).ConfigureAwait(false),
            await ContactAsync(declaration.ConsigneeContactId, cancellationToken).ConfigureAwait(false),
            await ContactAsync(declaration.ImporterContactId, cancellationToken).ConfigureAwait(false),
            linked.Count > 0 ? linked[0] : null);

        var (document, suffix) = kind switch
        {
            CustomsDocumentKinds.ProForma => (await ProFormaAsync(context, pair, cancellationToken).ConfigureAwait(false), "-pro-forma"),
            CustomsDocumentKinds.PackingList => (PackingList(context, pair), "-packing-list"),
            CustomsDocumentKinds.TransitSheet => (TransitSheet(context, pair), "-transit"),
            _ => (DeclarationCopy(context), string.Empty),
        };
        var bytes = await pdf.RenderAsync(document, firstPage: 1, cancellationToken).ConfigureAwait(false);
        return new CustomsFile(bytes, ContentType, declaration.TraderDeclarationNumber + suffix + ".pdf");
    }
}
