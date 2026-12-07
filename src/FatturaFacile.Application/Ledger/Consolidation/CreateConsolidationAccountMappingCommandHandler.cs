// <copyright file="CreateConsolidationAccountMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="CreateConsolidationAccountMappingCommand"/>.
/// </summary>
/// <param name="store">The group store.</param>
/// <param name="mappings">The group account mapping repository.</param>
public sealed class CreateConsolidationAccountMappingCommandHandler(ConsolidationGroupStore store, IRepository<ConsolidationAccountMapping> mappings)
    : IRequestHandler<CreateConsolidationAccountMappingCommand, ConsolidationAccountMappingDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationAccountMappingDto> Handle(CreateConsolidationAccountMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationAccountMappingDto> HandleCoreAsync(CreateConsolidationAccountMappingCommand command, CancellationToken cancellationToken)
    {
        var group = await store.GetAsync(command.GroupId, cancellationToken).ConfigureAwait(false);
        var mapping = new ConsolidationAccountMapping(group.Id, command.MemberTenantId!.Value, command.AccountId!.Value, command.GroupAccountCode!, command.GroupAccountName);
        await mappings.AddAsync(mapping, cancellationToken).ConfigureAwait(false);
        return ConsolidationAccountMappingDto.From(mapping);
    }
}
