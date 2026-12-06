// <copyright file="GenerateAccrualClosingEntriesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="GenerateAccrualClosingEntriesCommand"/>.
/// </summary>
/// <param name="closing">The closing service.</param>
public sealed class GenerateAccrualClosingEntriesCommandHandler(AccrualClosingService closing) : IRequestHandler<GenerateAccrualClosingEntriesCommand, AccrualClosingResultDto>
{
    /// <inheritdoc/>
    public Task<AccrualClosingResultDto> Handle(GenerateAccrualClosingEntriesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return closing.GenerateClosingEntriesAsync(request, cancellationToken);
    }
}
