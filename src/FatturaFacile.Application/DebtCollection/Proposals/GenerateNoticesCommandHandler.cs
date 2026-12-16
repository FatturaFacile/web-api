// <copyright file="GenerateNoticesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Batches;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DebtCollection;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>Handles <see cref="GenerateNoticesCommand"/>.</summary>
/// <param name="writer">The notice writer.</param>
/// <param name="dispatcher">The batch dispatcher.</param>
/// <param name="noticeReader">The notice reader.</param>
/// <param name="batchReader">The batch reader.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class GenerateNoticesCommandHandler(NoticeWriter writer, BatchDispatcher dispatcher, NoticeReader noticeReader, BatchReader batchReader, ITenantCalendar calendar)
    : IRequestHandler<GenerateNoticesCommand, GenerateNoticesResultDto>
{
    /// <inheritdoc/>
    public Task<GenerateNoticesResultDto> Handle(GenerateNoticesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GenerateNoticesResultDto> HandleCoreAsync(GenerateNoticesCommand request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var channel = request.Channel.Value!;
        var notices = new List<DunningNotice>();
        foreach (var group in request.Groups.Value!)
        {
            var input = new NoticeGroupInput(
                group.CustomerId.Value!.Value,
                group.Currency.Value!,
                group.Level.Value!.Value,
                ClmValidation.ParseUuids(group.ReceivableItemIds.Value));
            var options = new NoticeOptions(channel, request.Locale.Value, request.PostCharges.Value ?? false);
            notices.Add(await writer.GenerateAsync(input, asOf, options, cancellationToken).ConfigureAwait(false));
        }

        BatchDto? batch = null;
        if ((request.Dispatch.Value ?? false) && notices.Count > 0)
        {
            var created = await dispatcher.CreateAsync([.. notices.Select(n => n.Id)], channel, cancellationToken).ConfigureAwait(false);
            batch = await batchReader.PresentAsync(created, cancellationToken).ConfigureAwait(false);
        }

        return new GenerateNoticesResultDto { Notices = await noticeReader.PresentAsync(notices, cancellationToken).ConfigureAwait(false), Batch = batch };
    }
}
