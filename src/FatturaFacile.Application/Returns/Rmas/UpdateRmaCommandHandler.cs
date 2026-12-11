// <copyright file="UpdateRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="UpdateRmaCommand"/> (Laravel "RmaService::update"): a return changes only while it is requested; the customer
/// and the source document are fixed, and the lines sent replace the current ones.
/// </summary>
/// <param name="rmas">The return authorisations.</param>
/// <param name="rmaLines">The lines of the return authorisations.</param>
/// <param name="preparer">The check of a return against its source document.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="reader">The return reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateRmaCommandHandler(
    IRepository<Rma> rmas,
    IRepository<RmaLine> rmaLines,
    RmaPreparer preparer,
    ITenantProvider tenants,
    RmaReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateRmaCommand, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(UpdateRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static RmaDraftLine Draft(RmaLine line) =>
        new(line.InvoiceItemId, line.SalesOrderItemId, line.Quantity, line.SerialNumber, line.LotNumber, line.ReasonCode);

    private async Task<RmaDto> HandleCoreAsync(UpdateRmaCommand command, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(rma.Status, RmaStatuses.Requested, StringComparison.Ordinal))
        {
            throw ReturnsErrors.Locked();
        }

        var current = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        var sent = command.Lines.Value;
        var reasonCode = command.ReasonCode.Value ?? rma.ReasonCode;
        var draft = new RmaDraft(
            rma.ContactId,
            rma.InvoiceId,
            rma.SalesOrderId,
            reasonCode,
            command.RequestedOn.Value ?? rma.RequestedOn,
            command.OverrideWindow.Value ?? rma.WindowOverridden,
            sent is null ? [.. current.Select(Draft)] : [.. sent.Select(l => l.ToDraft())],
            rma.Id);
        var prepared = await preparer.PrepareAsync(draft, cancellationToken).ConfigureAwait(false);

        rma.Revise(reasonCode, prepared.RequestedOn, prepared.WindowOverridden, command.Notes.HasValue ? command.Notes.Value : rma.Notes);
        rmas.Update(rma);
        if (sent is not null)
        {
            foreach (var line in current)
            {
                rmaLines.Remove(line);
            }

            foreach (var priced in prepared.Lines)
            {
                await rmaLines.AddAsync(priced.ToLine(rma.Id, tenants.TenantId), cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
