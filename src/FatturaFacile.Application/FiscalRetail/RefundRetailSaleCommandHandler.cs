// <copyright file="RefundRetailSaleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Records the return of what is left of a sale.</summary>
/// <param name="returns">The one path of the returns.</param>
public sealed class RefundRetailSaleCommandHandler(RetailReturnService returns) : IRequestHandler<RefundRetailSaleCommand, RetailReturnDto>
{
    /// <inheritdoc/>
    public Task<RetailReturnDto> Handle(RefundRetailSaleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return returns.ProcessAsync(
            new RetailReturnRequest(request.PosSaleId, request.PosSessionId!.Value, request.RefundMethod!, request.Reason, Lines: null),
            cancellationToken);
    }
}
