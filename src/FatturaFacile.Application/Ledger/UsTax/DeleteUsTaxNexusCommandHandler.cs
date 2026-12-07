// <copyright file="DeleteUsTaxNexusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="DeleteUsTaxNexusCommand"/>: needs accounting access (Laravel policy "manageSettings"); the nexus is soft-deleted.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="nexuses">The nexus repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteUsTaxNexusCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxNexus> nexuses, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteUsTaxNexusCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteUsTaxNexusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteUsTaxNexusCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var nexus = await nexuses.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.NexusMissing();
        nexuses.Remove(nexus);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
