// <copyright file="SendSddPreNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="SendSddPreNotificationCommand"/>.</summary>
/// <param name="items">The receivables.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="sender">The notice sender.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SendSddPreNotificationCommandHandler(
    IRepository<ReceivableOpenItem> items,
    IRepository<SddMandate> mandates,
    SddNoticeSender sender,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SendSddPreNotificationCommand, SddPreNotificationDto>
{
    /// <inheritdoc/>
    public Task<SddPreNotificationDto> Handle(SendSddPreNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddPreNotificationDto> HandleCoreAsync(SendSddPreNotificationCommand request, CancellationToken cancellationToken)
    {
        var date = request.CollectionDate.Value!.Value;
        var item = await items.GetByIdAsync(request.ReceivableItemId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw SddCollectionErrors.ReceivableNotFound();
        if (!item.IsOpen || !string.Equals(item.Currency, "EUR", StringComparison.Ordinal))
        {
            throw SddCollectionErrors.NotCollectable("receivable_item_id");
        }

        var customer = item.CustomerId;
        var found = await mandates.ListAsync(m => m.CustomerId == customer && m.Status == SddMandateStatuses.Active, cancellationToken).ConfigureAwait(false);
        var mandate = found.Where(m => SddCandidateReader.IsCollectable(m, date)).OrderByDescending(m => m.SignatureDate).ThenByDescending(m => m.Id).FirstOrDefault()
            ?? throw SddCollectionErrors.NoActiveMandate();
        var channel = request.Channel.Value ?? SddNoticeChannels.Email;
        var notice = await sender.SendAsync(mandate, item, date, channel, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SddPreNotificationDto>(notice);
    }
}
