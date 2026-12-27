// <copyright file="SearchCollaborationRecordsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="SearchCollaborationRecordsQuery"/>.</summary>
public sealed class SearchCollaborationRecordsQueryValidator : AbstractValidator<SearchCollaborationRecordsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SearchCollaborationRecordsQueryValidator"/> class.</summary>
    /// <param name="records">The record types.</param>
    public SearchCollaborationRecordsQueryValidator(CollaborationRecords records)
    {
        ArgumentNullException.ThrowIfNull(records);
        _ = RuleFor(q => q.Term).NotEmpty().MinimumLength(2).MaximumLength(100).OverridePropertyName("q");
        _ = RuleForEach(q => q.Types).Must(type => records.Keys.Contains(type, StringComparer.Ordinal))
            .OverridePropertyName("types").WithMessage("The record type is not known.");
        _ = RuleFor(q => q.Limit).InclusiveBetween(1, 10).OverridePropertyName("limit");
    }
}
