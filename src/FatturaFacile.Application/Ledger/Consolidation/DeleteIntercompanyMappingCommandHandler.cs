// <copyright file="DeleteIntercompanyMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="DeleteIntercompanyMappingCommand"/>.
/// </summary>
/// <param name="mappings">The account mapping repository.</param>
public sealed class DeleteIntercompanyMappingCommandHandler(IRepository<IntercompanyAccountMapping> mappings)
    : IRequestHandler<DeleteIntercompanyMappingCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteIntercompanyMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteIntercompanyMappingCommand command, CancellationToken cancellationToken)
    {
        var mapping = await mappings.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ConsolidationErrors.MissingIntercompanyMapping();
        mappings.Remove(mapping);
        return true;
    }
}
