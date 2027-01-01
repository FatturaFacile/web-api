// <copyright file="GetAccessLimitsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Admin;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Handles <see cref="GetAccessLimitsQuery"/>.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="tenantProvider">The current company.</param>
public sealed class GetAccessLimitsQueryHandler(MemberAdministration administration, ITenantProvider tenantProvider) : IRequestHandler<GetAccessLimitsQuery, TenantPlanDto>
{
    /// <inheritdoc />
    public Task<TenantPlanDto> Handle(GetAccessLimitsQuery request, CancellationToken cancellationToken) =>
        administration.PlanAsync(tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required."), cancellationToken);
}
