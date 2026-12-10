// <copyright file="UpdateClmObligationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Handles <see cref="UpdateClmObligationCommand"/>: the fields that are sent and filled change, the others keep their value.
/// </summary>
/// <param name="obligations">The obligations.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateClmObligationCommandHandler(IRepository<ClmContractObligation> obligations, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateClmObligationCommand, ClmObligationDto>
{
    /// <inheritdoc/>
    public Task<ClmObligationDto> Handle(UpdateClmObligationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ClmObligationDto> HandleCoreAsync(UpdateClmObligationCommand command, CancellationToken cancellationToken)
    {
        var obligation = await obligations.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ClmErrors.ObligationNotFound();
        obligation.Revise(
            command.Title.Value,
            command.Description.Value,
            command.ObligationType.Value,
            command.DueDate.Value,
            ClmObligationRules.NormalizeRule(command.RecurrenceRule.Value),
            command.Status.Value);
        if (command.OwnerUserId.Value is { } owner)
        {
            obligation.AssignOwner(owner);
        }

        obligations.Update(obligation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ClmPresenter.PresentObligation(obligation);
    }
}
