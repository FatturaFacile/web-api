// <copyright file="DeleteUsTaxRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="DeleteUsTaxRateCommand"/>: needs accounting access (Laravel policy "manageSettings"); the rate is soft-deleted.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="rates">The rate repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteUsTaxRateCommandHandler(LedgerAccountingAccess access, IRepository<UsTaxRate> rates, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteUsTaxRateCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteUsTaxRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteUsTaxRateCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rate = await rates.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw UsTaxErrors.RateMissing();
        rates.Remove(rate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
