// <copyright file="GetTaxEnasarcoStatusQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Validates <see cref="GetTaxEnasarcoStatusQuery"/>.
/// </summary>
public sealed class GetTaxEnasarcoStatusQueryValidator : AbstractValidator<GetTaxEnasarcoStatusQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetTaxEnasarcoStatusQueryValidator"/> class.</summary>
    /// <param name="contacts">The contacts of the tenant.</param>
    public GetTaxEnasarcoStatusQueryValidator(IRepository<Contact> contacts)
    {
        _ = RuleFor(q => q.ContactId)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The contact id field is required.")
            .MustAsync((id, token) => contacts.AnyAsync(c => c.Id == id!.Value, token)).WithMessage("The selected contact id is invalid.")
            .OverridePropertyName("contact_id");
        _ = RuleFor(q => q.Year)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The year field is required.")
            .InclusiveBetween(TaxReportYears.Minimum, TaxReportYears.Maximum).WithMessage("The year field must be between 2000 and 2100.")
            .OverridePropertyName("year");
    }
}
