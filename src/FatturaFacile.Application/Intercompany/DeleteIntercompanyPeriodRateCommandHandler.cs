// <copyright file="DeleteIntercompanyPeriodRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="DeleteIntercompanyPeriodRateCommand"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="rates">The period rates.</param>
/// <param name="groups">The groups.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteIntercompanyPeriodRateCommandHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyPeriodRate> rates,
    IRepository<ConsolidationGroup> groups,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteIntercompanyPeriodRateCommand>
{
    /// <inheritdoc />
    public Task Handle(DeleteIntercompanyPeriodRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteIntercompanyPeriodRateCommand request, CancellationToken cancellationToken)
    {
        var rate = await rates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw IntercompanyErrors.Missing();

        // The rate outlives the group that last saved it: the access check applies while that group is there.
        if (await groups.AnyAsync(g => g.Id == rate.GroupId, cancellationToken).ConfigureAwait(false))
        {
            _ = await scope.GetAsync(rate.GroupId, cancellationToken).ConfigureAwait(false);
        }

        rates.Remove(rate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
