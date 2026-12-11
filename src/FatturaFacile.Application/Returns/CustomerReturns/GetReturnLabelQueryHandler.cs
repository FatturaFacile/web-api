// <copyright file="GetReturnLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Handles <see cref="GetReturnLabelQuery"/> (Laravel "CustomerReturnController::label").
/// </summary>
/// <param name="reader">The customer return reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetReturnLabelQueryHandler(CustomerReturnReader reader, IDateTimeProvider clock) : IRequestHandler<GetReturnLabelQuery, ReturnLabelDto>
{
    /// <inheritdoc/>
    public Task<ReturnLabelDto> Handle(GetReturnLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ReturnLabelDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var customerReturn = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return new ReturnLabelDto(
            customerReturn.RmaNumber,
            customerReturn.RmaBarcode,
            ReturnBarcodes.Format,
            string.IsNullOrEmpty(customerReturn.Carrier) ? ReturnBarcodes.DefaultCarrier : customerReturn.Carrier,
            string.IsNullOrEmpty(customerReturn.ReturnTrackingNumber) ? ReturnBarcodes.TrackingFor(customerReturn.RmaNumber) : customerReturn.ReturnTrackingNumber,
            clock.UtcNow);
    }
}
