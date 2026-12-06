// <copyright file="CreateCommissionStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Validates <see cref="CreateCommissionStatementCommand"/> with the rules of Laravel "CommissionPeriodRequest": the period
/// is required and the representative, when sent, must belong to the tenant.
/// </summary>
public sealed class CreateCommissionStatementCommandValidator : AbstractValidator<CreateCommissionStatementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCommissionStatementCommandValidator"/> class.
    /// </summary>
    /// <param name="representatives">The sales representatives of the tenant.</param>
    public CreateCommissionStatementCommandValidator(IRepository<SalesRepresentative> representatives)
    {
        ArgumentNullException.ThrowIfNull(representatives);
        _ = RuleFor(c => c.From.Value).RequiredFrom();
        _ = RuleFor(c => c.To.Value).RequiredTo(c => c.From.Value);
        _ = When(c => c.SalesRepresentativeId.HasValue, () =>
            RuleFor(c => c.SalesRepresentativeId.Value)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("The sales representative id field must be a valid UUID.")
                .MustAsync(async (id, cancellationToken) => await representatives.AnyAsync(r => r.Id == id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected sales representative id is invalid.")
                .OverridePropertyName("sales_representative_id"));
    }
}
