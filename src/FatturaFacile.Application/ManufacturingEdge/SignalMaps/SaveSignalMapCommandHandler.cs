// <copyright file="SaveSignalMapCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Writes a signal mapping.</summary>
/// <param name="maps">The mappings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveSignalMapCommandHandler(IRepository<ManufacturingMachineSignalMap> maps, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveSignalMapCommand, SignalMapDto>
{
    /// <inheritdoc/>
    public Task<SignalMapDto> Handle(SaveSignalMapCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignalMapDto> HandleCoreAsync(SaveSignalMapCommand request, CancellationToken cancellationToken)
    {
        var map = request.Id is { } id
            ? await maps.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EdgeErrors.SignalMapNotFound()
            : new ManufacturingMachineSignalMap();
        var body = request.Body;
        map.MachineId = body.MachineId!.Value;
        map.GatewayId = body.GatewayId;
        map.Protocol = body.Protocol!;
        map.SourceKey = body.SourceKey!;
        map.Signal = body.Signal!;
        map.DataType = body.DataType;
        map.WordOrder = body.WordOrder ?? map.WordOrder;
        map.ScaleFactor = body.ScaleFactor ?? map.ScaleFactor;
        map.OffsetValue = body.OffsetValue ?? map.OffsetValue;
        map.ValuePath = body.ValuePath;
        map.StateMap = body.StateMap is { Count: > 0 } states ? JsonSerializer.Serialize(states) : null;
        map.Unit = body.Unit;
        map.IsActive = body.IsActive ?? map.IsActive;
        if (request.Id is null)
        {
            await maps.AddAsync(map, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SignalMapDto.From(map);
    }
}
