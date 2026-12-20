// <copyright file="ImportCedoliniCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="ImportCedoliniCommand"/>.</summary>
public sealed class ImportCedoliniCommandValidator : AbstractValidator<ImportCedoliniCommand>
{
    /// <summary>The largest bundle, in kilobytes.</summary>
    public const int MaxKilobytes = 51200;

    /// <summary>Initializes a new instance of the <see cref="ImportCedoliniCommandValidator"/> class.</summary>
    public ImportCedoliniCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.BundlePdf is not { } file || file.Content.IsEmpty)
            {
                context.AddFailure("bundle_pdf", "The bundle pdf field is required.");
            }
            else if (file.Content.Length > MaxKilobytes * 1024L)
            {
                context.AddFailure("bundle_pdf", $"The bundle pdf field must not be greater than {MaxKilobytes} kilobytes.");
            }
            else if (!string.Equals(DocumentFileRules.ContentTypeOf(file), "application/pdf", StringComparison.Ordinal))
            {
                context.AddFailure("bundle_pdf", "The bundle pdf field must be a file of type: pdf.");
            }
        });
    }
}
