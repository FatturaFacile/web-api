// <copyright file="GetAccrualQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="GetAccrualQuery"/>.
/// </summary>
/// <param name="accruals">The accrual repository.</param>
/// <param name="entries">The journal repository.</param>
public sealed class GetAccrualQueryHandler(IRepository<Accrual> accruals, IRepository<JournalEntry> entries) : IRequestHandler<GetAccrualQuery, AccrualDto>
{
    /// <inheritdoc/>
    public Task<AccrualDto> Handle(GetAccrualQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccrualDto> HandleCoreAsync(GetAccrualQuery request, CancellationToken cancellationToken)
    {
        var accrual = await accruals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AccrualErrors.Missing();
        var entry = accrual.JournalEntryId is { } id ? await entries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return AccrualDto.From(accrual, entry);
    }
}
