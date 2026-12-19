// <copyright file="SaveLetterheadProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Validates <see cref="SaveLetterheadProfileCommand"/>.</summary>
public sealed partial class SaveLetterheadProfileCommandValidator : AbstractValidator<SaveLetterheadProfileCommand>
{
    private const int MaxBrand = 120;
    private const int MaxPath = 255;

    /// <summary>Initializes a new instance of the <see cref="SaveLetterheadProfileCommandValidator"/> class.</summary>
    public SaveLetterheadProfileCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.BrandName))
            {
                context.AddFailure("brand_name", "The brand name field is required.");
            }
            else if (command.BrandName.Length > MaxBrand)
            {
                context.AddFailure("brand_name", "The brand name field must not be greater than 120 characters.");
            }

            CheckPath(context, "logo_asset_path", command.LogoAssetPath);
            CheckPath(context, "secondary_logo_path", command.SecondaryLogoPath);
            CheckPattern(context, "primary_color_hex", command.PrimaryColorHex, Color);
            CheckPattern(context, "accent_color_hex", command.AccentColorHex, Color);
            CheckPattern(context, "iban_chf", command.IbanChf, Iban);
            CheckPattern(context, "iban_eur", command.IbanEur, Iban);
            CheckPattern(context, "qr_iban", command.QrIban, Iban);
            CheckStructure(context, "header_html_json", command.HeaderHtml);
            CheckStructure(context, "footer_html_json", command.FooterHtml);
        });
    }

    [GeneratedRegex(@"^[A-Za-z0-9_\-/.]+\.(?:png|jpe?g|gif|svg)$", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ImagePath { get; }

    [GeneratedRegex("^#[0-9A-Fa-f]{6}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Color { get; }

    [GeneratedRegex("^[A-Z]{2}[0-9]{2}[A-Z0-9]{11,30}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Iban { get; }

    private static void CheckPath(ValidationContext<SaveLetterheadProfileCommand> context, string key, Optional<string?> value)
    {
        if (value.Value is not { } path)
        {
            return;
        }

        if (path.Length > MaxPath)
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field must not be greater than 255 characters.");
        }
        else if (!ImagePath.IsMatch(path) || path.Contains("..", StringComparison.Ordinal))
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field format is invalid.");
        }
    }

    private static void CheckPattern(ValidationContext<SaveLetterheadProfileCommand> context, string key, Optional<string?> value, Regex pattern)
    {
        if (value.Value is { } text && !pattern.IsMatch(text))
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field format is invalid.");
        }
    }

    private static void CheckStructure(ValidationContext<SaveLetterheadProfileCommand> context, string key, Optional<System.Text.Json.JsonElement?> value)
    {
        if (value.Value is { ValueKind: not (System.Text.Json.JsonValueKind.Object or System.Text.Json.JsonValueKind.Array) })
        {
            context.AddFailure(key, $"The {key.Replace('_', ' ')} field must be an array.");
        }
    }
}
