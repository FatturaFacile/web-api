// <copyright file="PayrollReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared reference data of the payroll module (Laravel "PayrollReferenceSeeder"): the annual parameters of Switzerland and
/// Italy, the family allowance rates of the cantons, the legal parameters of short-time work and bad weather, and a sample of the
/// municipalities of the 20 km border zone of the Italy-Switzerland agreement, all as shared rows. A row that exists (also a
/// deleted one) is left as it is; the municipality sample must be compared with the official list of the border municipalities.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class PayrollReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string SampleSource = "Esempio: confrontare con l'elenco ufficiale dei comuni di frontiera (accordo IT-CH, art. 2 lett. b).";
    private const string SwissReference = "SwissPayrollRules, SwissSocialInsuranceParameters (desktop)";
    private const string ItalianReference = "ItalianPayrollParameters (desktop): Legge di Bilancio 2026, art. 13 TUIR, L. 207/2024, circolare INPS n. 6/2026";
    private const string ShortTimeWorkSource = "SECO, Kurzarbeitsentschädigung, Information für Arbeitgeber, Ausgabe 2025 (716.400), domande 8, 10, 13, 16, 17, 21; AVIG SR 837.0. Salario massimo assicurato: Cantone di Lucerna (WAS), pagina Schlechtwetterentschädigung. Il Consiglio federale può estendere temporaneamente la durata massima: verificare su arbeit.swiss.";
    private const string BadWeatherSource = "Cantone di Lucerna (WAS), pagina Schlechtwetterentschädigung; AVIG art. 42 ss. Giorni di attesa non impostati: la fonte li indica in 2-3 giorni per periodo senza la regola per scegliere, va letto il testo vigente dell'OADI.";

    private static readonly DateOnly AllowanceValidFrom = new(2025, 1, 1);

    /// <inheritdoc/>
    public int Order => 84;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        await SeedAnnualParametersAsync(cancellationToken).ConfigureAwait(false);
        await SeedFamilyAllowanceRatesAsync(cancellationToken).ConfigureAwait(false);
        await SeedLegalParametersAsync(cancellationToken).ConfigureAwait(false);
        await SeedFrontierMunicipalitiesAsync(cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task SeedAnnualParametersAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<PayrollAnnualParameter>().IgnoreQueryFilters()
            .Where(p => p.TenantId == null)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        (string Country, int Year, IReadOnlyDictionary<string, decimal> Figures, string Reference)[] definitions =
        [
            ("CH", 2026, PayrollReferenceData.Swiss2026, SwissReference),
            ("IT", 2026, PayrollReferenceData.Italian2026, ItalianReference),
        ];
        foreach (var (country, year, figures, reference) in definitions)
        {
            if (existing.Exists(p => p.Year == year && string.Equals(p.Country, country, StringComparison.Ordinal)))
            {
                continue;
            }

            _ = context.Set<PayrollAnnualParameter>().Add(new PayrollAnnualParameter
            {
                Country = country,
                Year = year,
                Parameters = PayrollAnnualParameterJson.Write(figures),
                LegalReference = reference,
            });
        }
    }

    private async Task SeedFamilyAllowanceRatesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<PayrollFamilyAllowanceRate>().IgnoreQueryFilters()
            .Where(r => r.TenantId == null && r.ValidFrom == AllowanceValidFrom)
            .Select(r => r.Canton)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        foreach (var canton in LmHolidayCatalog.SwissCantons.Where(c => !existing.Contains(c, StringComparer.Ordinal)))
        {
            _ = context.Set<PayrollFamilyAllowanceRate>().Add(new PayrollFamilyAllowanceRate
            {
                Canton = canton,
                ValidFrom = AllowanceValidFrom,
                ChildAllowance = 215.00m,
                EducationAllowance = 268.00m,
            });
        }
    }

    private async Task SeedLegalParametersAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<PayrollLegalParameter>().IgnoreQueryFilters()
            .Where(p => p.TenantId == null)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        (string Topic, int Year, IReadOnlyDictionary<string, decimal> Figures, string Source)[] definitions =
        [
            ("short_time_work", 2025, PayrollReferenceData.ShortTimeWork2025, ShortTimeWorkSource),
            ("bad_weather", 2025, PayrollReferenceData.BadWeather2025, BadWeatherSource),
        ];
        foreach (var (topic, year, figures, source) in definitions)
        {
            if (existing.Exists(p => p.Year == year && string.Equals(p.Topic, topic, StringComparison.Ordinal)))
            {
                continue;
            }

            _ = context.Set<PayrollLegalParameter>().Add(new PayrollLegalParameter
            {
                Topic = topic,
                Year = year,
                Parameters = PayrollAnnualParameterJson.Write(figures),
                Source = source,
            });
        }
    }

    private async Task SeedFrontierMunicipalitiesAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<PayrollFrontierMunicipality>().IgnoreQueryFilters()
            .Where(m => m.TenantId == null)
            .Select(m => m.IstatCode)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
        (string Code, string Name, string Province, decimal Distance)[] samples =
        [
            ("013075", "Como", "CO", 5.0m),
            ("012133", "Varese", "VA", 12.0m),
        ];
        foreach (var (code, name, province, distance) in samples.Where(s => !existing.Contains(s.Code, StringComparer.Ordinal)))
        {
            _ = context.Set<PayrollFrontierMunicipality>().Add(new PayrollFrontierMunicipality
            {
                IstatCode = code,
                Name = name,
                Province = province,
                DistanceKm = distance,
                InBorderZone = true,
                Verified = false,
                Source = SampleSource,
            });
        }
    }
}
