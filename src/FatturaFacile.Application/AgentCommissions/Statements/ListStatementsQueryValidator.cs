// <copyright file="ListStatementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Validates <see cref="ListStatementsQuery"/> (the rules of the Laravel "StatementIndexRequest").
/// </summary>
public sealed class ListStatementsQueryValidator : AbstractValidator<ListStatementsQuery>
{
    /// <summary>The largest page size.</summary>
    public const int MaxPerPage = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListStatementsQueryValidator"/> class.
    /// </summary>
    public ListStatementsQueryValidator()
    {
        _ = RuleFor(q => q.AgentProfileId)
            .Must(value => QueryText.Clean(value) is null || QueryText.Uuid(value) is not null)
            .WithMessage("The agent profile id field must be a valid UUID.")
            .OverridePropertyName("agent_profile_id");
        _ = RuleFor(q => q.Status)
            .Must(value => (QueryText.Clean(value)?.Length ?? 0) <= StatementStatuses.MaxLength)
            .WithMessage($"The status field must not be greater than {StatementStatuses.MaxLength} characters.")
            .OverridePropertyName("status");
        _ = RuleFor(q => q.Year)
            .Custom((value, context) => YearRules.Check(value, "year", required: false, context));
        _ = RuleFor(q => q.PerPage)
            .Custom((value, context) =>
            {
                if (QueryText.Clean(value) is null)
                {
                    return;
                }

                if (QueryText.WholeNumber(value) is not { } number)
                {
                    context.AddFailure("per_page", "The per page field must be an integer.");
                }
                else if (number < 1)
                {
                    context.AddFailure("per_page", "The per page field must be at least 1.");
                }
                else if (number > MaxPerPage)
                {
                    context.AddFailure("per_page", $"The per page field must not be greater than {MaxPerPage}.");
                }
            });
    }
}
