// <copyright file="DepositChecksCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="DepositChecksCommand"/>.</summary>
/// <param name="writer">The writer.</param>
/// <param name="presentation">The presentation.</param>
/// <param name="reader">The reader.</param>
public sealed class DepositChecksCommandHandler(DiscountListWriter writer, DiscountListPresentation presentation, DiscountListReader reader)
    : IRequestHandler<DepositChecksCommand, DiscountListDto>
{
    /// <inheritdoc/>
    public Task<DiscountListDto> Handle(DepositChecksCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DiscountListDto> HandleCoreAsync(DepositChecksCommand request, CancellationToken cancellationToken)
    {
        var list = await writer.CreateAsync(request.Body, ListTypes.CheckDeposit, cancellationToken).ConfigureAwait(false);
        await presentation.PresentAsync(list, cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(list.Id, cancellationToken).ConfigureAwait(false);
    }
}
