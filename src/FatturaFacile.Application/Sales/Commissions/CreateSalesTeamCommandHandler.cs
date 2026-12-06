// <copyright file="CreateSalesTeamCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="CreateSalesTeamCommand"/> (Laravel "SalesCommissionController::storeTeam"): creates the team and moves
/// the listed representatives into it.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="teams">The team repository.</param>
/// <param name="representatives">The representative repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateSalesTeamCommandHandler(
    CommissionAccessGuard guard,
    IRepository<SalesTeam> teams,
    IRepository<SalesRepresentative> representatives,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateSalesTeamCommand, SalesTeamDto>
{
    /// <inheritdoc/>
    public Task<SalesTeamDto> Handle(CreateSalesTeamCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesTeamDto> HandleCoreAsync(CreateSalesTeamCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var team = new SalesTeam(command.Name.Value!);
        team.AssignTenant(tenants.TenantId);
        await teams.AddAsync(team, cancellationToken).ConfigureAwait(false);
        var ids = (command.SalesRepresentativeIds.Value ?? []).Select(id => Guid.Parse(id, CultureInfo.InvariantCulture)).Distinct().ToList();
        foreach (var member in await representatives.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false))
        {
            member.AssignToTeam(team.Id);
            representatives.Update(member);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SalesTeamDto>(team);
    }
}
