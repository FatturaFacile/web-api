// <copyright file="CreateRetailReturnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.FiscalRetail;
using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of a partial return.</summary>
public sealed class CreateRetailReturnCommandValidator : AbstractValidator<CreateRetailReturnCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRetailReturnCommandValidator"/> class.</summary>
    public CreateRetailReturnCommandValidator()
    {
        _ = RuleFor(c => c.PosSessionId).NotEmpty().OverridePropertyName("pos_session_id");
        _ = RuleFor(c => c.Lines).NotEmpty().OverridePropertyName("lines");
        _ = RuleForEach(c => c.Lines).SetValidator(new RetailReturnLineInputValidator()).OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines)
            .Must(l => l is null || l.DistinctBy(x => x.PosSaleItemId).Take(l.Count).Count() == l.Count)
            .OverridePropertyName("lines");
        _ = RuleFor(c => c.RefundMethod)
            .Must(m => m is not null && RetailRefundMethods.All.Contains(m, StringComparer.Ordinal))
            .OverridePropertyName("refund_method");
        _ = RuleFor(c => c.Reason).MaximumLength(190).OverridePropertyName("reason");
        _ = RuleFor(c => c.Exchange)
            .Must(e => e is null || e.Value.ValueKind == JsonValueKind.Null)
            .OverridePropertyName("exchange");
    }
}
