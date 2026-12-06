// <copyright file="GetDropshipmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Reads a dropshipment with its virtual stock movements.
/// </summary>
/// <param name="access">The access to the dropshipments.</param>
/// <param name="loader">The presenter of the movements.</param>
public sealed class GetDropshipmentQueryHandler(DropshipmentAccess access, DropshipmentLoader loader)
    : IRequestHandler<GetDropshipmentQuery, DropshipmentDto>
{
    /// <inheritdoc/>
    public Task<DropshipmentDto> Handle(GetDropshipmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DropshipmentDto> HandleCoreAsync(GetDropshipmentQuery request, CancellationToken cancellationToken)
    {
        var dropship = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await loader.PresentWithMovementsAsync(dropship, cancellationToken).ConfigureAwait(false);
    }
}
