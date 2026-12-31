// <copyright file="CreateRetailReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Records a partial return.</summary>
/// <param name="returns">The one path of the returns.</param>
public sealed class CreateRetailReturnCommandHandler(RetailReturnService returns) : IRequestHandler<CreateRetailReturnCommand, RetailReturnDto>
{
    /// <inheritdoc/>
    public Task<RetailReturnDto> Handle(CreateRetailReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var lines = (request.Lines ?? []).ToDictionary(l => l.PosSaleItemId!.Value, l => l.Quantity!.Value);
        return returns.ProcessAsync(
            new RetailReturnRequest(request.PosSaleId, request.PosSessionId!.Value, request.RefundMethod!, request.Reason, lines),
            cancellationToken);
    }
}
