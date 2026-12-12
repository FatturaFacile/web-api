// <copyright file="CreatePackingListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Handles <see cref="CreatePackingListCommand"/> (the legacy "StockPackingController::store").
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="builder">The packing list builder.</param>
/// <param name="dtos">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePackingListCommandHandler(IRepository<StockPickList> lists, PackingListBuilder builder, PackingListDtoBuilder dtos, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePackingListCommand, PackingListDto>
{
    /// <inheritdoc/>
    public Task<PackingListDto> Handle(CreatePackingListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static PackedPackage Instruction(PackingPackageInput package)
    {
        var contents = package.Items.Value!.Select(i => new PackedPackageItem(i.StockItemId.Value!.Value, i.LotId.Value, i.Quantity.Value!.Value)).ToList();
        return new PackedPackage(package.PackageType.Value!, package.TareWeightKg.Value ?? 0m, contents);
    }

    private static List<PackedPackage>? Instructions(CreatePackingListCommand command) =>
        command.Packages.Value?.Select(Instruction).ToList();

    private async Task<PackingListDto> HandleCoreAsync(CreatePackingListCommand command, CancellationToken cancellationToken)
    {
        var list = await lists.GetByIdAsync(command.PickListId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickList), command.PickListId);
        var packing = await builder.PackAsync(list, command.DeliveryNoteId.Value, Instructions(command), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await dtos.BuildAsync(packing, cancellationToken).ConfigureAwait(false);
    }
}
