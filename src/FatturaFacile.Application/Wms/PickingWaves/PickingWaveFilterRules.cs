// <copyright file="PickingWaveFilterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>The checks of wave filters that may come without a saved rule.</summary>
/// <param name="validator">The validator of the filters.</param>
/// <param name="rules">The wave rules.</param>
public sealed class PickingWaveFilterRules(IValidator<PreviewPickingWaveQuery> validator, IRepository<PickingWaveRule> rules)
{
    /// <summary>Checks the filters.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, PreviewPickingWaveQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(filters);
        return CheckCoreAsync(failures, filters, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, PreviewPickingWaveQuery filters, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(filters, cancellationToken).ConfigureAwait(false);
        foreach (var failure in result.Errors)
        {
            failures.Add(failure);
        }

        var ruleId = filters.RuleId;
        if (ruleId == Guid.Empty)
        {
            if (filters.WarehouseId.Value is null)
            {
                ContractRules.Add(failures, "warehouse_id", "The warehouse id field is required when rule id is not present.");
            }
        }
        else if (!await rules.AnyAsync(r => r.Id == ruleId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "rule_id", "The selected rule id is invalid.");
        }
    }
}
