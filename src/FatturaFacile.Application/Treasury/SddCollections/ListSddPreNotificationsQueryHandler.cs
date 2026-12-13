// <copyright file="ListSddPreNotificationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="ListSddPreNotificationsQuery"/>.</summary>
/// <param name="notices">The notices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSddPreNotificationsQueryHandler(IRepository<SddPreNotification> notices, IMapper mapper)
    : IRequestHandler<ListSddPreNotificationsQuery, IReadOnlyList<SddPreNotificationDto>>
{
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<SddPreNotificationDto>> Handle(ListSddPreNotificationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SddPreNotificationDto>> HandleCoreAsync(ListSddPreNotificationsQuery request, CancellationToken cancellationToken)
    {
        Guid? mandate = null;
        if (!string.IsNullOrWhiteSpace(request.MandateId))
        {
            // A mandate that is not an identifier matches nothing.
            mandate = Guid.TryParse(request.MandateId, out var parsed) ? parsed : Guid.Empty;
        }

        var rows = await notices.ListAsync(n => mandate == null || n.MandateId == mandate, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<SddPreNotificationDto>>(rows.OrderByDescending(n => n.NotifiedAt).ThenByDescending(n => n.Id).Take(Limit).ToList());
    }
}
