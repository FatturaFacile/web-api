// <copyright file="ExportDatevQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Validates <see cref="ExportDatevQuery"/> (Laravel inline rules): both days are required and the last is not before the first,
/// the consultant number is 1 to 9999999, the client number 1 to 99999 and the account length 4 to 8.
/// </summary>
public sealed class ExportDatevQueryValidator : AbstractValidator<ExportDatevQuery>
{
    private const int MaxConsultantNumber = 9_999_999;
    private const int MaxClientNumber = 99_999;
    private const int MinAccountLength = 4;
    private const int MaxAccountLength = 8;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportDatevQueryValidator"/> class.
    /// </summary>
    public ExportDatevQueryValidator()
    {
        _ = RuleFor(q => q.From)
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
        _ = RuleFor(q => q.To)
            .NotNull()
            .WithMessage("The to field is required.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.To)
            .Must((query, to) => to >= query.From)
            .When(q => q.From is not null && q.To is not null)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(q => q.ConsultantNumber)
            .Must(number => number is >= 1 and <= MaxConsultantNumber)
            .When(q => q.ConsultantNumber is not null)
            .WithMessage("The consultant number field must be between 1 and 9999999.")
            .OverridePropertyName("consultant_number");
        _ = RuleFor(q => q.ClientNumber)
            .Must(number => number is >= 1 and <= MaxClientNumber)
            .When(q => q.ClientNumber is not null)
            .WithMessage("The client number field must be between 1 and 99999.")
            .OverridePropertyName("client_number");
        _ = RuleFor(q => q.AccountLength)
            .Must(length => length is >= MinAccountLength and <= MaxAccountLength)
            .When(q => q.AccountLength is not null)
            .WithMessage("The account length field must be between 4 and 8.")
            .OverridePropertyName("account_length");
    }
}
