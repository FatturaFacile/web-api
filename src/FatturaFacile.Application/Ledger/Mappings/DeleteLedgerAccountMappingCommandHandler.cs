// <copyright file="DeleteLedgerAccountMappingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Handles <see cref="DeleteLedgerAccountMappingCommand"/> (Laravel "DeleteAccountMappingHandler").
/// </summary>
/// <param name="mappings">The mapping repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLedgerAccountMappingCommandHandler(IRepository<LedgerAccountMapping> mappings, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLedgerAccountMappingCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteLedgerAccountMappingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteLedgerAccountMappingCommand command, CancellationToken cancellationToken)
    {
        var mapping = await mappings.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw LedgerErrors.MappingMissing();
        mappings.Remove(mapping);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
