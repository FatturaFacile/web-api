// <copyright file="CreateRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="CreateRmaCommand"/> (Laravel "RmaService::create"): the return is checked against its source document and
/// stored as requested, with its lines priced from the source lines.
/// </summary>
/// <param name="rmas">The return authorisations.</param>
/// <param name="rmaLines">The lines of the return authorisations.</param>
/// <param name="preparer">The check of a return against its source document.</param>
/// <param name="numbering">The return numbers.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="events">The document events.</param>
/// <param name="reader">The return reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateRmaCommandHandler(
    IRepository<Rma> rmas,
    IRepository<RmaLine> rmaLines,
    RmaPreparer preparer,
    RmaNumbering numbering,
    ITenantCalendar calendar,
    ITenantProvider tenants,
    IDocumentEventRecorder events,
    RmaReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRmaCommand, RmaDto>
{
    /// <summary>The name of the document type of the events of a return authorisation.</summary>
    public const string EventType = "rma";

    /// <inheritdoc/>
    public Task<RmaDto> Handle(CreateRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaDto> HandleCoreAsync(CreateRmaCommand command, CancellationToken cancellationToken)
    {
        var contactId = command.ContactId.Value!.Value;
        var reasonCode = command.ReasonCode.Value!;
        var draft = new RmaDraft(
            contactId,
            command.InvoiceId.Value,
            command.SalesOrderId.Value,
            reasonCode,
            command.RequestedOn.Value,
            command.OverrideWindow.Value == true,
            [.. command.Lines.Value!.Select(l => l.ToDraft())],
            ExceptRmaId: null);
        var prepared = await preparer.PrepareAsync(draft, cancellationToken).ConfigureAwait(false);

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var number = await numbering.NextAsync(today.Year, cancellationToken).ConfigureAwait(false);
        var rma = new Rma(contactId, number, reasonCode, prepared.RequestedOn);
        rma.AssignTenant(tenants.TenantId);
        rma.SetSources(command.InvoiceId.Value, command.SalesOrderId.Value);
        rma.Revise(reasonCode, prepared.RequestedOn, prepared.WindowOverridden, command.Notes.Value);
        await rmas.AddAsync(rma, cancellationToken).ConfigureAwait(false);

        foreach (var priced in prepared.Lines)
        {
            await rmaLines.AddAsync(priced.ToLine(rma.Id, tenants.TenantId), cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(
            EventType,
            rma.Id,
            "rma_requested",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = rma.Status },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }
}
