// <copyright file="UpdateWarehouseBinCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Bins;

/// <summary>
/// Handles <see cref="UpdateWarehouseBinCommand"/>: the fields that are sent replace the stored ones, the others are kept.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="capacity">The capacity service.</param>
public sealed class UpdateWarehouseBinCommandHandler(IRepository<WarehouseBin> bins, WarehouseCapacityService capacity)
    : IRequestHandler<UpdateWarehouseBinCommand, BinDescriptionDto>
{
    /// <inheritdoc/>
    public Task<BinDescriptionDto> Handle(UpdateWarehouseBinCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static T Pick<T>(Optional<T> sent, T current) => sent.HasValue ? sent.Value : current;

    private async Task<BinDescriptionDto> HandleCoreAsync(UpdateWarehouseBinCommand command, CancellationToken cancellationToken)
    {
        var bin = await bins.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(WarehouseBin), command.Id);

        bin.SetTypes(Pick(command.BinType, bin.BinType)!, Pick(command.StorageType, bin.StorageType)!);
        bin.SetCapacity(
            Pick(command.MaxQuantity, bin.MaxQuantity),
            Pick(command.MaxWeightKg, bin.MaxWeightKg),
            Pick(command.MaxVolumeCbm, bin.MaxVolumeCbm),
            Pick(command.MaxHandlingUnits, bin.MaxHandlingUnits));
        bin.SetLock(Pick(command.IsLocked, bin.IsLocked) ?? bin.IsLocked, Pick(command.BlockReason, bin.BlockReason));
        bin.SetGeometry(
            Pick(command.PickSequence, bin.PickSequence),
            Pick(command.CoordX, bin.CoordX),
            Pick(command.CoordY, bin.CoordY),
            Pick(command.CoordZ, bin.CoordZ),
            Pick(command.LengthCm, bin.LengthCm),
            Pick(command.WidthCm, bin.WidthCm),
            Pick(command.HeightCm, bin.HeightCm));
        bin.SetRules(
            Pick(command.AllowMixedSkus, bin.AllowMixedSkus) ?? bin.AllowMixedSkus,
            Pick(command.AllowMixedLots, bin.AllowMixedLots) ?? bin.AllowMixedLots,
            Pick(command.IsHazmatAllowed, bin.IsHazmatAllowed) ?? bin.IsHazmatAllowed,
            Pick(command.MinTempC, bin.MinTempC),
            Pick(command.MaxTempC, bin.MaxTempC),
            Pick(command.AbcVelocityClass, bin.AbcVelocityClass));
        bins.Update(bin);

        var described = await capacity.DescribeAsync([bin], cancellationToken).ConfigureAwait(false);
        return described[0];
    }
}
