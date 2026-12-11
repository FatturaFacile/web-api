// <copyright file="GetCustomerReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Handles <see cref="GetCustomerReturnQuery"/> (Laravel "CustomerReturnController::show").
/// </summary>
/// <param name="reader">The customer return reader.</param>
public sealed class GetCustomerReturnQueryHandler(CustomerReturnReader reader) : IRequestHandler<GetCustomerReturnQuery, CustomerReturnDto>
{
    /// <inheritdoc/>
    public Task<CustomerReturnDto> Handle(GetCustomerReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<CustomerReturnDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var customerReturn = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(customerReturn, cancellationToken).ConfigureAwait(false);
    }
}
