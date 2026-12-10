// <copyright file="CreateAuditExportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FluentValidation;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Validates <see cref="CreateAuditExportCommand"/> (the rules of the Laravel "ExportAuditRequest": mandatory days, a window of at
/// most 366 days, a short idempotency key and the filters).
/// </summary>
public sealed class CreateAuditExportCommandValidator : AuditFilterValidator<CreateAuditExportCommand>
{
    /// <summary>
    /// The longest idempotency key.
    /// </summary>
    public const int KeyMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateAuditExportCommandValidator"/> class.
    /// </summary>
    public CreateAuditExportCommandValidator()
    {
        AddFilterRules(c => c.Filters, windowRequired: true);
        _ = RuleFor(c => c.IdempotencyKey)
            .MaximumLength(KeyMaxLength)
            .WithMessage($"The idempotency key field must not be greater than {KeyMaxLength} characters.")
            .OverridePropertyName("idempotency_key");
    }
}
