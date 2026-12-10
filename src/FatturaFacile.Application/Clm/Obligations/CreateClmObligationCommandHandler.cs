// <copyright file="CreateClmObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Handles <see cref="CreateClmObligationCommand"/>.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="obligations">The obligations.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateClmObligationCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractObligation> obligations,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateClmObligationCommand, ClmObligationDto>
{
    /// <inheritdoc/>
    public Task<ClmObligationDto> Handle(CreateClmObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmObligationDto> HandleCoreAsync(CreateClmObligationCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var obligation = new ClmContractObligation(contract.Id, command.Title.Value!, command.ObligationType.Value!, command.DueDate.Value!.Value);
        obligation.AssignTenant(contract.TenantId);
        obligation.Describe(command.Description.Value, ClmObligationRules.NormalizeRule(command.RecurrenceRule.Value));
        obligation.AssignOwner(command.OwnerUserId.Value ?? currentUser.UserId);
        await obligations.AddAsync(obligation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentObligation(obligation);
    }
}
