// <copyright file="GetWarrantyClaimQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Handles <see cref="GetWarrantyClaimQuery"/>.
/// </summary>
/// <param name="reader">The claim reader.</param>
public sealed class GetWarrantyClaimQueryHandler(WarrantyClaimReader reader) : IRequestHandler<GetWarrantyClaimQuery, WarrantyClaimDto>
{
    /// <inheritdoc/>
    public Task<WarrantyClaimDto> Handle(GetWarrantyClaimQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<WarrantyClaimDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var claim = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
