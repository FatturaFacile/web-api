// <copyright file="GetScalarStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Validates <see cref="GetScalarStatementQuery"/>: the period is required and ends on or after its start.</summary>
public sealed class GetScalarStatementQueryValidator : AbstractValidator<GetScalarStatementQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetScalarStatementQueryValidator"/> class.</summary>
    public GetScalarStatementQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var from = Day(failures, "from", query.From);
            var to = Day(failures, "to", query.To);
            if (from is { } start && to is { } end && end < start)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }

            if (!string.IsNullOrWhiteSpace(query.ParticipantId) && !Guid.TryParse(query.ParticipantId, out _))
            {
                ContractRules.Add(failures, "participant_id", "The participant id field must be a valid UUID.");
            }
        });
    }

    private static DateOnly? Day(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            ContractRules.Add(failures, field, $"The {field} field is required.");
            return null;
        }

        var day = FxQueryValues.Day(raw);
        if (day is null)
        {
            ContractRules.Add(failures, field, $"The {field} field must be a valid date.");
        }

        return day;
    }
}
