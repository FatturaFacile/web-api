// <copyright file="UpdateSerialWarrantyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="UpdateSerialWarrantyCommand"/> (the legacy "StockSerialController::updateWarranty").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="applier">The serial number field applier.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class UpdateSerialWarrantyCommandHandler(IRepository<StockSerialNumber> serials, StockSerialApplier applier, StockSerialDtoBuilder builder)
    : IRequestHandler<UpdateSerialWarrantyCommand, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(UpdateSerialWarrantyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(UpdateSerialWarrantyCommand command, CancellationToken cancellationToken)
    {
        var serial = await serials.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), command.Id);
        var end = command.WarrantyEndDate;
        if (command.WarrantyStartDate.Value is { } start && end.Value is null)
        {
            var months = Math.Max(1, (command.WarrantyMonths.HasValue ? command.WarrantyMonths.Value : serial.WarrantyMonths) ?? StockSerialDtoBuilder.DefaultWarrantyMonths);
            end = new Optional<DateOnly?>(start.AddMonths(months));
        }

        var fields = new UpdateStockSerialCommand(command.Id)
        {
            WarrantyMonths = command.WarrantyMonths,
            WarrantyStartDate = command.WarrantyStartDate,
            WarrantyEndDate = end,
            WarrantyTerms = command.WarrantyTerms,
            Notes = command.Notes,
        };
        applier.Apply(serial, fields);
        serials.Update(serial);
        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
