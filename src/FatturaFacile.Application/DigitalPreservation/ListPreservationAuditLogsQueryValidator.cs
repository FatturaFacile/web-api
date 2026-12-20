// <copyright file="ListPreservationAuditLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Validates <see cref="ListPreservationAuditLogsQuery"/>.</summary>
public sealed class ListPreservationAuditLogsQueryValidator : AbstractValidator<ListPreservationAuditLogsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPreservationAuditLogsQueryValidator"/> class.</summary>
    public ListPreservationAuditLogsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.BatchId == Guid.Empty)
            {
                context.AddFailure("batch_id", "The batch id field must be a valid UUID.");
            }

            if (query.Action is { Length: > 30 })
            {
                context.AddFailure("action", "The action field must not be greater than 30 characters.");
            }

            if (query.Grid.PerPage is < 1 or > 100)
            {
                context.AddFailure("per_page", "The per page field must not be greater than 100.");
            }
        });
    }
}
