// <copyright file="GetSupplierReturnQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Handles <see cref="GetSupplierReturnQuery"/>.
/// </summary>
/// <param name="reader">The return reader.</param>
public sealed class GetSupplierReturnQueryHandler(SupplierReturnReader reader) : IRequestHandler<GetSupplierReturnQuery, SupplierReturnDto>
{
    /// <inheritdoc/>
    public Task<SupplierReturnDto> Handle(GetSupplierReturnQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SupplierReturnDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var supplierReturn = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
    }
}
