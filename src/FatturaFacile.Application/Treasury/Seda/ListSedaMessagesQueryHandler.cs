// <copyright file="ListSedaMessagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Handles <see cref="ListSedaMessagesQuery"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSedaMessagesQueryHandler(IRepository<SedaMessage> messages, IMapper mapper) : IRequestHandler<ListSedaMessagesQuery, IReadOnlyList<SedaMessageDto>>
{
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<SedaMessageDto>> Handle(ListSedaMessagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<SedaMessageDto>> HandleCoreAsync(ListSedaMessagesQuery request, CancellationToken cancellationToken)
    {
        Guid? mandate = null;
        if (!string.IsNullOrWhiteSpace(request.MandateId))
        {
            // A mandate that is not an identifier matches nothing.
            mandate = Guid.TryParse(request.MandateId, out var parsed) ? parsed : Guid.Empty;
        }

        var rows = await messages.ListAsync(m => mandate == null || m.MandateId == mandate, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IReadOnlyList<SedaMessageDto>>(rows.OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).Take(Limit).ToList());
    }
}
