// <copyright file="ListCrmLeadWebhooksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="ListCrmLeadWebhooksQuery"/>.</summary>
/// <param name="endpoints">The addresses.</param>
public sealed class ListCrmLeadWebhooksQueryHandler(IRepository<CrmLeadWebhookEndpoint> endpoints)
    : IRequestHandler<ListCrmLeadWebhooksQuery, IReadOnlyList<CrmLeadWebhookDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmLeadWebhookDto>> Handle(ListCrmLeadWebhooksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<CrmLeadWebhookDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var found = await endpoints.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(e => e.CreatedAt).Select(CrmLeadWebhookDto.From)];
    }
}
