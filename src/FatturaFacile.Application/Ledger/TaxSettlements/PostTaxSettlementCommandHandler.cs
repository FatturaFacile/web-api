// <copyright file="PostTaxSettlementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Handles <see cref="PostTaxSettlementCommand"/>: needs accounting access (Laravel policy "post"). The entry goes through the real
/// journal posting service.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="settlements">The settlement repository.</param>
/// <param name="posting">The settlement posting service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostTaxSettlementCommandHandler(
    LedgerAccountingAccess access,
    IRepository<VatSettlement> settlements,
    VatSettlementPostingService posting,
    IUnitOfWork unitOfWork) : IRequestHandler<PostTaxSettlementCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(PostTaxSettlementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(PostTaxSettlementCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var settlement = await settlements.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TaxSettlementErrors.Missing();
        var posted = await posting.PostAsync(settlement, cancellationToken).ConfigureAwait(false);
        settlements.Update(settlement);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return JournalDto.From(posted);
    }
}
