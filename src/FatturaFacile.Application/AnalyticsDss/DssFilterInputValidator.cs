// <copyright file="DssFilterInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Validates the global filter; a legal entity or cost center must be one the user can see.</summary>
public sealed class DssFilterInputValidator : AbstractValidator<DssFilterInput>
{
    private const int MaxEntities = 50;
    private const int MaxCostCenters = 200;
    private const int EarliestYear = 1900;
    private const int LatestYear = 2200;

    private readonly IRepository<Company> _companies;
    private readonly IRepository<CostCenter> _costCenters;
    private readonly ITenantProvider _tenant;
    private readonly ICompanyBranchProvider _scope;

    /// <summary>Initializes a new instance of the <see cref="DssFilterInputValidator"/> class.</summary>
    /// <param name="companies">The companies.</param>
    /// <param name="costCenters">The cost centers.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="scope">The company scope of the user.</param>
    public DssFilterInputValidator(IRepository<Company> companies, IRepository<CostCenter> costCenters, ITenantProvider tenant, ICompanyBranchProvider scope)
    {
        _companies = companies;
        _costCenters = costCenters;
        _tenant = tenant;
        _scope = scope;

        _ = RuleFor(f => f.LegalEntityIds)
            .Must(ids => ids.Count <= MaxEntities).OverridePropertyName("legal_entity_ids").WithMessage("The legal entity ids field must not have more than 50 items.")
            .MustAsync(EntitiesExistAsync).WithMessage("The selected legal entity ids are invalid.");
        _ = RuleFor(f => f.CostCenterIds)
            .Must(ids => ids.Count <= MaxCostCenters).OverridePropertyName("cost_center_ids").WithMessage("The cost center ids field must not have more than 200 items.")
            .MustAsync(CostCentersExistAsync).WithMessage("The selected cost center ids are invalid.");
        _ = RuleFor(f => f.Currency).Must(v => IsOneOf(v, DssVocabulary.Currencies)).OverridePropertyName("currency").WithMessage("The selected currency is invalid.");
        _ = RuleFor(f => f.PeriodPreset).Must(v => IsOneOf(v, DssVocabulary.Presets)).OverridePropertyName("period_preset").WithMessage("The selected period preset is invalid.");
        _ = RuleFor(f => f.ComparisonBaseline).Must(v => IsOneOf(v, DssVocabulary.Baselines)).OverridePropertyName("comparison_baseline").WithMessage("The selected comparison baseline is invalid.");
        _ = RuleFor(f => f.AsOf).Must(IsDayOrEmpty).OverridePropertyName("as_of").WithMessage("The as of field must match the format Y-m-d.");
        _ = RuleFor(f => f.DateFrom).Must(IsDayOrEmpty).OverridePropertyName("date_from").WithMessage("The date from field must match the format Y-m-d.");
        _ = RuleFor(f => f.DateTo).Must(IsDayOrEmpty).OverridePropertyName("date_to").WithMessage("The date to field must match the format Y-m-d.");
        _ = When(IsCustom, () =>
        {
            _ = RuleFor(f => f.DateFrom).NotEmpty().OverridePropertyName("date_from").WithMessage("The date from field is required when period preset is CUSTOM.");
            _ = RuleFor(f => f.DateTo).NotEmpty().OverridePropertyName("date_to").WithMessage("The date to field is required when period preset is CUSTOM.");
        });
        _ = RuleFor(f => f.DateTo)
            .Must((f, _) => IsOrdered(f))
            .OverridePropertyName("date_to")
            .WithMessage("The date to field must be a date after or equal to date from.");
    }

    private static bool IsCustom(DssFilterInput input) => string.Equals(input.PeriodPreset, DssVocabulary.Custom, StringComparison.Ordinal);

    private static bool IsOneOf(string? value, IReadOnlyList<string> allowed) => value is null || allowed.Contains(value, StringComparer.Ordinal);

    private static bool IsDayOrEmpty(string? value) =>
        string.IsNullOrEmpty(value) || DssPeriodResolver.Parse(value) is { Year: >= EarliestYear and <= LatestYear };

    private static bool IsOrdered(DssFilterInput input) =>
        DssPeriodResolver.Parse(input.DateFrom) is not { } from || DssPeriodResolver.Parse(input.DateTo) is not { } to || from <= to;

    private static List<Guid>? Parse(IReadOnlyList<string> values)
    {
        List<Guid> ids = [];
        foreach (var value in values)
        {
            if (!Guid.TryParse(value, out var id))
            {
                return null;
            }

            ids.Add(id);
        }

        return [.. ids.Distinct()];
    }

    private async Task<bool> EntitiesExistAsync(IReadOnlyList<string> values, CancellationToken cancellationToken)
    {
        var ids = Parse(values);
        if (ids is null)
        {
            return false;
        }

        // Entries without a company belong to the tenant itself, which is listed as a legal entity too.
        var wanted = ids.Where(id => id != _tenant.TenantId).ToList();
        var isOutOfScope = _scope.AllowedCompanyIds is { } allowed && wanted.Exists(id => !allowed.Contains(id));
        return !isOutOfScope && (wanted.Count == 0 || await _companies.CountAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false) == wanted.Count);
    }

    private async Task<bool> CostCentersExistAsync(IReadOnlyList<string> values, CancellationToken cancellationToken)
    {
        var ids = Parse(values);
        return ids is not null && (ids.Count == 0 || await _costCenters.CountAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false) == ids.Count);
    }
}
