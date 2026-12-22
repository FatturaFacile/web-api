// <copyright file="GetAssistantCatalogueQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Application.Assistant.Services;
using MediatR;

namespace FatturaFacile.Application.Assistant.Queries;

/// <summary>
/// Handles <see cref="GetAssistantCatalogueQuery"/>.
/// </summary>
/// <param name="assistant">The assistant service.</param>
/// <param name="currentUser">The current user service.</param>
/// <param name="tenantProvider">The active tenant provider.</param>
public sealed class GetAssistantCatalogueQueryHandler(
    AssistantService assistant,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider) : IRequestHandler<GetAssistantCatalogueQuery, IReadOnlyList<AssistantCatalogueEntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AssistantCatalogueEntryDto>> Handle(
        GetAssistantCatalogueQuery request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");
        var tenantId = tenantProvider.TenantId ?? throw new UnauthorizedAccessException("Tenant is not active.");
        return assistant.AvailableToAsync(userId, tenantId, cancellationToken);
    }
}
