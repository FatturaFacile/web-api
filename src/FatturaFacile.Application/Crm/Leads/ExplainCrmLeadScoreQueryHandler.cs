// <copyright file="ExplainCrmLeadScoreQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="ExplainCrmLeadScoreQuery"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="scorer">The scorer.</param>
public sealed class ExplainCrmLeadScoreQueryHandler(IRepository<CrmLead> leads, CrmLeadScorer scorer)
    : IRequestHandler<ExplainCrmLeadScoreQuery, CrmScoreExplanationDto>
{
    /// <inheritdoc/>
    public Task<CrmScoreExplanationDto> Handle(ExplainCrmLeadScoreQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmScoreExplanationDto> HandleCoreAsync(ExplainCrmLeadScoreQuery request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        return new CrmScoreExplanationDto
        {
            LeadId = lead.Id,
            Score = lead.Score,
            Rating = lead.Rating,
            Model = lead.ScoreModel,
            Breakdown = string.IsNullOrEmpty(lead.ScoreBreakdown) ? [] : JsonSerializer.Deserialize<List<object>>(lead.ScoreBreakdown) ?? [],
            CalculatedAt = lead.ScoreCalculatedAt,
            Current = await scorer.EvaluateAsync(lead, cancellationToken).ConfigureAwait(false),
        };
    }
}
