// <copyright file="CreateSupplierReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Handles <see cref="CreateSupplierReturnCommand"/> (Laravel "SupplierReturnService::create"): the supplier, the reason and the lines
/// are checked, and the return is stored as a draft that expects the value of its lines as credit.
/// </summary>
/// <param name="writer">The writer of the returns to the supplier.</param>
/// <param name="reader">The return reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSupplierReturnCommandHandler(SupplierReturnWriter writer, SupplierReturnReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSupplierReturnCommand, SupplierReturnDto>
{
    /// <inheritdoc/>
    public Task<SupplierReturnDto> Handle(CreateSupplierReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SupplierReturnDto> HandleCoreAsync(CreateSupplierReturnCommand command, CancellationToken cancellationToken)
    {
        var draft = new SupplierReturnDraft(
            command.SupplierId.Value!.Value,
            command.WarehouseId.Value,
            command.RmaId.Value,
            command.ReasonCode.Value,
            command.Carrier.Value,
            command.TrackingNumber.Value,
            command.Currency.Value,
            command.CreditExpected.Value,
            command.Notes.Value,
            [.. command.Lines.Value!.Select(l => l.ToDraft())]);
        var created = await writer.CreateAsync(draft, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(created, cancellationToken).ConfigureAwait(false);
    }
}
