// <copyright file="ConfirmFiscalReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Validates a confirmation.</summary>
public sealed class ConfirmFiscalReceiptCommandValidator : AbstractValidator<ConfirmFiscalReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConfirmFiscalReceiptCommandValidator"/> class.</summary>
    public ConfirmFiscalReceiptCommandValidator()
    {
        _ = RuleFor(c => c.RawDeviceResponse).NotEmpty().MaximumLength(65535).OverridePropertyName("raw_device_response");
    }
}
