// <copyright file="ListPreservationAccessLogsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="ListPreservationAccessLogsQuery"/>.</summary>
public sealed class ListPreservationAccessLogsQueryValidator : AbstractValidator<ListPreservationAccessLogsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPreservationAccessLogsQueryValidator"/> class.</summary>
    public ListPreservationAccessLogsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.PackageId == Guid.Empty)
            {
                context.AddFailure("package_id", "The package id field must be a valid UUID.");
            }

            if (query.Action is { Length: > 30 })
            {
                context.AddFailure("action", "The action field must not be greater than 30 characters.");
            }
        });
    }
}
