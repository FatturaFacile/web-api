// <copyright file="UpdateStorageQuotaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="UpdateStorageQuotaCommand"/>.</summary>
public sealed class UpdateStorageQuotaCommandValidator : AbstractValidator<UpdateStorageQuotaCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateStorageQuotaCommandValidator"/> class.</summary>
    public UpdateStorageQuotaCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (!command.QuotaBytes.HasValue)
            {
                context.AddFailure("quota_bytes", "The quota bytes field must be present.");
                return;
            }

            if (command.QuotaBytes.Value is not { } bytes)
            {
                return;
            }

            if (bytes != decimal.Truncate(bytes))
            {
                context.AddFailure("quota_bytes", "The quota bytes field must be an integer.");
            }
            else if (bytes < 0)
            {
                context.AddFailure("quota_bytes", "The quota bytes field must be at least 0.");
            }
            else if (bytes > long.MaxValue)
            {
                context.AddFailure("quota_bytes", $"The quota bytes field must not be greater than {long.MaxValue}.");
            }
        });
    }
}
