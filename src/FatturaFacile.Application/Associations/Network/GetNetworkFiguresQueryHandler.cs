// <copyright file="GetNetworkFiguresQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Network;

/// <summary>
/// Handles <see cref="GetNetworkFiguresQuery"/>. Only the consent rows are read across companies; each affiliate is then
/// counted inside its own tenant.
/// </summary>
/// <param name="gate">The capability gate.</param>
/// <param name="everyLink">The affiliations of every company.</param>
/// <param name="tenants">The companies.</param>
/// <param name="members">The members.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="courses">The courses.</param>
/// <param name="enrolments">The course enrolments.</param>
/// <param name="tenantProvider">The tenant in use.</param>
public sealed class GetNetworkFiguresQueryHandler(
    AssociationCapabilityGate gate,
    ICrossTenantReader<AssociationNetworkLink> everyLink,
    IRepository<Tenant> tenants,
    IRepository<AssociationMember> members,
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationCourse> courses,
    IRepository<AssociationCourseEnrolment> enrolments,
    ITenantProvider tenantProvider)
    : IRequestHandler<GetNetworkFiguresQuery, NetworkFiguresDto>
{
    /// <inheritdoc/>
    public Task<NetworkFiguresDto> Handle(GetNetworkFiguresQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<NetworkFiguresDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireNetworkAsync(cancellationToken).ConfigureAwait(false);
        var parentId = tenantProvider.TenantId ?? throw AssociationErrors.CapabilityForbidden();
        var links = await everyLink.ListAsync(
            l => l.ParentTenantId == parentId && l.Status == AssociationNetworkLink.ActiveStatus && l.ConsentGrantedAt != null,
            cancellationToken).ConfigureAwait(false);
        var ids = links.Where(l => l.TenantId is not null).Select(l => l.TenantId!.Value).Distinct().ToList();
        var companies = await tenants.ListAsync(t => ids.Contains(t.Id), cancellationToken).ConfigureAwait(false);
        var rows = new List<NetworkAffiliateFiguresDto>();
        try
        {
            foreach (var company in companies.Where(t => t.Status == TenantStatus.Active && !t.IsMaintenance).OrderBy(t => t.Name, StringComparer.Ordinal))
            {
                tenantProvider.SetTenant(company.Id);
                rows.Add(new NetworkAffiliateFiguresDto(company.Id, company.Name, await CountAsync(cancellationToken).ConfigureAwait(false)));
            }
        }
        finally
        {
            tenantProvider.SetTenant(parentId);
        }

        return new NetworkFiguresDto(
            rows,
            new NetworkFiguresCountsDto(
                rows.Sum(r => r.Figures.Members),
                rows.Sum(r => r.Figures.ActiveMemberships),
                rows.Sum(r => r.Figures.ActiveCourses),
                rows.Sum(r => r.Figures.CourseParticipants)));
    }

    private async Task<NetworkFiguresCountsDto> CountAsync(CancellationToken cancellationToken)
    {
        var people = await members.ListAsync(m => m.Status == "active", cancellationToken).ConfigureAwait(false);
        var current = await memberships.ListAsync(m => m.Status == AssociationMembership.ActiveStatus, cancellationToken).ConfigureAwait(false);
        var open = await courses.ListAsync(c => c.Status == AssociationCourse.ActiveStatus, cancellationToken).ConfigureAwait(false);
        var enrolled = await enrolments.ListAsync(e => e.Status == AssociationCourseEnrolment.EnrolledStatus, cancellationToken).ConfigureAwait(false);
        return new NetworkFiguresCountsDto(people.Count, current.Count, open.Count, enrolled.Select(e => e.MemberId).Distinct().Count());
    }
}
