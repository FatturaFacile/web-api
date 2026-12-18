// <copyright file="CreateRateCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="CreateRateCardCommand"/>.</summary>
/// <param name="access">The project rights.</param>
/// <param name="cards">The rate cards.</param>
/// <param name="projects">The projects.</param>
/// <param name="memberships">The company memberships.</param>
/// <param name="tenants">The current company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CreateRateCardCommandHandler(
    PrjAccess access,
    IRepository<PrjRateCard> cards,
    IRepository<PrjProject> projects,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateRateCardCommand, RateCardDto>
{
    /// <inheritdoc/>
    public Task<RateCardDto> Handle(CreateRateCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicate translated to SQL.")]
    private async Task<RateCardDto> HandleCoreAsync(CreateRateCardCommand request, CancellationToken cancellationToken)
    {
        PrjProject? project = null;
        if (request.ProjectId.Value is { } projectId)
        {
            project = await projects.GetByIdAsync(projectId, cancellationToken).ConfigureAwait(false) ?? throw TimesheetErrors.UnknownProject("project_id");
            await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        var person = request.UserId.Value;
        if (person is { } userId
            && (tenants.TenantId is not { } tenantId
                || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false)))
        {
            throw PrjErrors.AssigneeNotMember();
        }

        // A card for a person ignores the role.
        var role = person is null ? request.Role.Value : null;
        var scope = project?.Id;
        var from = request.ValidFrom.Value;
        var to = request.ValidTo.Value;
        var first = from ?? DateOnly.MinValue;
        var last = to ?? DateOnly.MaxValue;
        if (await cards
                .AnyAsync(
                    c => c.ProjectId == scope && c.UserId == person && c.Role == role
                        && (c.ValidTo == null || c.ValidTo >= first) && (c.ValidFrom == null || c.ValidFrom <= last),
                    cancellationToken)
                .ConfigureAwait(false))
        {
            throw TimesheetErrors.RateCardOverlaps();
        }

        var card = new PrjRateCard
        {
            ProjectId = scope,
            UserId = person,
            Role = role,
            CostRate = CostFigures.Amount(request.CostRate.Value!.Value),
            BillRate = CostFigures.Amount(request.BillRate.Value!.Value),
            ValidFrom = from,
            ValidTo = to,
        };
        if (project is not null)
        {
            card.Currency = project.Currency;
            card.AssignCompany(project.CompanyId);
        }

        await cards.AddAsync(card, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RateCardDto>(card);
    }
}
