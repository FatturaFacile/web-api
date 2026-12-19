// <copyright file="VerifySignatureQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="VerifySignatureQuery"/>.</summary>
public sealed partial class VerifySignatureQueryValidator : AbstractValidator<VerifySignatureQuery>
{
    private const int MaxCode = 40;
    private const int MaxFileBytes = 25600 * 1024;

    /// <summary>Initializes a new instance of the <see cref="VerifySignatureQueryValidator"/> class.</summary>
    public VerifySignatureQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var hasCode = !string.IsNullOrEmpty(query.Code);
            var hasHash = !string.IsNullOrEmpty(query.Sha256);
            var hasFile = query.File is not null;
            if (!hasCode && !hasHash && !hasFile)
            {
                context.AddFailure("code", "The code field is required when sha256 and file are not present.");
                context.AddFailure("sha256", "The sha256 field is required when code and file are not present.");
                context.AddFailure("file", "The file field is required when code and sha256 are not present.");
            }

            if (hasCode && query.Code!.Length > MaxCode)
            {
                context.AddFailure("code", "The code field must not be greater than 40 characters.");
            }

            if (hasHash && (query.Sha256!.Length != 64 || !Hex.IsMatch(query.Sha256)))
            {
                context.AddFailure("sha256", "The sha256 field must be 64 hexadecimal characters.");
            }

            if (hasFile && query.File!.Value.Length > MaxFileBytes)
            {
                context.AddFailure("file", "The file field must not be greater than 25600 kilobytes.");
            }
        });
    }

    [GeneratedRegex("^[A-Fa-f0-9]{64}$", RegexOptions.None, matchTimeoutMilliseconds: 250)]
    private static partial Regex Hex { get; }
}
