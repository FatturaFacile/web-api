// <copyright file="ListLedgerQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FluentValidation;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Validates <see cref="ListLedgerQuery"/> (the rules of the Laravel "LedgerIndexRequest").
/// </summary>
public sealed class ListLedgerQueryValidator : AbstractValidator<ListLedgerQuery>
{
    /// <summary>The longest status filter.</summary>
    public const int StatusMaxLength = 30;

    /// <summary>The longest search text.</summary>
    public const int SearchMaxLength = 60;

    /// <summary>The largest page size.</summary>
    public const int MaxPerPage = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListLedgerQueryValidator"/> class.
    /// </summary>
    public ListLedgerQueryValidator()
    {
        _ = RuleFor(q => q.AgentProfileId)
            .Must(value => QueryText.Clean(value) is null || QueryText.Uuid(value) is not null)
            .WithMessage("The agent profile id field must be a valid UUID.")
            .OverridePropertyName("agent_profile_id");
        _ = RuleFor(q => q.Status)
            .Must(value => (QueryText.Clean(value)?.Length ?? 0) <= StatusMaxLength)
            .WithMessage($"The status field must not be greater than {StatusMaxLength} characters.")
            .OverridePropertyName("status");
        _ = RuleFor(q => q.AccrualBasis)
            .Must(value => QueryText.Clean(value) is not { } text || AccrualBases.All.Contains(text, StringComparer.Ordinal))
            .WithMessage("The selected accrual basis is invalid.")
            .OverridePropertyName("accrual_basis");
        _ = RuleFor(q => q.From)
            .Must(value => QueryText.Clean(value) is null || QueryText.Date(value) is not null)
            .WithMessage("The from field must be a valid date.")
            .OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .Must(value => QueryText.Clean(value) is null || QueryText.Date(value) is not null)
            .WithMessage("The to field must be a valid date.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.Search)
            .Must(value => (QueryText.Clean(value)?.Length ?? 0) <= SearchMaxLength)
            .WithMessage($"The search field must not be greater than {SearchMaxLength} characters.")
            .OverridePropertyName("search");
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
