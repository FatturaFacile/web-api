// <copyright file="CreateDiscountListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>Handles <see cref="CreateDiscountListCommand"/>.</summary>
/// <param name="writer">The writer.</param>
/// <param name="reader">The reader.</param>
public sealed class CreateDiscountListCommandHandler(DiscountListWriter writer, DiscountListReader reader)
    : IRequestHandler<CreateDiscountListCommand, DiscountListDto>
{
    /// <inheritdoc/>
    public Task<DiscountListDto> Handle(CreateDiscountListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DiscountListDto> HandleCoreAsync(CreateDiscountListCommand request, CancellationToken cancellationToken)
    {
        var list = await writer.CreateAsync(request.Body, request.Body.ListType.Value!, cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(list.Id, cancellationToken).ConfigureAwait(false);
    }
}
