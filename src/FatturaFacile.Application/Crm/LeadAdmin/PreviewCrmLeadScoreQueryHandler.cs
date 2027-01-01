// <copyright file="PreviewCrmLeadScoreQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="PreviewCrmLeadScoreQuery"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="scorer">The scorer.</param>
public sealed class PreviewCrmLeadScoreQueryHandler(IRepository<CrmLead> leads, CrmLeadScorer scorer)
    : IRequestHandler<PreviewCrmLeadScoreQuery, CrmScoreResult>
{
    /// <inheritdoc/>
    public Task<CrmScoreResult> Handle(PreviewCrmLeadScoreQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmScoreResult> HandleCoreAsync(PreviewCrmLeadScoreQuery request, CancellationToken cancellationToken)
    {
        CrmLead lead;
        if (request.LeadId is { } id)
        {
            lead = await leads.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CrmReferences.Unknown("lead_id");
        }
        else
        {
            var values = request.Lead ?? new CrmScorePreviewLead();
            lead = new CrmLead
            {
                CompanyName = values.CompanyName,
                Title = values.Title,
                Email = values.Email,
                Phone = values.Phone,
                Website = values.Website,
                Country = values.Country ?? string.Empty,
                Region = values.StateRegion,
                Industry = values.Industry,
                ProductLine = values.ProductLine,
                VatNumber = values.VatNumber,
                CompanySize = values.EmployeeCount,
                EstimatedRevenue = values.AnnualRevenueEstimate,
                EstimatedBudget = values.EstimatedBudget,
            };
        }

        return await scorer.EvaluateAsync(lead, cancellationToken).ConfigureAwait(false);
    }
}
