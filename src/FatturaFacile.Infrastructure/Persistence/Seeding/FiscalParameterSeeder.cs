// <copyright file="FiscalParameterSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.AgentCommissions;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the statutory defaults of the fiscal parameters of the agent commissions (Laravel "AgentCommissionsReferenceSeeder"):
/// the Enasarco rates, ceilings and floors per mandate, the progressive FIRR brackets, the withholding tax and the VAT, all
/// for 2024. A row is found by code, mandate and year and refreshed; the overrides of a company are never touched.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class FiscalParameterSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The year of the seeded defaults.</summary>
    public const int SeedYear = 2024;

    private const string LabelPrefix = "agentCommissions.fiscal.";

    private const string FirrBracketsJson = """[{"up_to":12500,"rate":4},{"up_to":20000,"rate":2},{"up_to":32000,"rate":1},{"up_to":null,"rate":0}]""";

    /// <inheritdoc/>
    public int Order => 77;

    /// <summary>Gets the defaults: code, mandate, value and whether the brackets are the payload.</summary>
    /// <returns>The rows to seed.</returns>
    public static IReadOnlyList<(string Code, string? Mandate, decimal? Value, bool HasBrackets)> Definitions()
    {
        var rows = new List<(string Code, string? Mandate, decimal? Value, bool HasBrackets)>();
        var perMandate = new (string Code, decimal Single, decimal Multi)[]
        {
            (FiscalParameterCodes.EnasarcoAgentRate, 8.75m, 8.75m),
            (FiscalParameterCodes.EnasarcoCompanyRate, 8.75m, 8.75m),
            (FiscalParameterCodes.EnasarcoMassimale, 46000m, 28000m),
            (FiscalParameterCodes.EnasarcoMinimale, 878m, 439m),
        };
        foreach (var (code, single, multi) in perMandate)
        {
            rows.Add((code, EnasarcoMandates.SingleMandate, single, false));
            rows.Add((code, EnasarcoMandates.Multi, multi, false));
        }

        rows.Add((FiscalParameterCodes.FirrBrackets, EnasarcoMandates.SingleMandate, null, true));
        rows.Add((FiscalParameterCodes.FirrBrackets, EnasarcoMandates.Multi, null, true));
        rows.Add((FiscalParameterCodes.WithholdingRate, null, 23m, false));
        rows.Add((FiscalParameterCodes.WithholdingBaseWithOrganization, null, 50m, false));
        rows.Add((FiscalParameterCodes.WithholdingBaseWithoutOrganization, null, 20m, false));
        rows.Add((FiscalParameterCodes.VatRate, null, 22m, false));
        return rows;
    }

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Set<FiscalParameter>()
            .IgnoreQueryFilters()
            .Where(p => p.TenantId == null && p.DeletedAt == null)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        using var brackets = JsonDocument.Parse(FirrBracketsJson);

        foreach (var (code, mandate, value, hasBrackets) in Definitions())
        {
            var parameter = existing.Find(p =>
                string.Equals(p.Code, code, StringComparison.Ordinal)
                && string.Equals(p.MandateType, mandate, StringComparison.Ordinal)
                && p.Year == SeedYear);
            if (parameter is null)
            {
                parameter = new FiscalParameter(code, mandate, SeedYear);
                _ = context.Set<FiscalParameter>().Add(parameter);
            }

            parameter.SetValues(value, hasBrackets ? brackets.RootElement.Clone() : null);
            parameter.SetLabelKey(LabelPrefix + code);
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
