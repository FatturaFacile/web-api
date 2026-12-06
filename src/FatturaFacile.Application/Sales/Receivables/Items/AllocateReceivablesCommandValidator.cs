// <copyright file="AllocateReceivablesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the allocate request (1 to 100 allocations).
/// </summary>
public sealed class AllocateReceivablesCommandValidator : AbstractValidator<AllocateReceivablesCommand>
{
    /// <summary>
    /// The most allocations of one request.
    /// </summary>
    public const int MaxAllocations = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="AllocateReceivablesCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The receivable item repository (tenant scoped).</param>
    public AllocateReceivablesCommandValidator(IRepository<ReceivableOpenItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        _ = RuleFor(c => c.Allocations.Value)
            .NotNull()
            .WithMessage("The allocations field is required.")
            .OverridePropertyName("allocations");
        _ = RuleFor(c => c.Allocations.Value)
            .Must(lines => lines!.Count >= 1)
            .WithMessage("The allocations field must have at least 1 items.")
            .When(c => c.Allocations.Value is not null)
            .OverridePropertyName("allocations");
        _ = RuleFor(c => c.Allocations.Value)
            .Must(lines => lines!.Count <= MaxAllocations)
            .WithMessage("The allocations field must not have more than 100 items.")
            .When(c => c.Allocations.Value is not null)
            .OverridePropertyName("allocations");
        _ = When(c => c.Allocations.Value is { Count: > 0 and <= MaxAllocations }, () =>
            RuleFor(c => c.Allocations.Value).CustomAsync((lines, context, cancellationToken) =>
                AllocationLineChecks.ValidateAsync(lines!, context, items, cancellationToken)));
    }
}
