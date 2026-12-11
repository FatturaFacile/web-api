// <copyright file="UpdateStockSerialCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="UpdateStockSerialCommand"/> (the legacy "StockSerialController::update").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="applier">The serial number field applier.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class UpdateStockSerialCommandHandler(IRepository<StockSerialNumber> serials, StockSerialApplier applier, StockSerialDtoBuilder builder)
    : IRequestHandler<UpdateStockSerialCommand, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(UpdateStockSerialCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(UpdateStockSerialCommand command, CancellationToken cancellationToken)
    {
        var serial = await serials.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), command.Id);
        applier.Apply(serial, command);
        serials.Update(serial);
        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
