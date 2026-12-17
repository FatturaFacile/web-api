// <copyright file="RecordInspectionResultsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Validates <see cref="RecordInspectionResultsCommand"/>.</summary>
public sealed class RecordInspectionResultsCommandValidator : AbstractValidator<RecordInspectionResultsCommand>
{
    private const int MaxResults = 200;

    /// <summary>Initializes a new instance of the <see cref="RecordInspectionResultsCommandValidator"/> class.</summary>
    public RecordInspectionResultsCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Results.Value is not { Count: > 0 and <= MaxResults } results)
            {
                ContractRules.Add(failures, "results", "The results field must have between 1 and 200 items.");
                return;
            }

            var codes = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < results.Count; index++)
            {
                var row = results[index];
                var prefix = "results." + index.ToString(CultureInfo.InvariantCulture) + ".";
                if (string.IsNullOrWhiteSpace(row.CharacteristicCode) || !codes.Add(row.CharacteristicCode))
                {
                    ContractRules.Add(failures, prefix + "characteristic_code", "The characteristic code field is required and must be distinct.");
                }

                if (row.DefectCount < 0)
                {
                    ContractRules.Add(failures, prefix + "defect_count", "The defect count field must be at least 0.");
                }

                if (row.MeasuredValue is { } value && Math.Abs(value) > 999_999_999m)
                {
                    ContractRules.Add(failures, prefix + "measured_value", "The measured value field is out of range.");
                }

                if (row.QualitativeResult is not null && !QmcVocabulary.Verdicts.Contains(row.QualitativeResult, StringComparer.Ordinal))
                {
                    ContractRules.Add(failures, prefix + "qualitative_result", "The selected qualitative result is invalid.");
                }

                if (row.Notes?.Length > 2000)
                {
                    ContractRules.Add(failures, prefix + "notes", "The notes field must not be greater than 2000 characters.");
                }
            }
        });
    }
}
