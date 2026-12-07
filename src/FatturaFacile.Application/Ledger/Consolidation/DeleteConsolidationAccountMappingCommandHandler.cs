// <copyright file="DeleteConsolidationAccountMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteConsolidationAccountMappingCommand"/>.
/// </summary>
/// <param name="mappings">The group account mapping repository.</param>
public sealed class DeleteConsolidationAccountMappingCommandHandler(IRepository<ConsolidationAccountMapping> mappings)
    : IRequestHandler<DeleteConsolidationAccountMappingCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteConsolidationAccountMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteConsolidationAccountMappingCommand command, CancellationToken cancellationToken)
    {
        var mapping = await mappings.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ConsolidationErrors.MissingAccountMapping();
        mappings.Remove(mapping);
        return true;
    }
}
