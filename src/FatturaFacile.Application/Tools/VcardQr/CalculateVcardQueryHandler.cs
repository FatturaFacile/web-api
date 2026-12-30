// <copyright file="CalculateVcardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Handles <see cref="CalculateVcardQuery"/>.</summary>
public sealed class CalculateVcardQueryHandler : IRequestHandler<CalculateVcardQuery, VcardDto>
{
    /// <inheritdoc/>
    public Task<VcardDto> Handle(CalculateVcardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(VcardBuilder.Build(request.Input));
    }
}
