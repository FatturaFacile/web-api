// <copyright file="CalculateUsSalesTaxQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="CalculateUsSalesTaxQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="calculator">The calculation service.</param>
/// <param name="clock">The clock, for the default day.</param>
public sealed class CalculateUsSalesTaxQueryHandler(LedgerAccountingAccess access, UsSalesTaxCalculationService calculator, IDateTimeProvider clock)
    : IRequestHandler<CalculateUsSalesTaxQuery, UsTaxCalculationDto>
{
    /// <inheritdoc/>
    public Task<UsTaxCalculationDto> Handle(CalculateUsSalesTaxQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsTaxCalculationDto> HandleCoreAsync(CalculateUsSalesTaxQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await calculator.CalculateAsync(request, request.Date ?? DateOnly.FromDateTime(clock.UtcNow), cancellationToken).ConfigureAwait(false);
    }
}
