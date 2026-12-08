// <copyright file="FinalizeItalianVatAnnualCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Closes the year: only a reconciled position is finalized, so the amounts of the annual return are the booked ones.
/// </summary>
/// <param name="annual">The annual.</param>
/// <param name="reconciliations">The ItalianVatAnnualReconciliation repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FinalizeItalianVatAnnualCommandHandler(
    ItalianVatAnnualService annual,
    IRepository<ItalianVatAnnualReconciliation> reconciliations,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<FinalizeItalianVatAnnualCommand, ItalianVatAnnualDto>
{
    /// <inheritdoc />
    public Task<ItalianVatAnnualDto> Handle(FinalizeItalianVatAnnualCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatAnnualDto> HandleCoreAsync(FinalizeItalianVatAnnualCommand command, CancellationToken cancellationToken)
    {
        var reconciliation = await annual.CalculateAsync(command.Year, cancellationToken).ConfigureAwait(false);
        if (!reconciliation.IsReconciled)
        {
            throw ItalianVatRefusals.AnnualNotReconciled(command.Year, reconciliation.Difference);
        }

        reconciliation.Close(clock.UtcNow, currentUser.UserId);
        reconciliations.Update(reconciliation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ItalianVatAnnualPresenter.Present(reconciliation);
    }
}
