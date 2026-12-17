// <copyright file="RecordMeasurementsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Validates <see cref="RecordMeasurementsCommand"/>.</summary>
public sealed class RecordMeasurementsCommandValidator : AbstractValidator<RecordMeasurementsCommand>
{
    private const int MaxLines = 2000;

    private const decimal MaxValue = 9_999_999_999m;

    /// <summary>Initializes a new instance of the <see cref="RecordMeasurementsCommandValidator"/> class.</summary>
    public RecordMeasurementsCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Measurements.Value is not { Count: > 0 and <= MaxLines } lines)
            {
                ContractRules.Add(failures, "measurements", "The measurements field must have between 1 and 2000 items.");
                return;
            }

            for (var index = 0; index < lines.Count; index++)
            {
                var key = "measurements." + index.ToString(CultureInfo.InvariantCulture) + ".";
                var line = lines[index];
                if (line.ParameterId.Value is null)
                {
                    ContractRules.Add(failures, key + "parameter_id", "The parameter id field is required.");
                }

                if (line.SampleIndex.Value is < 1)
                {
                    ContractRules.Add(failures, key + "sample_index", "The sample index field must be at least 1.");
                }

                ContractRules.Amount(failures, key + "measured_value", line.MeasuredValue, Presence.Optional, -MaxValue, MaxValue);
                ContractRules.Text(failures, key + "note", line.Note, Presence.Optional, 500);
            }
        });
    }
}
