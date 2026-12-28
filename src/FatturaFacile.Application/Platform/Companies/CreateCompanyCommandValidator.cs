// <copyright file="CreateCompanyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// Validates <see cref="CreateCompanyCommand"/>.
/// </summary>
public sealed partial class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateCompanyCommandValidator"/> class.
    /// </summary>
    public CreateCompanyCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().MaximumLength(50).Matches(CodePattern);
        _ = RuleFor(c => c.LegalName).NotEmpty().MaximumLength(255);
        _ = RuleFor(c => c.TradeName).MaximumLength(255);
        _ = RuleFor(c => c.VatNumber).MaximumLength(30);
        _ = RuleFor(c => c.TaxCode).MaximumLength(30);
        _ = RuleFor(c => c.Country).NotEmpty().Length(2);
        _ = RuleFor(c => c.Currency).NotEmpty().Length(3);
        _ = RuleFor(c => c.ConsolidationMethod)
            .Must(method => method is null || CompanyConsolidationMethods.All.Contains(method, StringComparer.Ordinal))
            .WithMessage("The selected consolidation method is invalid.");
        _ = RuleFor(c => c.OwnershipPercentage).InclusiveBetween(0m, 100m);
    }

    [GeneratedRegex("^[A-Za-z0-9_-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }
}
