// <copyright file="SaveUsTaxJurisdictionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Validates <see cref="SaveUsTaxJurisdictionCommand"/> (Laravel "UsTaxController@storeJurisdiction" and "updateJurisdiction"): the
/// code (at most 40 characters, unique among the jurisdictions of the tenant), the name (at most 160), on creation the state (two
/// letters), the level and the county, city or ZIP prefix the level needs, and the lengths of those three fields.
/// </summary>
public sealed class SaveUsTaxJurisdictionCommandValidator : AbstractValidator<SaveUsTaxJurisdictionCommand>
{
    private readonly IRepository<UsTaxJurisdiction> _jurisdictions;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUsTaxJurisdictionCommandValidator"/> class.
    /// </summary>
    /// <param name="jurisdictions">The jurisdiction repository.</param>
    public SaveUsTaxJurisdictionCommandValidator(IRepository<UsTaxJurisdiction> jurisdictions)
    {
        _jurisdictions = jurisdictions;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The code field is required.")
                .AtMost(UsTaxJurisdiction.CodeMaxLength, "code")
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));
        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The name field is required.")
                .AtMost(UsTaxJurisdiction.NameMaxLength, "name")
                .OverridePropertyName("name"));
        _ = When(c => c.Id is null, () =>
        {
            _ = RuleFor(c => c.State.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The state field is required.")
                .StateCode()
                .OverridePropertyName("state");
            _ = RuleFor(c => c.Level.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The level field is required.")
                .Must(UsTaxVocabulary.IsLevel)
                .WithMessage("The selected level is invalid.")
                .OverridePropertyName("level");
            _ = RuleFor(c => c.County.Value)
                .NotEmpty()
                .When(c => string.Equals(c.Level.Value, UsTaxVocabulary.LevelCounty, StringComparison.Ordinal))
                .WithMessage("The county field is required when level is county.")
                .OverridePropertyName("county");
            _ = RuleFor(c => c.City.Value)
                .NotEmpty()
                .When(c => string.Equals(c.Level.Value, UsTaxVocabulary.LevelCity, StringComparison.Ordinal))
                .WithMessage("The city field is required when level is city.")
                .OverridePropertyName("city");
            _ = RuleFor(c => c.ZipPrefix.Value)
                .NotEmpty()
                .When(c => string.Equals(c.Level.Value, UsTaxVocabulary.LevelSpecial, StringComparison.Ordinal))
                .WithMessage("The zip prefix field is required when level is special.")
                .OverridePropertyName("zip_prefix");
        });
        _ = RuleFor(c => c.County.Value).AtMost(UsTaxJurisdiction.LocatorMaxLength, "county").OverridePropertyName("county");
        _ = RuleFor(c => c.City.Value).AtMost(UsTaxJurisdiction.LocatorMaxLength, "city").OverridePropertyName("city");
        _ = RuleFor(c => c.ZipPrefix.Value).AtMost(UsTaxJurisdiction.ZipPrefixMaxLength, "zip prefix").OverridePropertyName("zip_prefix");
        _ = RuleFor(c => c.IsActive.Value)
            .NotNull()
            .When(c => c.IsActive.HasValue)
            .WithMessage("The is active field must be true or false.")
            .OverridePropertyName("is_active");
    }

    private async Task<bool> IsCodeAvailableAsync(SaveUsTaxJurisdictionCommand command, string? code, CancellationToken cancellationToken)
    {
        var ignore = command.Id;
        return !await _jurisdictions.AnyAsync(j => j.Code == code && j.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
