// <copyright file="DetachClmLinkedRecordCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Links;

/// <summary>
/// Handles <see cref="DetachClmLinkedRecordCommand"/>.
/// </summary>
/// <param name="catalogue">The CLM catalogue.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="links">The linked records.</param>
/// <param name="consumed">The consumed value calculator.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DetachClmLinkedRecordCommandHandler(
    ClmCatalogue catalogue,
    IRepository<ClmContractAgreement> contracts,
    IRepository<ClmLinkedRecord> links,
    ClmConsumedValue consumed,
    IUnitOfWork unitOfWork) : IRequestHandler<DetachClmLinkedRecordCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DetachClmLinkedRecordCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DetachClmLinkedRecordCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireContractAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var link = await catalogue.RequireLinkAsync(contract.Id, command.LinkId, cancellationToken).ConfigureAwait(false);
        links.Remove(link);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await consumed.RefreshAsync(contract, cancellationToken).ConfigureAwait(false);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
