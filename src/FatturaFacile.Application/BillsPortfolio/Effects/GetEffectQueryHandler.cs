// <copyright file="GetEffectQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Handles <see cref="GetEffectQuery"/>.</summary>
/// <param name="reader">The effect reader.</param>
public sealed class GetEffectQueryHandler(EffectReader reader) : IRequestHandler<GetEffectQuery, EffectDto>
{
    /// <inheritdoc/>
    public Task<EffectDto> Handle(GetEffectQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.DetailAsync(request.Id, cancellationToken);
    }
}
