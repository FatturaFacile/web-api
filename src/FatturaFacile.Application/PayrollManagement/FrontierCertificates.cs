// <copyright file="FrontierCertificates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The data and the PDF of the Swiss salary certificate with the annotations of box 15 on the frontier regime.</summary>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="telework">The teleworking ledger.</param>
/// <param name="payslips">The payslips of the closed runs.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The current company.</param>
/// <param name="labels">The labels of the documents.</param>
/// <param name="pdf">The tabular PDF renderer.</param>
public sealed class FrontierCertificates(
    FrontierProfiles frontier,
    FrontierTelework telework,
    FrontierPayslips payslips,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    FrontierLabels labels,
    ITabularPdfRenderer pdf)
{
    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>Builds the data of the Swiss salary certificate with the box 15 annotations.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificate.</returns>
    public Task<FrontierCertificateDto> CertificateAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return CertificateCoreAsync(employee, year, cancellationToken);
    }

    /// <summary>Renders the salary certificate as a PDF in the language of the request.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<LedgerExportFile> CertificatePdfAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return CertificatePdfCoreAsync(employee, year, cancellationToken);
    }

    private static List<string> RemarkCodes(string regime, bool hasMunicipality)
    {
        List<string> codes = [];
        if (string.Equals(regime, PayrollFrontierRegimes.Old, StringComparison.Ordinal))
        {
            codes.Add("frontier_old_regime");
        }
        else if (string.Equals(regime, PayrollFrontierRegimes.New, StringComparison.Ordinal))
        {
            codes.Add("frontier_new_regime");
        }

        codes.Add("teleworking_ratio");
        if (hasMunicipality)
        {
            codes.Add("residence_municipality");
        }

        return codes;
    }

    private static FrontierCertificatePeriodDto PeriodOf(Employee employee, int year)
    {
        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);
        var from = employee.HireDate > yearStart ? employee.HireDate : yearStart;
        var to = employee.TerminationDate is { } end && end < yearEnd ? end : yearEnd;
        return new FrontierCertificatePeriodDto
        {
            From = from.ToString(DayFormat, CultureInfo.InvariantCulture),
            To = to.ToString(DayFormat, CultureInfo.InvariantCulture),
        };
    }

    private static FrontierCertificateEmployerDto EmployerOf(Tenant? company)
    {
        if (company is null)
        {
            return new FrontierCertificateEmployerDto();
        }

        var name = string.IsNullOrWhiteSpace(company.LegalName) ? company.Name : company.LegalName;
        return new FrontierCertificateEmployerDto { Name = name, Uid = company.UidNumber ?? company.VatNumber ?? company.FiscalCode };
    }

    private async Task<FrontierCertificateDto> CertificateCoreAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        var rules = frontier.RulesOf(year);
        var (profile, classification) = await frontier.ClassifyEmployeeAsync(employee.Id, year, rules, cancellationToken).ConfigureAwait(false);
        var regime = classification.EffectiveRegime;
        var amounts = await payslips.ClosedAmountsOfAsync(employee.Id, year, cancellationToken).ConfigureAwait(false);
        var municipality = await frontier.MunicipalityAsync(profile.FrontierMunicipalityIstat, cancellationToken).ConfigureAwait(false);
        var summary = await telework.YearSummaryAsync(employee, year, cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.TenantId;
        var company = tenantId is { } id ? (await tenants.ListAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault() : null;
        return new FrontierCertificateDto
        {
            Year = year,
            Employee = new FrontierCertificateEmployeeDto { Name = employee.FullName, PermitType = profile.SwissPermitType, ResidenceMunicipality = municipality?.Name },
            Employer = EmployerOf(company),
            Period = PeriodOf(employee, year),
            Boxes = new FrontierCertificateBoxesDto
            {
                GrossChf = FrontierDecimals.Money(amounts.Gross),
                SocialChf = FrontierDecimals.Money(amounts.SocialContributions),
                WithholdingTaxChf = FrontierDecimals.Money(amounts.Tax),
                NetChf = FrontierDecimals.Money(amounts.Gross - amounts.SocialContributions - amounts.Tax),
            },
            Box15 = new FrontierBox15Dto
            {
                Regime = regime,
                TeleworkRatioPercent = summary.ProjectedRatioPercent,
                ResidenceMunicipality = municipality is null ? null : new FrontierCertificateMunicipalityDto { Name = municipality.Name, IstatCode = municipality.IstatCode },
                Codes = RemarkCodes(regime, municipality is not null),
            },
        };
    }

    private async Task<LedgerExportFile> CertificatePdfCoreAsync(Employee employee, int year, CancellationToken cancellationToken)
    {
        var data = await CertificateCoreAsync(employee, year, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> rows =
        [
            [await labels.TextAsync("cert_employee", cancellationToken).ConfigureAwait(false), data.Employee.Name],
            [await labels.TextAsync("cert_birth_date", cancellationToken).ConfigureAwait(false), data.Employee.BirthDate ?? string.Empty],
            [await labels.TextAsync("cert_permit", cancellationToken).ConfigureAwait(false), data.Employee.PermitType ?? string.Empty],
            [await labels.TextAsync("cert_period", cancellationToken).ConfigureAwait(false), data.Period.From + " - " + data.Period.To],
            [await labels.TextAsync("cert_gross", cancellationToken).ConfigureAwait(false), data.Boxes.GrossChf],
            [await labels.TextAsync("cert_social", cancellationToken).ConfigureAwait(false), data.Boxes.SocialChf],
            [await labels.TextAsync("cert_tax", cancellationToken).ConfigureAwait(false), data.Boxes.WithholdingTaxChf],
            [await labels.TextAsync("cert_net", cancellationToken).ConfigureAwait(false), data.Boxes.NetChf],
        ];
        var box15 = await labels.TextAsync("cert_box15", cancellationToken).ConfigureAwait(false);
        foreach (var code in data.Box15.Codes)
        {
            rows.Add([box15, await RemarkAsync(code, data.Box15, cancellationToken).ConfigureAwait(false)]);
        }

        var employer = await labels.TextAsync("cert_employer", cancellationToken).ConfigureAwait(false);
        var title = await labels.TextAsync("cert_title", cancellationToken).ConfigureAwait(false);
        var subtitle = string.Join(" - ", new[] { employer + ": " + data.Employer.Name, data.Employer.Uid }.Where(part => !string.IsNullOrWhiteSpace(part)));
        var document = new TabularPdfDocument(
            title + " " + year.ToString(CultureInfo.InvariantCulture),
            subtitle,
            await labels.ItemValueHeadersAsync(cancellationToken).ConfigureAwait(false),
            rows,
            []);
        var bytes = await pdf.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", "Certificato_salario_" + year.ToString(CultureInfo.InvariantCulture) + ".pdf");
    }

    private Task<string> RemarkAsync(string code, FrontierBox15Dto box, CancellationToken cancellationToken)
    {
        switch (code)
        {
            case "frontier_old_regime":
                return labels.TextAsync("cert_remark_old", cancellationToken);
            case "frontier_new_regime":
                return labels.TextAsync("cert_remark_new", cancellationToken);
            case "teleworking_ratio":
                var percent = new Dictionary<string, object?>(StringComparer.Ordinal) { ["percent"] = box.TeleworkRatioPercent.ToString("0.00", CultureInfo.InvariantCulture) };
                return labels.TextAsync("cert_remark_telework", percent, cancellationToken);
            default:
                var place = new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = box.ResidenceMunicipality?.Name, ["istat"] = box.ResidenceMunicipality?.IstatCode };
                return labels.TextAsync("cert_remark_municipality", place, cancellationToken);
        }
    }
}
