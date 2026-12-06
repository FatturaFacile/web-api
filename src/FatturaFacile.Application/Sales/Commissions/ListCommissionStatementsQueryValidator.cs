// <copyright file="ListCommissionStatementsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Validates <see cref="ListCommissionStatementsQuery"/>: the status filter must be a statement status and the representative
/// filter a well-formed identifier.
/// </summary>
public sealed class ListCommissionStatementsQueryValidator : AbstractValidator<ListCommissionStatementsQuery>
{
    private static readonly string[] Statuses = [SalesCommissionStatement.StatusDraft, SalesCommissionStatement.StatusApproved, SalesCommissionStatement.StatusPaid];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListCommissionStatementsQueryValidator"/> class.
    /// </summary>
    public ListCommissionStatementsQueryValidator()
    {
        _ = When(q => !string.IsNullOrWhiteSpace(q.Status), () =>
            RuleFor(q => q.Status)
                .Must(value => Statuses.Contains(value!.Trim(), StringComparer.Ordinal))
                .WithMessage("The selected status is invalid.")
                .OverridePropertyName("status"));

        _ = When(q => q.SalesRepresentativeId is not null, () =>
            RuleFor(q => q.SalesRepresentativeId)
                .NotEqual(Guid.Empty)
                .WithMessage("The sales representative id field must be a valid UUID.")
                .OverridePropertyName("sales_representative_id"));
    }
}
