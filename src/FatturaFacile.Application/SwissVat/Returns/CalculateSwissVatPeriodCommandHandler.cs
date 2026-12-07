// <copyright file="CalculateSwissVatPeriodCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// Handles <see cref="CalculateSwissVatPeriodCommand"/> with <see cref="SwissVatReturnCalculationService"/> and saves the return.
/// </summary>
/// <param name="calculation">The calculation service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CalculateSwissVatPeriodCommandHandler(SwissVatReturnCalculationService calculation, IUnitOfWork unitOfWork)
    : IRequestHandler<CalculateSwissVatPeriodCommand, SwissVatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<SwissVatDeclarationDto> Handle(CalculateSwissVatPeriodCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatDeclarationDto> HandleCoreAsync(CalculateSwissVatPeriodCommand command, CancellationToken cancellationToken)
    {
        var swissReturn = await calculation.CalculateAsync(command, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatDeclarationDto.From(swissReturn);
    }
}
