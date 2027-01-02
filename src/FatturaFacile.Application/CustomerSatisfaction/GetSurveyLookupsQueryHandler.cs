// <copyright file="GetSurveyLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reads the lookups with the active members of the company.
/// </summary>
/// <param name="memberships">The memberships.</param>
/// <param name="directory">The accounts.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class GetSurveyLookupsQueryHandler(
    IRepository<TenantMembership> memberships,
    IMemberDirectory directory,
    ITenantProvider tenantProvider)
    : IRequestHandler<GetSurveyLookupsQuery, SurveyLookupsDto>
{
    /// <inheritdoc/>
    public Task<SurveyLookupsDto> Handle(GetSurveyLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SurveyLookupsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId.GetValueOrDefault();
        var userIds = (await memberships
                .ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken)
                .ConfigureAwait(false))
            .Select(m => m.UserId)
            .ToList();
        var accounts = await directory.ListAsync(userIds, cancellationToken).ConfigureAwait(false);
        return new SurveyLookupsDto
        {
            Members = [.. accounts.OrderBy(a => a.Name, StringComparer.Ordinal).Select(a => new SurveyMemberDto(a.Id, a.Name))],
        };
    }
}
