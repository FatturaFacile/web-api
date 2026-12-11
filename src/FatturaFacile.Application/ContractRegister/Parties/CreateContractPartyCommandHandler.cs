// <copyright file="CreateContractPartyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Parties;

/// <summary>
/// Handles <see cref="CreateContractPartyCommand"/>.
/// </summary>
/// <param name="book">The contract register book.</param>
/// <param name="parties">The parties.</param>
/// <param name="names">The name resolver.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateContractPartyCommandHandler(
    ContractRegisterBook book,
    IRepository<ContractParty> parties,
    ContractPartyNames names,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateContractPartyCommand, ContractPartyDto>
{
    /// <inheritdoc/>
    public Task<ContractPartyDto> Handle(CreateContractPartyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ContractPartyDto> HandleCoreAsync(CreateContractPartyCommand command, CancellationToken cancellationToken)
    {
        var contract = await book.RequireContractAsync(command.Kind, command.ContractId, cancellationToken).ConfigureAwait(false);
        var type = command.PartyType.Value!;
        var role = command.Role.Value!;
        var partyId = command.PartyId.Value;
        var name = command.Name.Value;
        var same = await parties.ListAsync(p => p.ContractKind == command.Kind && p.ContractId == contract.Id && p.PartyType == type && p.Role == role, cancellationToken).ConfigureAwait(false);
        var duplicate = string.Equals(type, ContractPartyTypes.External, StringComparison.Ordinal)
            ? same.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
            : same.Any(p => p.PartyId == partyId);
        if (duplicate)
        {
            throw ContractRegisterErrors.PartyRoleExists();
        }

        var party = new ContractParty(command.Kind, contract.Id, type, partyId, role, new ContractPartyDetails(name, command.Email.Value, command.Notes.Value));
        party.AssignTenant(tenants.TenantId);
        await parties.AddAsync(party, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await names.PresentAsync(party, cancellationToken).ConfigureAwait(false);
    }
}
