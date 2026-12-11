// <copyright file="UpdateSupplierReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Handles <see cref="UpdateSupplierReturnCommand"/> (Laravel "SupplierReturnService::update"): only a draft changes its supplier,
/// warehouse, currency, credit and lines (the lines sent replace the current ones, and the credit expected follows them unless it is
/// sent); the transport details, the reason and the notes change until the return is closed or cancelled.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="returns">The supplier returns.</param>
/// <param name="returnLines">The lines of the supplier returns.</param>
/// <param name="writer">The checks of the returns to the supplier.</param>
/// <param name="preparer">The check of the lines.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSupplierReturnCommandHandler(
    SupplierReturnReader reader,
    IRepository<SupplierReturn> returns,
    IRepository<SupplierReturnLine> returnLines,
    SupplierReturnWriter writer,
    SupplierReturnLinePreparer preparer,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateSupplierReturnCommand, SupplierReturnDto>
{
    /// <inheritdoc/>
    public Task<SupplierReturnDto> Handle(UpdateSupplierReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool ChangesStructure(UpdateSupplierReturnCommand command) =>
        ChangesParties(command) || command.Lines.HasValue || command.CreditExpected.HasValue || command.Currency.HasValue;

    private static bool ChangesParties(UpdateSupplierReturnCommand command) =>
        command.SupplierId.HasValue || command.WarehouseId.HasValue;

    private async Task<SupplierReturnDto> HandleCoreAsync(UpdateSupplierReturnCommand command, CancellationToken cancellationToken)
    {
        var supplierReturn = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (ChangesStructure(command) && !string.Equals(supplierReturn.Status, SupplierReturnStatuses.Draft, StringComparison.Ordinal))
        {
            throw ReturnsErrors.SupplierReturnNotDraft();
        }

        if (string.Equals(supplierReturn.Status, SupplierReturnStatuses.Closed, StringComparison.Ordinal) || string.Equals(supplierReturn.Status, SupplierReturnStatuses.Cancelled, StringComparison.Ordinal))
        {
            throw ReturnsErrors.SupplierReturnClosed();
        }

        var supplierId = command.SupplierId.Value ?? supplierReturn.SupplierId;
        if (command.SupplierId.Value is { } named)
        {
            await writer.EnsureSupplierAsync(named, cancellationToken).ConfigureAwait(false);
        }

        await writer.EnsureReasonAsync(command.ReasonCode.Value, cancellationToken).ConfigureAwait(false);
        var sent = command.Lines.Value;
        var prepared = sent is null
            ? null
            : await preparer.PrepareAsync([.. sent.Select(l => l.ToDraft())], supplierReturn.Id, cancellationToken).ConfigureAwait(false);
        var credit = command.CreditExpected.Value ?? (prepared is null ? supplierReturn.CreditExpected : SupplierReturnLinePreparer.Total(prepared));
        supplierReturn.Arrange(
            supplierId,
            command.WarehouseId.HasValue ? command.WarehouseId.Value : supplierReturn.WarehouseId,
            command.Currency.Value ?? supplierReturn.Currency,
            credit);
        supplierReturn.Describe(
            supplierReturn.RmaId,
            command.ReasonCode.HasValue ? command.ReasonCode.Value : supplierReturn.ReasonCode,
            command.Notes.HasValue ? command.Notes.Value : supplierReturn.Notes);
        supplierReturn.SetTransport(
            command.Carrier.HasValue ? command.Carrier.Value : supplierReturn.Carrier,
            command.TrackingNumber.HasValue ? command.TrackingNumber.Value : supplierReturn.TrackingNumber);
        returns.Update(supplierReturn);
        if (prepared is not null)
        {
            foreach (var line in await returnLines.ListAsync(l => l.SupplierReturnId == supplierReturn.Id, cancellationToken).ConfigureAwait(false))
            {
                returnLines.Remove(line);
            }

            foreach (var line in prepared)
            {
                await returnLines.AddAsync(line.ToLine(supplierReturn.Id, tenants.TenantId), cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
    }
}
