// <copyright file="SyncRetailSalesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of <see cref="SyncRetailSalesCommand"/>.</summary>
public sealed class SyncRetailSalesCommandValidator : AbstractValidator<SyncRetailSalesCommand>
{
    private const int MaxBatch = 200;

    /// <summary>Initializes a new instance of the <see cref="SyncRetailSalesCommandValidator"/> class.</summary>
    public SyncRetailSalesCommandValidator()
    {
        _ = RuleFor(c => c.Sales).NotEmpty().Must(s => s is null || s.Count <= MaxBatch).OverridePropertyName("sales");
        _ = RuleForEach(c => c.Sales).SetValidator(new RetailSaleInputValidator()).OverridePropertyName("sales");
        _ = RuleFor(c => c.Sales)
            .Must(s => s?.All(x => x.ClientUuid is { } key && key != Guid.Empty) != false)
            .OverridePropertyName("sales");
        _ = RuleFor(c => c.Sales)
            .Must(s => s is null || s.DistinctBy(x => x.ClientUuid).Take(s.Count).Count() == s.Count)
            .OverridePropertyName("sales");
    }
}
