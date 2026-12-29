// <copyright file="CamtFilesValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>The rules of the chosen files.</summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class CamtFilesValidator<T> : AbstractValidator<T>
{
    /// <summary>Initializes a new instance of the <see cref="CamtFilesValidator{T}"/> class.</summary>
    /// <param name="files">Gets the files of the request.</param>
    protected CamtFilesValidator(Func<T, IReadOnlyList<CamtFile>> files)
    {
        ArgumentNullException.ThrowIfNull(files);
        _ = RuleFor(q => files(q))
            .Cascade(CascadeMode.Stop)
            .Must(f => f.Count > 0).WithMessage("Choose a file.")
            .Must(f => f.Count <= CamtLimits.MaxFiles).WithMessage("Choose at most 50 files.")
            .Must(f => f.Sum(file => (long)file.Content.Length) <= CamtLimits.MaxUploadBytes).WithMessage("The files are too large.")
            .OverridePropertyName("files");
    }
}
