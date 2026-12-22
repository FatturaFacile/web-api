// <copyright file="VerifyPortalLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.Portal.Auth;

/// <summary>
/// Validates <see cref="VerifyPortalLinkCommand"/>.
/// </summary>
public sealed partial class VerifyPortalLinkCommandValidator : AbstractValidator<VerifyPortalLinkCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyPortalLinkCommandValidator"/> class.</summary>
    public VerifyPortalLinkCommandValidator()
    {
        _ = RuleFor(x => x.Token)
            .NotEmpty()
            .Matches(HexTokenPattern);

        _ = RuleFor(x => x.Otp)
            .Matches(OtpPattern)
            .When(x => !string.IsNullOrEmpty(x.Otp));
    }

    [GeneratedRegex("^[0-9a-f]{64}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HexTokenPattern { get; }

    [GeneratedRegex(@"^\d{6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex OtpPattern { get; }
}
