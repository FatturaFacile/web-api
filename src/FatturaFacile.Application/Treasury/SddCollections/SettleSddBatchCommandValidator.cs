// <copyright file="SettleSddBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The rules of a settlement: the value date is only type checked by the reader.</summary>
public sealed class SettleSddBatchCommandValidator : AbstractValidator<SettleSddBatchCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SettleSddBatchCommandValidator"/> class.</summary>
    public SettleSddBatchCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty();
    }
}
