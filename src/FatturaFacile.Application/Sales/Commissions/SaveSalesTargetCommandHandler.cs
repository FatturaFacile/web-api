// <copyright file="SaveSalesTargetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="SaveSalesTargetCommand"/> (Laravel "SalesCommissionController::storeTarget").
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="targets">The target repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveSalesTargetCommandHandler(
    CommissionAccessGuard guard,
    IRepository<SalesTarget> targets,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveSalesTargetCommand, SalesTargetDto>
{
    /// <inheritdoc/>
    public Task<SalesTargetDto> Handle(SaveSalesTargetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SalesTargetDto> HandleCoreAsync(SaveSalesTargetCommand command, CancellationToken cancellationToken)
    {
        await guard.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var target = new SalesTarget(
            command.SalesRepresentativeId.Value,
            command.SalesTeamId.Value,
            command.PeriodStart.Value!.Value,
            command.PeriodEnd.Value!.Value,
            Math.Round(command.TargetAmount.Value!.Value, 2, MidpointRounding.AwayFromZero),
            command.Currency.Value!);
        target.AssignTenant(tenants.TenantId);
        await targets.AddAsync(target, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SalesTargetDto>(target);
    }
}
