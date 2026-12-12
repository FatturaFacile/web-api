// <copyright file="PickingWaveRuleLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The checks of the picking wave rule form that need the database: the warehouse and the carriers of the company, and the code, unique
/// in the company.
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="carriers">The shipping carriers.</param>
public sealed class PickingWaveRuleLookups(IRepository<PickingWaveRule> rules, IRepository<Warehouse> warehouses, IRepository<ShippingCarrier> carriers)
{
    /// <summary>Checks the warehouse, the carriers and the code of a new rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="body">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckCreateAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, IPickingWaveRuleBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCreateCoreAsync(failures, warehouseId, body, cancellationToken);
    }

    /// <summary>Checks the carriers and the code of a changed rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="ruleId">The rule being changed.</param>
    /// <param name="body">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckUpdateAsync(ICollection<ValidationFailure> failures, Guid ruleId, IPickingWaveRuleBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckUpdateCoreAsync(failures, ruleId, body, cancellationToken);
    }

    /// <summary>Checks that every carrier sent belongs to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field of the list.</param>
    /// <param name="carrierIds">The carriers, as sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckCarriersAsync(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<string>?> carrierIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCarriersCoreAsync(failures, field, carrierIds, cancellationToken);
    }

    private async Task CheckCreateCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, IPickingWaveRuleBody body, CancellationToken cancellationToken)
    {
        if (warehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }

        await CheckCarriersCoreAsync(failures, "carrier_ids", body.CarrierIds, cancellationToken).ConfigureAwait(false);
        await CheckCodeAsync(failures, body.Code, ignored: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckUpdateCoreAsync(ICollection<ValidationFailure> failures, Guid ruleId, IPickingWaveRuleBody body, CancellationToken cancellationToken)
    {
        await CheckCarriersCoreAsync(failures, "carrier_ids", body.CarrierIds, cancellationToken).ConfigureAwait(false);
        await CheckCodeAsync(failures, body.Code, ruleId, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckCarriersCoreAsync(ICollection<ValidationFailure> failures, string field, Optional<IReadOnlyList<string>?> carrierIds, CancellationToken cancellationToken)
    {
        if (carrierIds.Value is not { Count: > 0 } sent)
        {
            return;
        }

        var parsed = sent.Select(text => Guid.TryParse(text, out var id) ? id : (Guid?)null).ToList();
        var wanted = parsed.Where(id => id is not null).Select(id => id!.Value).Distinct().ToArray();
        var known = wanted.Length == 0
            ? []
            : (await carriers.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToHashSet();
        for (var index = 0; index < parsed.Count; index++)
        {
            if (parsed[index] is { } id && !known.Contains(id))
            {
                var path = field + "." + index.ToString(CultureInfo.InvariantCulture);
                ContractRules.Add(failures, path, $"The selected {ContractRules.Label(path)} is invalid.");
            }
        }
    }

    private async Task CheckCodeAsync(ICollection<ValidationFailure> failures, Optional<string?> code, Guid? ignored, CancellationToken cancellationToken)
    {
        if (code.Value is { Length: > 0 and <= PickingWaveRule.CodeMaxLength } text
            && await rules.AnyAsync(r => r.Code == text && r.Id != ignored, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
