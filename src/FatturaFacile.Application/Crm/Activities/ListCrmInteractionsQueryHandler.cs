// <copyright file="ListCrmInteractionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="ListCrmInteractionsQuery"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCrmInteractionsQueryHandler(
    IRepository<CrmActivity> activities,
    IRepository<Contact> contacts,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<ListCrmInteractionsQuery, CrmInteractionPage>
{
    /// <inheritdoc/>
    public Task<CrmInteractionPage> Handle(ListCrmInteractionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmInteractionPage> HandleCoreAsync(ListCrmInteractionsQuery request, CancellationToken cancellationToken)
    {
        var contactId = request.ContactId;
        if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), contactId);
        }

        var found = await activities.ListAsync(a => a.RelatedType == CrmRelatedTypes.Contact && a.RelatedId == contactId, cancellationToken).ConfigureAwait(false);
        string[] kinds = string.IsNullOrEmpty(request.Type)
            ? [CrmActivityTypes.Call, CrmActivityTypes.Email, CrmActivityTypes.Note, CrmActivityTypes.Meeting]
            : [request.Type];
        var since = request.UpdatedSince ?? DateTime.MinValue;
        var filtered = found
            .Where(a => kinds.Contains(a.Type, StringComparer.Ordinal) && (a.UpdatedAt ?? DateTime.MaxValue) > since)
            .OrderByDescending(a => a.CreatedAt)
            .ToList();
        var perPage = Math.Clamp(request.PerPage, 1, 100);
        var page = Math.Max(1, request.Page);
        return new CrmInteractionPage
        {
            Data = [.. filtered.Skip((page - 1) * perPage).Take(perPage).Select(mapper.Map<CrmActivityDto>)],
            Meta = new CrmInteractionMeta
            {
                CurrentPage = page,
                LastPage = Math.Max(1, (filtered.Count + perPage - 1) / perPage),
                Total = filtered.Count,
                ServerTime = clock.UtcNow,
            },
        };
    }
}
