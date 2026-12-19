// <copyright file="PayrollReferenceSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared reference data of the payroll module (Laravel "PayrollReferenceSeeder"): a sample of the municipalities of the 20 km
/// border zone of the Italy-Switzerland agreement, as shared rows. A row that exists is left as it is; the sample must be compared
/// with the official list of the border municipalities.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class PayrollReferenceSeeder(ApplicationDbContext context) : IDataSeeder
{
    private const string SampleSource = "Esempio: confrontare con l'elenco ufficiale dei comuni di frontiera (accordo IT-CH, art. 2 lett. b).";

    /// <inheritdoc/>
    public int Order => 84;

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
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

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
