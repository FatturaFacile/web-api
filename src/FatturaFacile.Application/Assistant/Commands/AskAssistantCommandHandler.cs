// <copyright file="AskAssistantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Application.Assistant.Services;
using MediatR;

namespace FatturaFacile.Application.Assistant.Commands;

/// <summary>
/// Handles <see cref="AskAssistantCommand"/>.
/// </summary>
/// <param name="assistant">The assistant service.</param>
/// <param name="currentUser">The current user service.</param>
/// <param name="tenantProvider">The active tenant provider.</param>
public sealed class AskAssistantCommandHandler(
    AssistantService assistant,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider) : IRequestHandler<AskAssistantCommand, AssistantAnswerDto>
{
    /// <inheritdoc/>
    public Task<AssistantAnswerDto> Handle(AskAssistantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var userId = currentUser.UserId ?? throw new UnauthorizedAccessException("User is not authenticated.");
        var tenantId = tenantProvider.TenantId ?? throw new UnauthorizedAccessException("Tenant is not active.");
        return assistant.AskAsync(userId, tenantId, request.Question, request.ThreadId, cancellationToken);
    }
}
