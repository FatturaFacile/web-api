// <copyright file="PassiveInvoiceFileValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.Purchases;
using FluentValidation;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// The upload rules of the FatturaPA endpoints: the file is required, at most 10240 kilobytes and of an allowed type.
/// </summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class PassiveInvoiceFileValidator<T> : AbstractValidator<T>
{
    private const int MaxBytes = PassiveInvoiceFileLimits.MaxBytes;

    /// <summary>
    /// Initializes a new instance of the <see cref="PassiveInvoiceFileValidator{T}"/> class.
    /// </summary>
    /// <param name="content">Gets the file content of a command.</param>
    /// <param name="fileName">Gets the file name of a command.</param>
    /// <param name="field">The request field the file is sent in (the key of the errors).</param>
    /// <param name="extensions">The allowed extensions, with the dot.</param>
    protected PassiveInvoiceFileValidator(Func<T, string?> content, Func<T, string?> fileName, string field, IReadOnlyList<string> extensions)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(fileName);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(extensions);
        var label = field.Replace('_', ' ');
        _ = RuleFor(c => content(c))
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage($"The {label} field is required.")
            .Must(text => Encoding.UTF8.GetByteCount(text!) <= MaxBytes)
            .WithMessage($"The {label} field must not be greater than 10240 kilobytes.")
            .OverridePropertyName(field);
        _ = When(c => content(c) is not null, () =>
            RuleFor(c => fileName(c))
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage($"The {label} field must be a file.")
                .MaximumLength(PassiveInvoice.ShortTextMaxLength)
                .WithMessage("The file name must not be greater than 255 characters.")
                .Must(name => extensions.Contains(Path.GetExtension(name), StringComparer.OrdinalIgnoreCase))
                .WithMessage($"The {label} field must be a file of type: {string.Join(", ", extensions.Select(e => e.TrimStart('.')))}.")
                .OverridePropertyName(field));
    }
}
