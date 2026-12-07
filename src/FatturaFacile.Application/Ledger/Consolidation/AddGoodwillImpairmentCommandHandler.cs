// <copyright file="AddGoodwillImpairmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="AddGoodwillImpairmentCommand"/>: the acquisition is returned with all its impairments.
/// </summary>
/// <param name="store">The acquisition store.</param>
/// <param name="impairments">The impairment repository.</param>
/// <param name="unitOfWork">The unit of work, saved before the acquisition is read back with its new impairment.</param>
public sealed class AddGoodwillImpairmentCommandHandler(ConsolidationAcquisitionStore store, IRepository<ConsolidationGoodwillImpairment> impairments, IUnitOfWork unitOfWork)
    : IRequestHandler<AddGoodwillImpairmentCommand, ConsolidationAcquisitionDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationAcquisitionDto> Handle(AddGoodwillImpairmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationAcquisitionDto> HandleCoreAsync(AddGoodwillImpairmentCommand command, CancellationToken cancellationToken)
    {
        var acquisition = await store.GetAsync(command.AcquisitionId, cancellationToken).ConfigureAwait(false);
        await impairments.AddAsync(new ConsolidationGoodwillImpairment(acquisition.Id, command.FiscalYear!.Value, command.Amount!.Value), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(acquisition, cancellationToken).ConfigureAwait(false);
    }
}
