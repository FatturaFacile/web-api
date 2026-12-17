// <copyright file="CreateBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>Creates a draft revision.</summary>
/// <param name="creator">The creator.</param>
/// <param name="reader">The reader.</param>
public sealed class CreateBomCommandHandler(BomCreator creator, BomReader reader)
    : IRequestHandler<CreateBomCommand, BomDto>
{
    /// <inheritdoc/>
    public Task<BomDto> Handle(CreateBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomDto> HandleCoreAsync(CreateBomCommand request, CancellationToken cancellationToken)
    {
        var bom = await creator.CreateAsync(request, cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false);
    }
}
