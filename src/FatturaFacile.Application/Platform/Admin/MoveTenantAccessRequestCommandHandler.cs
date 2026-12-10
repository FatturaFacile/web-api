// <copyright file="MoveTenantAccessRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="MoveTenantAccessRequestCommand"/>: an unknown target company is a validation error (422).
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="decider">The shared decision steps.</param>
/// <param name="outcome">The shared closing steps.</param>
public sealed class MoveTenantAccessRequestCommandHandler(IRepository<Tenant> tenants, TenantAccessRequestDecider decider, TenantAccessRequestOutcome outcome)
    : IRequestHandler<MoveTenantAccessRequestCommand, TenantAccessRequestDto>
{
    /// <inheritdoc/>
    public Task<TenantAccessRequestDto> Handle(MoveTenantAccessRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TenantAccessRequestDto> HandleCoreAsync(MoveTenantAccessRequestCommand command, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(command.TenantId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("tenant_id", "The selected tenant id is invalid.");
        var (request, account) = await decider.LoadDecidableAsync(command.RequestId, cancellationToken).ConfigureAwait(false);
        await decider.GrantAccessAsync(request, tenant.Id, command.Role ?? TenantRoles.Member, cancellationToken).ConfigureAwait(false);
        return await outcome.CompleteAsync(request, account, SecurityAuditEvents.AccessRequestMoved, cancellationToken).ConfigureAwait(false);
    }
}
