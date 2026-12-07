// <copyright file="BankStatementUploadValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FluentValidation;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Validates a statement upload: the file is required, is one of the allowed types and is at most 10 MB; "auto_reconcile" is a
/// boolean.
/// </summary>
/// <typeparam name="T">The command type.</typeparam>
public abstract class BankStatementUploadValidator<T> : AbstractValidator<T>
    where T : IBankStatementUpload
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BankStatementUploadValidator{T}"/> class.
    /// </summary>
    /// <param name="extensions">The allowed file extensions, with their dot, in lower case.</param>
    protected BankStatementUploadValidator(params string[] extensions)
    {
        ArgumentNullException.ThrowIfNull(extensions);
        var listed = string.Join(',', extensions.Select(static e => e.TrimStart('.')));
        _ = RuleFor(c => c.Content)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The file field is required.")
            .Must(content => Encoding.UTF8.GetByteCount(content!) <= BankStatementUpload.MaxBytes)
            .WithMessage("The file field must not be greater than 10240 kilobytes.")
            .OverridePropertyName("file");

        _ = When(c => c.Content is not null, () =>
            RuleFor(c => c.FileName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The file field must be a file.")
                .MaximumLength(BankStatementUpload.FileNameMaxLength)
                .WithMessage("The file name must not be greater than 255 characters.")
                .Must(name => extensions.Contains(Path.GetExtension(name).ToLowerInvariant(), StringComparer.Ordinal))
                .WithMessage($"The file field must be a file of type: {listed}.")
                .OverridePropertyName("file"));

        _ = When(c => c.AutoReconcile is not null, () =>
            RuleFor(c => c.AutoReconcile)
                .Must(value => BankStatementUpload.TryReadFlag(value, out _))
                .WithMessage("The auto reconcile field must be true or false.")
                .OverridePropertyName("auto_reconcile"));
    }
}
