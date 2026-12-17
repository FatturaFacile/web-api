// <copyright file="PflProjectBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Reads portfolio projects and applies the sent fields.</summary>
/// <param name="projects">The portfolio projects.</param>
public sealed class PflProjectBook(IRepository<PflProject> projects)
{
    /// <summary>Copies the sent fields; the ones left out keep their value.</summary>
    /// <param name="project">The project.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(PflProject project, PflProjectFields fields)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(fields);
        project.ProjectCode = fields.ProjectCode.Value ?? project.ProjectCode;
        project.Name = fields.Name.Value ?? project.Name;
        project.ProjectType = fields.ProjectType.Value ?? project.ProjectType;
        project.BillingModel = fields.BillingModel.Value ?? project.BillingModel;
        project.Status = fields.Status.Value ?? project.Status;
        project.IsTemplate = fields.IsTemplate.Value ?? project.IsTemplate;
        project.Description = fields.Description.Or(project.Description);
        project.CupCode = fields.CupCode.Or(project.CupCode);
        project.CigCode = fields.CigCode.Or(project.CigCode);
        project.ContractNumber = fields.ContractNumber.Or(project.ContractNumber);
        project.ConventionCode = fields.ConventionCode.Or(project.ConventionCode);
        project.PaDocumentType = fields.PaDocumentType.Or(project.PaDocumentType);
        project.TemplateName = fields.TemplateName.Or(project.TemplateName);
        project.StartDate = fields.StartDate.Or(project.StartDate);
        project.TargetEndDate = fields.TargetEndDate.Or(project.TargetEndDate);
        project.CustomerId = fields.CustomerId.Or(project.CustomerId);
        project.ProjectManagerUserId = fields.ProjectManagerId.Or(project.ProjectManagerUserId);
        project.CostCenterId = fields.CostCenterId.Or(project.CostCenterId);
        project.LegalEntityId = fields.LegalEntityId.Or(project.LegalEntityId);
    }

    /// <summary>Refuses a project that ends before it starts.</summary>
    /// <param name="project">The changed project.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The end precedes the start.</exception>
    public static void EnsureDates(PflProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        if (project.TargetEndDate < project.StartDate)
        {
            throw PflErrors.EndBeforeStart();
        }
    }

    /// <summary>Reads a project of the current company.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The found project.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The project does not exist.</exception>
    public async Task<PflProject> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await projects.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PflErrors.ProjectNotFound();
}
