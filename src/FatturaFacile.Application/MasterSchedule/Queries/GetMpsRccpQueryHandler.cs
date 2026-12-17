// <copyright file="GetMpsRccpQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Handles <see cref="GetMpsRccpQuery"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="reader">The capacity reader.</param>
public sealed class GetMpsRccpQueryHandler(MpsStore store, MpsRccpReader reader) : IRequestHandler<GetMpsRccpQuery, MpsRccpDto>
{
    /// <inheritdoc/>
    public Task<MpsRccpDto> Handle(GetMpsRccpQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MpsRccpDto> HandleCoreAsync(GetMpsRccpQuery request, CancellationToken cancellationToken)
    {
        var horizon = await store.HorizonAsync(request.HorizonId, cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(horizon, cancellationToken).ConfigureAwait(false);
    }
}
