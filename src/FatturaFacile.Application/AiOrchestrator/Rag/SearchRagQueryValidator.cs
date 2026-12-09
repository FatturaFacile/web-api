// <copyright file="SearchRagQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Validates <see cref="SearchRagQuery"/> (the rules of the Laravel "SearchRagRequest").
/// </summary>
public sealed class SearchRagQueryValidator : AbstractValidator<SearchRagQuery>
{
    private const int QueryMaxLength = 20_000;
    private const int MaxEntityTypes = 20;
    private const int EntityTypeMaxLength = 80;

    /// <summary>
    /// Initializes a new instance of the <see cref="SearchRagQueryValidator"/> class.
    /// </summary>
    public SearchRagQueryValidator()
    {
        _ = RuleFor(q => q.Query)
            .Must(value => !string.IsNullOrWhiteSpace(value)).WithMessage("The query field is required.")
            .MaximumLength(QueryMaxLength).WithMessage(LengthMessage(QueryMaxLength))
            .OverridePropertyName("query");
        _ = RuleFor(q => q.EntityTypes!.Count)
            .LessThanOrEqualTo(MaxEntityTypes).WithMessage($"The entity types field must not have more than {MaxEntityTypes.ToString(CultureInfo.InvariantCulture)} items.")
            .When(q => q.EntityTypes is not null)
            .OverridePropertyName("entity_types");
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            for (var index = 0; index < (query.EntityTypes?.Count ?? 0); index++)
            {
                if (query.EntityTypes![index].Length > EntityTypeMaxLength)
                {
                    var key = "entity_types." + index.ToString(CultureInfo.InvariantCulture);
                    context.AddFailure(key, $"The entity_types.{index.ToString(CultureInfo.InvariantCulture)} field must not be greater than {EntityTypeMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
                }
            }
        });
        _ = RuleFor(q => q.Limit)
            .GreaterThanOrEqualTo(1).WithMessage("The limit field must be at least 1.")
            .LessThanOrEqualTo(SearchRagQuery.MaxLimit).WithMessage("The limit field must not be greater than 50.")
            .When(q => q.Limit is not null)
            .OverridePropertyName("limit");
    }

    private static string LengthMessage(int length) => $"The query field must not be greater than {length.ToString(CultureInfo.InvariantCulture)} characters.";
}
