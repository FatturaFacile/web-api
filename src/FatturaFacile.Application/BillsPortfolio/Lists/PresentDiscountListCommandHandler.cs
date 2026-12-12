// <copyright file="PresentDiscountListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="PresentDiscountListCommand"/>.</summary>
/// <param name="presentation">The presentation.</param>
/// <param name="reader">The reader.</param>
public sealed class PresentDiscountListCommandHandler(DiscountListPresentation presentation, DiscountListReader reader)
    : IRequestHandler<PresentDiscountListCommand, DiscountListDto>
{
    /// <inheritdoc/>
    public Task<DiscountListDto> Handle(PresentDiscountListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DiscountListDto> HandleCoreAsync(PresentDiscountListCommand request, CancellationToken cancellationToken)
    {
        var list = await reader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await presentation.PresentAsync(list, cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(list.Id, cancellationToken).ConfigureAwait(false);
    }
}
