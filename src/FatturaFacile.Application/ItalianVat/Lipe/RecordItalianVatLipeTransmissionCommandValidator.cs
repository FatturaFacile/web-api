// <copyright file="RecordItalianVatLipeTransmissionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Rules of the transmission receipt: 17 digits, optionally followed by a 6 digit progressive.
/// </summary>
public sealed partial class RecordItalianVatLipeTransmissionCommandValidator : AbstractValidator<RecordItalianVatLipeTransmissionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordItalianVatLipeTransmissionCommandValidator"/> class.
    /// </summary>
    public RecordItalianVatLipeTransmissionCommandValidator()
    {
        _ = RuleFor(c => c.Protocol)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("The protocol field is required.")
                .Must(protocol => ProtocolPattern.IsMatch(protocol!)).WithMessage("The protocol field format is invalid.")
                .OverridePropertyName("protocol");
    }

    [GeneratedRegex(@"^[0-9]{17}([-/][0-9]{6})?\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ProtocolPattern { get; }
}
