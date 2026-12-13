// <copyright file="GenerateSddPreNotificationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="GenerateSddPreNotificationsCommand"/>.</summary>
/// <param name="reader">The candidate reader.</param>
/// <param name="sender">The notice sender.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateSddPreNotificationsCommandHandler(SddCandidateReader reader, SddNoticeSender sender, IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateSddPreNotificationsCommand, SddNoticeRunDto>
{
    /// <inheritdoc/>
    public Task<SddNoticeRunDto> Handle(GenerateSddPreNotificationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddNoticeRunDto> HandleCoreAsync(GenerateSddPreNotificationsCommand request, CancellationToken cancellationToken)
    {
        var date = request.CollectionDate.Value!.Value;
        var channel = request.Channel.Value ?? SddNoticeChannels.Email;
        var candidates = await reader.ReadAsync(date, request.Scheme.Value!, customerId: null, cancellationToken).ConfigureAwait(false);
        var sent = 0;
        var failed = 0;
        var tooLate = 0;
        foreach (var candidate in candidates.Where(c => !c.NoticeValid))
        {
            if (!sender.IsInTime(candidate.Mandate, date))
            {
                tooLate++;
                continue;
            }

            var notice = await sender.SendAsync(candidate.Mandate, candidate.Item, date, channel, cancellationToken).ConfigureAwait(false);
            if (string.Equals(notice.Status, SddNoticeStatuses.Sent, StringComparison.Ordinal))
            {
                sent++;
            }
            else
            {
                failed++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SddNoticeRunDto(sent, failed, tooLate);
    }
}
