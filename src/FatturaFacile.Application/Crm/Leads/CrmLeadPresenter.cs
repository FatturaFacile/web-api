// <copyright file="CrmLeadPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Builds lead answers with their source and rating label.</summary>
/// <param name="sources">The sources.</param>
/// <param name="translator">The translator.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CrmLeadPresenter(IRepository<CrmLeadSource> sources, ITranslator translator, IMapper mapper)
{
    /// <summary>Presents leads.</summary>
    /// <param name="leads">The leads.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers in the same order.</returns>
    public Task<IReadOnlyList<CrmLeadDto>> PresentAsync(IReadOnlyList<CrmLead> leads, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(leads);
        return PresentCoreAsync(leads, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmLeadDto>> PresentCoreAsync(IReadOnlyList<CrmLead> leads, CancellationToken cancellationToken)
    {
        var ids = leads.Where(l => l.LeadSourceId is not null).Select(l => l.LeadSourceId!.Value).Distinct().ToList();
        var used = await sources.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var labels = new Dictionary<string, string?>(StringComparer.Ordinal);
        var result = new List<CrmLeadDto>();
        foreach (var lead in leads)
        {
            if (!labels.TryGetValue(lead.Rating, out var label))
            {
                label = await translator.TranslateAsync("crm.rating." + lead.Rating, locale: null, parameters: null, cancellationToken).ConfigureAwait(false);
                labels[lead.Rating] = label;
            }

            var dto = mapper.Map<CrmLeadDto>(lead);
            var person = $"{lead.FirstName} {lead.LastName}".Trim();
            dto.FullName = person.Length > 0 ? person : lead.CompanyName ?? lead.Email ?? string.Empty;
            dto.RatingLabel = label ?? lead.Rating;
            dto.ScoreBreakdown = string.IsNullOrEmpty(lead.ScoreBreakdown) ? [] : JsonSerializer.Deserialize<List<object>>(lead.ScoreBreakdown) ?? [];
            dto.ScoredAt = lead.ScoreCalculatedAt;
            dto.StateRegion = lead.Region;
            dto.EmployeeCount = lead.CompanySize;
            dto.AnnualRevenueEstimate = lead.EstimatedRevenue;
            dto.Tags = CrmText.ReadTags(lead.Tags);
            dto.LeadSource = used.FirstOrDefault(s => s.Id == lead.LeadSourceId) is { } source
                ? new CrmLeadSourceDto { Id = source.Id, Code = source.Code, Name = source.Name }
                : null;
            result.Add(dto);
        }

        return result;
    }
}
