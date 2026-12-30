// <copyright file="ImportedContactValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.DataExport;

/// <summary>Checks one imported contact row.</summary>
public sealed class ImportedContactValidator : AbstractValidator<ImportedContact>
{
    private static readonly string[] Types = [ContactTypes.Client, ContactTypes.Customer, ContactTypes.Supplier, ContactTypes.Both, ContactTypes.Lead];

    /// <summary>Initializes a new instance of the <see cref="ImportedContactValidator"/> class.</summary>
    public ImportedContactValidator()
    {
        _ = RuleFor(c => c.Type).Must(v => Types.Contains(v, StringComparer.Ordinal))
            .WithMessage("The type is not supported.");
        _ = RuleFor(c => c.Country).Must(v => v.Length == 2 && v.All(char.IsAsciiLetterUpper)).WithMessage("The country must be two letters.");
        _ = RuleFor(c => c.LastName).NotEmpty().When(c => c.CompanyName is null).WithMessage("A company name or a last name is required.");
        _ = RuleFor(c => c.CompanyName).MaximumLength(Contact.CompanyNameMaxLength);
        _ = RuleFor(c => c.FirstName).MaximumLength(Contact.PersonNameMaxLength);
        _ = RuleFor(c => c.LastName).MaximumLength(Contact.PersonNameMaxLength);
        _ = RuleFor(c => c.Email).EmailAddress().MaximumLength(Contact.EmailMaxLength);
        _ = RuleFor(c => c.Phone).MaximumLength(50);
        _ = RuleFor(c => c.VatNumber).MaximumLength(Contact.IdentifierMaxLength);
        _ = RuleFor(c => c.FiscalCode).MaximumLength(16);
        _ = RuleFor(c => c.Pec).EmailAddress().MaximumLength(Contact.EmailMaxLength);
        _ = RuleFor(c => c.SdiCode).Length(Contact.SdiCodeMaxLength);
    }
}
