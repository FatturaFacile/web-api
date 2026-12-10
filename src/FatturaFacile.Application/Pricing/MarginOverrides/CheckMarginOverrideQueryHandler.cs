// <copyright file="CheckMarginOverrideQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Application.Pricing.Resolution;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Handles <see cref="CheckMarginOverrideQuery"/> (Laravel "MarginApprovalController::check").
/// </summary>
/// <param name="documents">The document loader.</param>
/// <param name="guardrail">The margin guardrail.</param>
public sealed class CheckMarginOverrideQueryHandler(MarginDocumentLoader documents, MarginGuardrail guardrail) : IRequestHandler<CheckMarginOverrideQuery, MarginCheckDto>
{
    /// <inheritdoc/>
    public Task<MarginCheckDto> Handle(CheckMarginOverrideQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MarginCheckDto> HandleCoreAsync(CheckMarginOverrideQuery query, CancellationToken cancellationToken)
    {
        var document = await documents.LoadAsync(query.DocumentType, query.DocumentId, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.MarginDocument();
        var evaluations = await guardrail.EvaluateDocumentAsync(document, cancellationToken).ConfigureAwait(false);
        var summary = MarginGuardrail.Summarize([.. evaluations]);
        var approved = await guardrail.HasApprovalAsync(query.DocumentType, query.DocumentId, cancellationToken).ConfigureAwait(false);
        return new MarginCheckDto(
            summary.Status,
            PricingMath.Format(summary.MarginPercent, 2),
            PricingMath.Format(summary.ThresholdPercent, 2),
            [.. evaluations.Select(MarginLineDto.From)],
            approved);
    }
}
