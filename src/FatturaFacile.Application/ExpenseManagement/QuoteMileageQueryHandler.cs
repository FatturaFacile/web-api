// <copyright file="QuoteMileageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="QuoteMileageQuery"/>.</summary>
/// <param name="actors">The actors.</param>
/// <param name="mileage">The mileage service.</param>
public sealed class QuoteMileageQueryHandler(ExpenseActors actors, ExpenseMileageService mileage)
    : IRequestHandler<QuoteMileageQuery, ExpenseMileageQuoteDto>
{
    /// <inheritdoc/>
    public async Task<ExpenseMileageQuoteDto> Handle(QuoteMileageQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        return await mileage.QuoteAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
