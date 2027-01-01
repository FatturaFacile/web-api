// <copyright file="ConvertCrmOpportunityToProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="ConvertCrmOpportunityToProjectCommand"/>.</summary>
/// <param name="opportunities">The opportunities.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="quoteItems">The quote items.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertCrmOpportunityToProjectCommandHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmAccount> accounts,
    IRepository<PrjProject> projects,
    IRepository<PrjWbsNode> nodes,
    IRepository<QuoteItem> quoteItems,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConvertCrmOpportunityToProjectCommand, CrmProjectLinkDto>
{
    /// <inheritdoc/>
    public Task<CrmProjectLinkDto> Handle(ConvertCrmOpportunityToProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task SeedWorkPackagesAsync(Guid projectId, Guid quoteId, CancellationToken cancellationToken)
    {
        var items = await quoteItems.ListAsync(i => i.QuoteId == quoteId, cancellationToken).ConfigureAwait(false);
        var order = 0;
        foreach (var item in items.Where(i => !i.IsOptional && i.IsSelected).OrderBy(i => i.Position))
        {
            order++;
            await nodes.AddAsync(
                new PrjWbsNode
                {
                    ProjectId = projectId,
                    WbsCode = order.ToString(CultureInfo.InvariantCulture),
                    Title = item.Description[..Math.Min(255, item.Description.Length)],
                    PlannedCost = Math.Round(item.CostPrice * item.Quantity, 2, MidpointRounding.AwayFromZero),
                    PlannedRevenue = Math.Round(item.LineTotal, 2, MidpointRounding.AwayFromZero),
                    SortOrder = order,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<CrmProjectLinkDto> HandleCoreAsync(ConvertCrmOpportunityToProjectCommand request, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmOpportunity), request.Id);
        if (deal.ProjectId is { } existing)
        {
            return new CrmProjectLinkDto { OpportunityId = deal.Id, ProjectId = existing };
        }

        var contactId = deal.ContactId ?? (await accounts.GetByIdAsync(deal.AccountId, cancellationToken).ConfigureAwait(false))?.ContactId
            ?? throw new FieldRuleViolationException("crm_account_without_contact", "contact_id", "The account has no contact to address the quote to.");
        var actor = references.ActorId ?? throw new InvalidOperationException("No signed-in user.");
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var project = new PrjProject
        {
            ProjectNumber = "PRJ-" + Guid.NewGuid().ToString("N")[..6].ToUpperInvariant(),
            Name = "Project: " + deal.Name,
            ContactId = contactId,
            ProjectManagerUserId = actor,
            Status = PrjVocabulary.Planned,
            PlannedStartDate = today,
            PlannedEndDate = deal.ExpectedCloseDate >= today ? deal.ExpectedCloseDate : today,
            ContractValue = deal.Amount,
            ProjectType = "fixed_price",
            BillingMethod = "percentage_of_completion",
            RevenueRecognitionMethod = PrjVocabulary.RecognitionPercentage,
            Currency = deal.Currency,
        };
        await projects.AddAsync(project, cancellationToken).ConfigureAwait(false);
        if (deal.SalesQuoteId is { } quoteId)
        {
            await SeedWorkPackagesAsync(project.Id, quoteId, cancellationToken).ConfigureAwait(false);
        }

        deal.ProjectId = project.Id;
        opportunities.Update(deal);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CrmProjectLinkDto { OpportunityId = deal.Id, ProjectId = project.Id };
    }
}
