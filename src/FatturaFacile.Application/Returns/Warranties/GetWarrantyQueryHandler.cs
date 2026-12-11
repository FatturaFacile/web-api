// <copyright file="GetWarrantyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Handles <see cref="GetWarrantyQuery"/> (Laravel "WarrantyController::show").
/// </summary>
/// <param name="warranties">The warranties.</param>
/// <param name="assembler">The view builder.</param>
public sealed class GetWarrantyQueryHandler(IRepository<Warranty> warranties, WarrantyAssembler assembler) : IRequestHandler<GetWarrantyQuery, WarrantyDto>
{
    /// <inheritdoc/>
    public Task<WarrantyDto> Handle(GetWarrantyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyDto> HandleCoreAsync(GetWarrantyQuery request, CancellationToken cancellationToken)
    {
        var warranty = await warranties.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Warranty();
        return (await assembler.BuildAsync([warranty], cancellationToken).ConfigureAwait(false))[0];
    }
}
