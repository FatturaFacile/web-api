// <copyright file="SyncPosOrdersCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Validates <see cref="SyncPosOrdersCommand"/>.</summary>
public sealed class SyncPosOrdersCommandValidator : AbstractValidator<SyncPosOrdersCommand>
{
    private const int MaxOrders = 200;
    private const int MaxMovements = 500;

    /// <summary>Initializes a new instance of the <see cref="SyncPosOrdersCommandValidator"/> class.</summary>
    public SyncPosOrdersCommandValidator()
    {
        _ = RuleFor(c => c.Orders).Must(o => o is null || o.Count <= MaxOrders).OverridePropertyName("orders");
        _ = RuleForEach(c => c.Orders).SetValidator(new PosOrderInputValidator(paymentsRequired: true)).OverridePropertyName("orders");
        _ = RuleFor(c => c.CashMovements)
            .Must(m => m is null || (m.Count <= MaxMovements && m.All(r => r.ClientOfflineUuid is not null && r.PosSessionId is not null)))
            .OverridePropertyName("cash_movements");
    }
}
