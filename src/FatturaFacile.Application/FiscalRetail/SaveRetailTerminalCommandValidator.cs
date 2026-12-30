// <copyright file="SaveRetailTerminalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of <see cref="SaveRetailTerminalCommand"/>.</summary>
public sealed class SaveRetailTerminalCommandValidator : AbstractValidator<SaveRetailTerminalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveRetailTerminalCommandValidator"/> class.</summary>
    public SaveRetailTerminalCommandValidator()
    {
        _ = RuleFor(c => c.TerminalCode).NotEmpty().When(c => c.Id is null).OverridePropertyName("terminal_code");
        _ = RuleFor(c => c.TerminalCode).MaximumLength(40).OverridePropertyName("terminal_code");
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(160).OverridePropertyName("name");
        _ = RuleFor(c => c.Jurisdiction).Must(j => j is null || string.Equals(j, PosJurisdictions.Italy, StringComparison.Ordinal) || string.Equals(j, PosJurisdictions.Switzerland, StringComparison.Ordinal)).OverridePropertyName("jurisdiction");
        _ = RuleFor(c => c.Channel).Must(c => c is null || string.Equals(c, "physical", StringComparison.Ordinal) || string.Equals(c, "web", StringComparison.Ordinal)).OverridePropertyName("channel");
        _ = RuleFor(c => c.BranchName).MaximumLength(120).OverridePropertyName("branch_name");
        _ = RuleFor(c => c.HardwareSerial).MaximumLength(100).OverridePropertyName("hardware_serial");
        _ = RuleFor(c => c.RtSerialNumber).MaximumLength(50).OverridePropertyName("rt_serial_number");
        _ = RuleFor(c => c.FiscalPrinterModel).MaximumLength(80).OverridePropertyName("fiscal_printer_model");
        _ = RuleFor(c => c.PaymentTerminalProvider).MaximumLength(60).OverridePropertyName("payment_terminal_provider");
        _ = RuleFor(c => c.PaymentMethods)
            .Must(m => m is null || (m.Count <= 12 && m.All(x => RetailPaymentMethods.All.Contains(x, StringComparer.Ordinal))))
            .OverridePropertyName("payment_methods");
        _ = RuleFor(c => c.ReceiptPrefix)
            .MaximumLength(10)
            .Must(p => p?.All(ch => char.IsLetterOrDigit(ch) || ch is '-' or '_') != false)
            .OverridePropertyName("receipt_prefix");
    }
}
