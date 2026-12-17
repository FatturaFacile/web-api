// <copyright file="PflTemplateCopy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Builds a project and its plan from a template, with dates shifted to the new start.</summary>
public static class PflTemplateCopy
{
    /// <summary>Creates the project; blank overrides keep the template values.</summary>
    /// <param name="template">The template.</param>
    /// <param name="fields">The overrides.</param>
    /// <param name="today">The default start.</param>
    /// <returns>The project and the shift in days.</returns>
    public static (PflProject Project, int OffsetDays) Project(PflProject template, PflProjectFields fields, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(fields);
        var start = fields.StartDate.Value ?? today;
        var offset = start.DayNumber - (template.StartDate ?? start).DayNumber;
        var project = new PflProject
        {
            ProjectCode = fields.ProjectCode.Value!,
            Name = fields.Name.Value ?? template.Name,
            Description = fields.Description.Value ?? template.Description,
            LegalEntityId = fields.LegalEntityId.Value ?? template.LegalEntityId,
            CustomerId = fields.CustomerId.Value ?? template.CustomerId,
            ProjectManagerUserId = fields.ProjectManagerId.Value ?? template.ProjectManagerUserId,
            ProjectType = fields.ProjectType.Value ?? template.ProjectType,
            BillingModel = fields.BillingModel.Value ?? template.BillingModel,
            CostCenterId = fields.CostCenterId.Value ?? template.CostCenterId,
            StartDate = start,
            TargetEndDate = template.TargetEndDate?.AddDays(offset),
            Status = fields.Status.Value ?? PflVocabulary.Planning,
            CupCode = fields.CupCode.Value ?? template.CupCode,
            CigCode = fields.CigCode.Value ?? template.CigCode,
            ContractNumber = fields.ContractNumber.Value ?? template.ContractNumber,
            ConventionCode = fields.ConventionCode.Value ?? template.ConventionCode,
            PaDocumentType = fields.PaDocumentType.Value ?? template.PaDocumentType,
        };
        project.AssignCompany(template.CompanyId);
        return (project, offset);
    }

    /// <summary>Copies the WBS without actuals, progress and assignees.</summary>
    /// <param name="project">The new project.</param>
    /// <param name="source">The template nodes.</param>
    /// <param name="offsetDays">The shift of the dates.</param>
    /// <returns>The new nodes keyed by the template node.</returns>
    public static IReadOnlyDictionary<Guid, PflWbsNode> Nodes(PflProject project, IEnumerable<PflWbsNode> source, int offsetDays)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(source);
        var originals = source.ToList();
        var copies = originals.ToDictionary(n => n.Id, n => Node(project, n, offsetDays));
        foreach (var original in originals)
        {
            if (original.ParentNodeId is { } parent && copies.TryGetValue(parent, out var copy))
            {
                copies[original.Id].ParentNodeId = copy.Id;
            }
        }

        return copies;
    }

    /// <summary>Copies the links whose two ends were copied.</summary>
    /// <param name="project">The new project.</param>
    /// <param name="source">The template links.</param>
    /// <param name="nodes">The new nodes keyed by the template node.</param>
    /// <returns>The new links.</returns>
    public static IReadOnlyList<PflDependency> Dependencies(PflProject project, IEnumerable<PflDependency> source, IReadOnlyDictionary<Guid, PflWbsNode> nodes)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(nodes);
        List<PflDependency> links = [];
        foreach (var link in source)
        {
            if (nodes.TryGetValue(link.PredecessorNodeId, out var predecessor) && nodes.TryGetValue(link.SuccessorNodeId, out var successor))
            {
                var copy = new PflDependency
                {
                    ProjectId = project.Id,
                    PredecessorNodeId = predecessor.Id,
                    SuccessorNodeId = successor.Id,
                    DependencyType = link.DependencyType,
                    LagDays = link.LagDays,
                };
                copy.AssignCompany(project.CompanyId);
                links.Add(copy);
            }
        }

        return links;
    }

    private static PflWbsNode Node(PflProject project, PflWbsNode source, int offsetDays)
    {
        var node = new PflWbsNode
        {
            ProjectId = project.Id,
            WbsCode = source.WbsCode,
            SortOrder = source.SortOrder,
            Title = source.Title,
            Description = source.Description,
            AssignedRole = source.AssignedRole,
            NodeType = source.NodeType,
            DurationDays = source.DurationDays,
            PlannedHours = source.PlannedHours,
            PlannedCost = source.PlannedCost,
            PlannedRevenue = source.PlannedRevenue,
            StartDate = source.StartDate?.AddDays(offsetDays),
            EndDate = source.EndDate?.AddDays(offsetDays),
        };
        node.AssignCompany(project.CompanyId);
        return node;
    }
}
