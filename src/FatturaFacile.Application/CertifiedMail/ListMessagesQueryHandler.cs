// <copyright file="ListMessagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="ListMessagesQuery"/>.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="views">The views.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListMessagesQueryHandler(
    IRepository<CertifiedMessage> messages,
    IRepository<CertifiedMessageAttachment> attachments,
    CertifiedMailViews views,
    IQueryExecutor executor)
    : IRequestHandler<ListMessagesQuery, GridPagedResult<MessageDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<MessageDto>> Handle(ListMessagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<MessageDto>> HandleCoreAsync(ListMessagesQuery request, CancellationToken cancellationToken)
    {
        var query = CertifiedMailFilters.Apply(messages.Query(), attachments.Query(), request);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            CertifiedMailFilters.Order(query, request.Sort).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<MessageDto>(await views.RowsAsync(rows, cancellationToken).ConfigureAwait(false), total, request.Page, request.PerPage);
    }
}
