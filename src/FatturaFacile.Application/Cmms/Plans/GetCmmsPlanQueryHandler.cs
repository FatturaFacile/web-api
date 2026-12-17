// <copyright file="GetCmmsPlanQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Handles <see cref="GetCmmsPlanQuery"/>.</summary>
/// <param name="book">The plan reader.</param>
public sealed class GetCmmsPlanQueryHandler(CmmsPlanBook book) : IRequestHandler<GetCmmsPlanQuery, CmmsPlanDto>
{
    /// <inheritdoc/>
    public Task<CmmsPlanDto> Handle(GetCmmsPlanQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsPlanDto> HandleCoreAsync(GetCmmsPlanQuery request, CancellationToken cancellationToken)
    {
        var plan = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
