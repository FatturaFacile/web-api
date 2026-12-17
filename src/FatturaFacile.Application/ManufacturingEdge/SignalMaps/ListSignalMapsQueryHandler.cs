// <copyright file="ListSignalMapsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Lists the mappings by machine, protocol and source.</summary>
/// <param name="maps">The mappings.</param>
public sealed class ListSignalMapsQueryHandler(IRepository<ManufacturingMachineSignalMap> maps)
    : IRequestHandler<ListSignalMapsQuery, IReadOnlyList<SignalMapDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SignalMapDto>> Handle(ListSignalMapsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(ManufacturingMachineSignalMap map, ListSignalMapsQuery request) =>
        (request.MachineId is null || map.MachineId == request.MachineId)
        && (string.IsNullOrEmpty(request.Protocol) || string.Equals(map.Protocol, request.Protocol, StringComparison.Ordinal));

    private async Task<IReadOnlyList<SignalMapDto>> HandleCoreAsync(ListSignalMapsQuery request, CancellationToken cancellationToken)
    {
        var rows = await maps.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .Where(m => Matches(m, request))
                .OrderBy(m => m.MachineId)
                .ThenBy(m => m.Protocol, StringComparer.Ordinal)
                .ThenBy(m => m.SourceKey, StringComparer.Ordinal)
                .Select(SignalMapDto.From),
        ];
    }
}
