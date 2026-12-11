// <copyright file="ListRmasQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Summary;
using FatturaFacile.Domain.Returns;
using FluentValidation;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="ListRmasQuery"/> (the inline rules of Laravel "RmaController::index").
/// </summary>
public sealed class ListRmasQueryValidator : AbstractValidator<ListRmasQuery>
{
    /// <summary>The longest search text.</summary>
    public const int SearchMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListRmasQueryValidator"/> class.
    /// </summary>
    public ListRmasQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(RmaStatuses.IsValid).When(q => !string.IsNullOrWhiteSpace(q.Status))
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(q => q.ContactId)
            .Must(value => Guid.TryParse(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.ContactId))
            .WithMessage("The contact id field must be a valid UUID.");
        _ = RuleFor(q => q.ReasonCode)
            .MaximumLength(ReturnReasonCode.CodeMaxLength).WithMessage("The reason code field must not be greater than 40 characters.");
        _ = RuleFor(q => q.Search)
            .MaximumLength(SearchMaxLength).WithMessage("The search field must not be greater than 100 characters.");
        _ = RuleFor(q => q.From)
            .Must(value => GetReturnsSummaryQueryValidator.TryRead(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.From))
            .WithMessage("The from field must match the format Y-m-d.");
        _ = RuleFor(q => q.To)
            .Must(value => GetReturnsSummaryQueryValidator.TryRead(value, out _)).When(q => !string.IsNullOrWhiteSpace(q.To))
            .WithMessage("The to field must match the format Y-m-d.");
    }
}
