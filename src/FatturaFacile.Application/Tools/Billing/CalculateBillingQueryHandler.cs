// <copyright file="CalculateBillingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Handles <see cref="CalculateBillingQuery"/>.</summary>
/// <param name="texts">The translated labels.</param>
public sealed class CalculateBillingQueryHandler(ToolTexts texts) : IRequestHandler<CalculateBillingQuery, BillingDto>
{
    /// <inheritdoc/>
    public Task<BillingDto> Handle(CalculateBillingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingDto> HandleCoreAsync(CalculateBillingQuery request, CancellationToken cancellationToken)
    {
        var title = await BillingLabels.TitleAsync(texts, request.Tool, request.Input.Language, cancellationToken).ConfigureAwait(false);
        return BillingBuilder.Build(request.Tool, request.Input, title).Result;
    }
}
