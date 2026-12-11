// <copyright file="DeleteContractPartyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Handles <see cref="DeleteContractPartyCommand"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="parties">The parties.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteContractPartyCommandHandler(ContractRegisterBook book, IRepository<ContractParty> parties, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContractPartyCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteContractPartyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteContractPartyCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var found = await parties.ListAsync(p => p.Id == command.PartyId && p.ContractKind == command.Kind && p.ContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var party = found.FirstOrDefault() ?? throw ContractRegisterErrors.PartyNotFound();
        parties.Remove(party);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
