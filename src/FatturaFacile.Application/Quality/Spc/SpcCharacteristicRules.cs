// <copyright file="SpcCharacteristicRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The input rules of SPC characteristics.</summary>
/// <param name="instruments">The instruments.</param>
public sealed class SpcCharacteristicRules(IRepository<QualityInstrument> instruments)
{
    private const decimal Bound = 999_999_999m;

    /// <summary>Checks the fields of a characteristic.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the characteristic is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, SpcCharacteristicFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, required, 40);
        ContractRules.Text(failures, "name", body.Name, required, 190);
        ContractRules.Text(failures, "unit", body.Unit, Presence.Optional, 20);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
        ContractRules.Amount(failures, "lower_spec_limit", body.LowerSpecLimit, Presence.Optional, -Bound, Bound);
        ContractRules.Amount(failures, "upper_spec_limit", body.UpperSpecLimit, Presence.Optional, -Bound, Bound);
        ContractRules.Amount(failures, "target", body.Target, Presence.Optional, -Bound, Bound);
        ContractRules.WholeNumber(failures, "subgroup_size", body.SubgroupSize, required, 2);
        if (body.SubgroupSize.Value > 10)
        {
            ContractRules.Add(failures, "subgroup_size", "The subgroup size field must be between 2 and 10.");
        }
    }

    /// <summary>Checks that the instrument exists.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, SpcCharacteristicFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckReferencesCoreAsync(failures, body, cancellationToken);
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, SpcCharacteristicFields body, CancellationToken cancellationToken)
    {
        if (body.InstrumentId.Value is { } id && !await instruments.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "instrument_id", "The selected instrument id is invalid.");
        }
    }
}
