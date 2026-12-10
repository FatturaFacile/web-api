// <copyright file="RestoreUploadedBackupCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Validates <see cref="RestoreUploadedBackupCommand"/>: the "file" is required and 25 MB at most (Laravel "RestoreUploadRequest").
/// </summary>
public sealed class RestoreUploadedBackupCommandValidator : AbstractValidator<RestoreUploadedBackupCommand>
{
    /// <summary>The largest upload in bytes.</summary>
    public const int MaxFileBytes = 25 * 1024 * 1024;

    /// <summary>Initializes a new instance of the <see cref="RestoreUploadedBackupCommandValidator"/> class.</summary>
    public RestoreUploadedBackupCommandValidator()
    {
        _ = RuleFor(c => c.Content)
            .Must(content => content is { Length: > 0 and <= MaxFileBytes })
            .WithMessage("The file field is required and must be a ZIP of at most 25 MB.")
            .OverridePropertyName("file");
    }
}
