// <copyright file="CloseCashRegisterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Handles <see cref="CloseCashRegisterCommand"/>.
/// </summary>
/// <param name="booker">The cash register booker.</param>
public sealed class CloseCashRegisterCommandHandler(CashRegisterBooker booker) : IRequestHandler<CloseCashRegisterCommand, CashClosingDto>
{
    /// <inheritdoc/>
    public Task<CashClosingDto> Handle(CloseCashRegisterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return booker.CloseAsync(
            new CashClosingRequest(request.CashRegisterId, request.ClosingDate.Value!.Value, request.CountedBalance.Value!.Value, request.Notes.Value),
            cancellationToken);
    }
}
