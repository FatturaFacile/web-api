// <copyright file="DeleteQuoteApprovalTierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="DeleteQuoteApprovalTierCommand"/>.
/// </summary>
/// <param name="tiers">The approval tiers.</param>
/// <param name="gate">The authorization rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteQuoteApprovalTierCommandHandler(IRepository<QuoteApprovalTier> tiers, QuoteRoleGate gate, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteQuoteApprovalTierCommand, bool>
{
    /// <inheritdoc />
    public Task<bool> Handle(DeleteQuoteApprovalTierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        await gate.EnsureTierManagerAsync(cancellationToken).ConfigureAwait(false);
        var tier = await tiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(QuoteApprovalTier), id);
        tiers.Remove(tier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
