// <copyright file="ListOcrInboxQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;
using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="ListOcrInboxQuery"/>.</summary>
public sealed class ListOcrInboxQueryValidator : AbstractValidator<ListOcrInboxQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListOcrInboxQueryValidator"/> class.</summary>
    public ListOcrInboxQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Status is { } status && !OcrJobStatuses.Inbox.Contains(status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.JobId == Guid.Empty)
            {
                context.AddFailure("job_id", "The job id field must be a valid UUID.");
            }

            if (query.Grid.PerPage is < 1 or > 100)
            {
                context.AddFailure("per_page", "The per page field must not be greater than 100.");
            }
        });
    }
}
