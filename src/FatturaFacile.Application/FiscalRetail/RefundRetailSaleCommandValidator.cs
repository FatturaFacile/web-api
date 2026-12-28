// <copyright file="RefundRetailSaleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of a whole refund.</summary>
public sealed class RefundRetailSaleCommandValidator : AbstractValidator<RefundRetailSaleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RefundRetailSaleCommandValidator"/> class.</summary>
    public RefundRetailSaleCommandValidator()
    {
        _ = RuleFor(c => c.PosSessionId).NotEmpty().OverridePropertyName("pos_session_id");
        _ = RuleFor(c => c.RefundMethod)
            .Must(m => m is not null && RetailRefundMethods.All.Contains(m, StringComparer.Ordinal))
            .OverridePropertyName("refund_method");
        _ = RuleFor(c => c.Reason).MaximumLength(190).OverridePropertyName("reason");
    }
}
