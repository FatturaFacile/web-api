// <copyright file="LookupEbillParticipantQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;
using FluentValidation;

namespace FatturaFacile.Application.SwissEbill.Participants;

/// <summary>
/// Validates <see cref="LookupEbillParticipantQuery"/>.
/// </summary>
public sealed partial class LookupEbillParticipantQueryValidator : AbstractValidator<LookupEbillParticipantQuery>
{
    private const int ValueMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="LookupEbillParticipantQueryValidator"/> class.
    /// </summary>
    public LookupEbillParticipantQueryValidator()
    {
        _ = RuleFor(q => q.LookupType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The lookup type field is required.")
            .Must(type => EbillLookupTypes.All.Contains(type, StringComparer.Ordinal)).WithMessage("The selected lookup type is invalid.")
            .OverridePropertyName("lookup_type");
        _ = RuleFor(q => q.LookupValue)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("The lookup value field is required.")
            .MaximumLength(ValueMaxLength).WithMessage("The lookup value field must not be greater than 120 characters.")
            .Must((query, value) => Fits(query.LookupType, value)).WithMessage("The identifier is not valid for this lookup type.")
            .OverridePropertyName("lookup_value");
    }

    [GeneratedRegex(@"^[A-Z]{2}[0-9]{2}[A-Z0-9]{10,30}\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Iban { get; }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Email { get; }

    private static bool Fits(string? type, string value) => type switch
    {
        EbillLookupTypes.Uid => EbillUid.Normalize(value) is not null,
        EbillLookupTypes.Email => Email.IsMatch(value),
        EbillLookupTypes.Iban => Iban.IsMatch(ParticipantLookupCriteria.CanonicalIban(value)),
        _ => true,
    };
}
