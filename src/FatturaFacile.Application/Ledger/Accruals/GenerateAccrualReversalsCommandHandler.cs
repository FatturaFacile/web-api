// <copyright file="GenerateAccrualReversalsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="GenerateAccrualReversalsCommand"/>.
/// </summary>
/// <param name="closing">The closing service.</param>
public sealed class GenerateAccrualReversalsCommandHandler(AccrualClosingService closing) : IRequestHandler<GenerateAccrualReversalsCommand, AccrualReversalsDto>
{
    /// <inheritdoc/>
    public Task<AccrualReversalsDto> Handle(GenerateAccrualReversalsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return closing.GenerateReversalsAsync(request, cancellationToken);
    }
}
