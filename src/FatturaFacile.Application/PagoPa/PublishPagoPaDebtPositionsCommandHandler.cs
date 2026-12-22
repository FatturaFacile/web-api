// <copyright file="PublishPagoPaDebtPositionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Handles <see cref="PublishPagoPaDebtPositionsCommand"/>. Every position is checked and prepared before the first one is sent, so a
/// position that cannot be paid anywhere stops the batch before GPD holds any of it.
/// </summary>
/// <param name="configs">The configurations.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="factory">The factory of the debt positions.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PublishPagoPaDebtPositionsCommandHandler(
    PagoPaConfigStore configs,
    IRepository<PagoPaDebtPosition> positions,
    IRepository<Invoice> invoices,
    PagoPaDebtPositionFactory factory,
    PagoPaPublisher publisher,
    PagoPaDebtPositionReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PublishPagoPaDebtPositionsCommand, IReadOnlyList<PagoPaDebtPositionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PagoPaDebtPositionDto>> Handle(PublishPagoPaDebtPositionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PagoPaDebtPositionDto>> HandleCoreAsync(PublishPagoPaDebtPositionsCommand request, CancellationToken cancellationToken)
    {
        var config = await configs.FindAsync(request.ConfigId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false) ?? throw PagoPaErrors.InvalidConfig();
        if (!config.IsActive)
        {
            throw PagoPaErrors.ConfigInactive();
        }

        var batch = new List<PagoPaDebtPosition>();
        foreach (var id in (request.Ids ?? []).OfType<Guid>().Distinct())
        {
            batch.Add(await RequirePositionAsync(config, id, cancellationToken).ConfigureAwait(false));
        }

        foreach (var invoiceId in (request.InvoiceIds ?? []).OfType<Guid>().Distinct())
        {
            batch.Add(await PositionOfInvoiceAsync(config, invoiceId, cancellationToken).ConfigureAwait(false));
        }

        var due = new List<(PagoPaDebtPosition Position, Gateways.PagoPaPublishRequest Request)>();
        foreach (var position in batch.DistinctBy(p => p.Id).Where(p => GpdSyncStatuses.CanPublish(p.GpdSyncStatus)))
        {
            due.Add((position, await publisher.PrepareAsync(config, position, cancellationToken).ConfigureAwait(false)));
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var (position, publication) in due)
        {
            await publisher.PublishAsync(config, position, publication, request.NotifyAppIo).ConfigureAwait(false);
        }

        if (request.NotifyAppIo)
        {
            foreach (var position in batch.DistinctBy(p => p.Id).Where(p => due.TrueForAll(d => d.Position.Id != p.Id)))
            {
                await publisher.NotifyAsync(config, position).ConfigureAwait(false);
            }
        }

        var presented = await reader.PresentAsync(batch.DistinctBy(p => p.Id).ToList(), withDetails: true, cancellationToken).ConfigureAwait(false);
        return [.. batch.DistinctBy(p => p.Id).Select(p => presented[p.Id])];
    }

    private async Task<PagoPaDebtPosition> RequirePositionAsync(PagoPaIntermediaryConfig config, Guid id, CancellationToken cancellationToken)
    {
        var position = await positions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return position is { IsDeleted: false } && position.ConfigId == config.Id ? position : throw PagoPaErrors.InvalidBatchItem("ids");
    }

    private async Task<PagoPaDebtPosition> PositionOfInvoiceAsync(PagoPaIntermediaryConfig config, Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not { IsDeleted: false })
        {
            throw PagoPaErrors.InvalidBatchItem("invoice_ids");
        }

        var configId = config.Id;
        var open = (await positions.ListAsync(p => p.InvoiceId == invoiceId && p.ConfigId == configId && p.GpdSyncStatus != GpdSyncStatuses.Cancelled, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id).FirstOrDefault();
        var tracked = open is null ? null : await positions.GetByIdAsync(open.Id, cancellationToken).ConfigureAwait(false);
        return tracked ?? await factory.CreateAsync(config, new PagoPaDebtPositionDraft { InvoiceId = invoiceId }, cancellationToken).ConfigureAwait(false);
    }
}
