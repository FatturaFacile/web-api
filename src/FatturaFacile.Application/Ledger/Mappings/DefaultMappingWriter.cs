// <copyright file="DefaultMappingWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Templates;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Creates the default cross-standard mappings of a chart template for the accounts of a tenant, skipping the mappings that
/// exist already (Laravel "SeedDefaultMappingsHandler" and the mapping step of "ProvisionChartTemplateHandler"). The caller saves.
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="companies">The company scope provider.</param>
public sealed class DefaultMappingWriter(IRepository<LedgerAccountMapping> mappings, ICompanyBranchProvider companies)
{
    /// <summary>
    /// Adds the missing default mappings.
    /// </summary>
    /// <param name="accountsByCode">The accounts of the tenant by account code.</param>
    /// <param name="defaults">The default mappings of the template.</param>
    /// <param name="sourceStandard">The standard of the template, written as the source standard.</param>
    /// <param name="fallBackToSourceCompany">Whether a mapping without active company takes the company of its source account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of mappings added.</returns>
    public Task<int> AddMissingAsync(
        IReadOnlyDictionary<string, LedgerAccount> accountsByCode,
        IEnumerable<ChartTemplateMapping> defaults,
        string sourceStandard,
        bool fallBackToSourceCompany,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accountsByCode);
        ArgumentNullException.ThrowIfNull(defaults);
        return AddMissingCoreAsync(accountsByCode, defaults, sourceStandard, fallBackToSourceCompany, cancellationToken);
    }

    private async Task<int> AddMissingCoreAsync(
        IReadOnlyDictionary<string, LedgerAccount> accountsByCode,
        IEnumerable<ChartTemplateMapping> defaults,
        string sourceStandard,
        bool fallBackToSourceCompany,
        CancellationToken cancellationToken)
    {
        var created = 0;
        var added = new HashSet<(Guid Source, string Standard, string Code)>();
        foreach (var template in defaults)
        {
            if (!accountsByCode.TryGetValue(template.SourceCode, out var source) || template.TargetCode.Length == 0 || template.TargetStandard.Length == 0)
            {
                continue;
            }

            var standard = template.TargetStandard;
            var code = template.TargetCode;
            var exists = added.Contains((source.Id, standard, code))
                || await mappings.AnyAsync(m => m.SourceAccountId == source.Id && m.TargetStandard == standard && m.TargetAccountCode == code, cancellationToken).ConfigureAwait(false);
            if (exists)
            {
                continue;
            }

            var target = accountsByCode.GetValueOrDefault(code);
            var mapping = new LedgerAccountMapping(new LedgerAccountMappingValues(
                source.Id,
                target?.Id,
                sourceStandard,
                standard,
                code,
                template.TargetName ?? code,
                template.MappingType,
                template.IsBidirectional,
                template.AllocationPercentage,
                template.Notes,
                IsActive: true));
            var companyId = companies.ActiveCompanyId ?? (fallBackToSourceCompany ? source.CompanyId : null);
            if (companyId is not null)
            {
                mapping.AssignCompany(companyId);
            }

            await mappings.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
            _ = added.Add((source.Id, standard, code));
            created++;
        }

        return created;
    }
}
