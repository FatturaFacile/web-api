// <copyright file="ImportPackageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="ImportPackageCommand"/>: a CSV, XLSX or JSON file of bounded size.</summary>
public sealed class ImportPackageCommandValidator : AbstractValidator<ImportPackageCommand>
{
    /// <summary>The largest accepted file, in bytes.</summary>
    public const int MaxBytes = 20 * 1024 * 1024;

    private static readonly string[] Extensions = [".csv", ".txt", ".xlsx", ".json"];

    /// <summary>Initializes a new instance of the <see cref="ImportPackageCommandValidator"/> class.</summary>
    public ImportPackageCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(ImportPackageCommand command, ValidationContext<ImportPackageCommand> context)
    {
        if (command.Content.IsEmpty)
        {
            TransferPricingChecks.Missing(context, "file");
        }
        else if (command.Content.Length > MaxBytes)
        {
            context.AddFailure("file", "The file field must not be greater than 20480 kilobytes.");
        }
        else if (!Extensions.Contains(Path.GetExtension(command.FileName ?? string.Empty), StringComparer.OrdinalIgnoreCase))
        {
            context.AddFailure("file", "The file field must be a file of type: csv, txt, xlsx, json.");
        }
    }
}
