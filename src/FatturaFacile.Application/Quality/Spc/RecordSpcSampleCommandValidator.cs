// <copyright file="RecordSpcSampleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Validates <see cref="RecordSpcSampleCommand"/>.</summary>
public sealed class RecordSpcSampleCommandValidator : AbstractValidator<RecordSpcSampleCommand>
{
    private const decimal Bound = 999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="RecordSpcSampleCommandValidator"/> class.</summary>
    /// <param name="instruments">The instruments.</param>
    public RecordSpcSampleCommandValidator(IRepository<QualityInstrument> instruments)
    {
        this.Check((command, failures) =>
        {
            if (command.Measurements.Value is not { Count: >= 2 and <= 10 } values)
            {
                ContractRules.Add(failures, "measurements", "The measurements field must have between 2 and 10 items.");
            }
            else if (values.Any(v => v is < -Bound or > Bound))
            {
                ContractRules.Add(failures, "measurements", "The measurements field is out of range.");
            }

            ContractRules.Text(failures, "lot", command.Lot, Presence.Optional, 80);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.InstrumentId.Value is { } id && !await instruments.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "instrument_id", "The selected instrument id is invalid.");
            }
        });
    }
}
