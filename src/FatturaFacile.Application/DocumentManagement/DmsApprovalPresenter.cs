// <copyright file="DmsApprovalPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Builds the approval requests and templates returned to clients.</summary>
/// <param name="documents">The documents.</param>
/// <param name="steps">The steps of the templates.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DmsApprovalPresenter(
    IRepository<DmsDocument> documents,
    IRepository<DmsApprovalTemplateStep> steps,
    IRepository<DmsApprovalDecision> decisions,
    IMapper mapper)
{
    /// <summary>Presents requests with the title of the document, the step that waits and, when asked, the decisions.</summary>
    /// <param name="requests">The requests.</param>
    /// <param name="withDecisions">True to list the decisions taken so far.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requests, in the same order.</returns>
    public Task<IReadOnlyList<DmsApprovalRequestDto>> PresentAsync(IReadOnlyList<DmsApprovalRequest> requests, bool withDecisions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requests);
        return PresentCoreAsync(requests, withDecisions, cancellationToken);
    }

    /// <summary>Presents templates with their steps in order.</summary>
    /// <param name="templates">The templates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates, in the same order.</returns>
    public Task<IReadOnlyList<DmsApprovalTemplateDto>> PresentTemplatesAsync(IReadOnlyList<DmsApprovalTemplate> templates, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(templates);
        return PresentTemplatesCoreAsync(templates, cancellationToken);
    }

    private async Task<IReadOnlyList<DmsApprovalRequestDto>> PresentCoreAsync(IReadOnlyList<DmsApprovalRequest> requests, bool withDecisions, CancellationToken cancellationToken)
    {
        if (requests.Count == 0)
        {
            return [];
        }

        var documentIds = requests.Select(r => r.DocumentId).Distinct().ToArray();
        var titles = (await documents.ListAsync(d => documentIds.Contains(d.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id, d => d.Title);
        var templateIds = requests.Where(r => r.TemplateId is not null).Select(r => r.TemplateId!.Value).Distinct().ToArray();
        var stepRows = await steps.ListAsync(s => templateIds.Contains(s.TemplateId), cancellationToken).ConfigureAwait(false);
        var requestIds = requests.Select(r => r.Id).ToArray();
        var decisionRows = withDecisions
            ? await decisions.ListAsync(d => requestIds.Contains(d.RequestId), cancellationToken).ConfigureAwait(false)
            : [];
        return [.. requests.Select(request => Present(request, titles, stepRows, decisionRows, withDecisions))];
    }

    private async Task<IReadOnlyList<DmsApprovalTemplateDto>> PresentTemplatesCoreAsync(IReadOnlyList<DmsApprovalTemplate> templates, CancellationToken cancellationToken)
    {
        if (templates.Count == 0)
        {
            return [];
        }

        var ids = templates.Select(t => t.Id).ToArray();
        var rows = await steps.ListAsync(s => ids.Contains(s.TemplateId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. templates.Select(template => mapper.Map<DmsApprovalTemplateDto>(template) with
            {
                Steps = [.. rows.Where(s => s.TemplateId == template.Id).OrderBy(s => s.Position).Select(s => mapper.Map<DmsApprovalStepDto>(s))],
            }),
        ];
    }

    private DmsApprovalRequestDto Present(
        DmsApprovalRequest request,
        Dictionary<Guid, string> titles,
        IReadOnlyList<DmsApprovalTemplateStep> stepRows,
        IReadOnlyList<DmsApprovalDecision> decisionRows,
        bool withDecisions)
    {
        var own = stepRows.Where(s => s.TemplateId == request.TemplateId).ToList();
        var current = DmsApprovalRules.CurrentStep(request, own);
        return mapper.Map<DmsApprovalRequestDto>(request) with
        {
            DocumentTitle = titles.GetValueOrDefault(request.DocumentId),
            CurrentStepDetail = current is null ? null : mapper.Map<DmsApprovalStepDto>(current),
            Decisions = withDecisions
                ? [.. decisionRows.Where(d => d.RequestId == request.Id).OrderBy(d => d.DecidedAt).ThenBy(d => d.StepPosition).Select(mapper.Map<DmsApprovalDecisionDto>)]
                : null,
        };
    }
}
