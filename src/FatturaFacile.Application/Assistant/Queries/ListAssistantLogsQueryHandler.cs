// <copyright file="ListAssistantLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Handles <see cref="ListAssistantLogsQuery"/>.
/// </summary>
/// <param name="logs">The question log repository.</param>
/// <param name="memberships">The tenant membership repository.</param>
/// <param name="currentUser">The current user service.</param>
/// <param name="tenantProvider">The active tenant provider.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListAssistantLogsQueryHandler(
    IRepository<AssistantQuestionLog> logs,
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider,
    IGridQuery gridQuery) : IRequestHandler<ListAssistantLogsQuery, GridResult<AssistantLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AssistantLogDto>> Handle(ListAssistantLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AssistantLogDto>> HandleCoreAsync(ListAssistantLogsQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");
        var tenantId = tenantProvider.TenantId ?? throw new UnauthorizedAccessException("Tenant is not active.");

        var ownMemberships = await memberships.ListAsync(
            m => m.TenantId == tenantId && m.UserId == userId,
            cancellationToken).ConfigureAwait(false);

        if (!ownMemberships.Any(m =>
                string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal)
                || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal)))
        {
            throw AssistantErrors.LogsForbidden();
        }

        var query = logs.Query();

        if (!string.IsNullOrEmpty(request.Outcome))
        {
            var outcome = request.Outcome;
            query = query.Where(l => l.Outcome == outcome);
        }

        if (!string.IsNullOrEmpty(request.UserId) && Guid.TryParse(request.UserId, out var filterUserId))
        {
            query = query.Where(l => l.UserId == filterUserId);
        }

        if (!string.IsNullOrEmpty(request.From)
            && DateOnly.TryParseExact(request.From, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fromDate))
        {
            var fromUtc = fromDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(l => l.CreatedAt >= fromUtc);
        }

        if (!string.IsNullOrEmpty(request.To)
            && DateOnly.TryParseExact(request.To, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var toDate))
        {
            var toExclusiveUtc = toDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(l => l.CreatedAt < toExclusiveUtc);
        }

        var ordered = query.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id);
        var result = await gridQuery.ExecuteAsync(ordered, AssistantListings.Logs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(AssistantPresenter.PresentLog);
    }
}
