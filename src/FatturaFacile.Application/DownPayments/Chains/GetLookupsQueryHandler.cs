// <copyright file="GetLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Handles <see cref="GetLookupsQuery"/>.
/// </summary>
public sealed class GetLookupsQueryHandler : IRequestHandler<GetLookupsQuery, LookupsDto>
{
    /// <inheritdoc/>
    public Task<LookupsDto> Handle(GetLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new LookupsDto(InstallmentPlanner.Presets()));
    }
}
