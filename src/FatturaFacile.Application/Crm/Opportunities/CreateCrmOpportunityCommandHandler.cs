// <copyright file="CreateCrmOpportunityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="CreateCrmOpportunityCommand"/>.</summary>
/// <param name="stages">The stages.</param>
/// <param name="pipelines">The pipelines.</param>
/// <param name="lines">The lines.</param>
/// <param name="references">The references.</param>
/// <param name="factory">The factory.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="realtime">The realtime.</param>
/// <param name="clock">The clock.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCrmOpportunityCommandHandler(
    IRepository<CrmPipelineStage> stages,
    IRepository<CrmPipeline> pipelines,
    IRepository<CrmOpportunityLineItem> lines,
    CrmReferences references,
    CrmOpportunityFactory factory,
    CrmOpportunityPresenter presenter,
    IRealtimePublisher realtime,
    IDateTimeProvider clock,
    IRepository<CrmCampaign> campaigns,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCrmOpportunityCommand, CrmOpportunityDto>
{
    /// <inheritdoc/>
    public Task<CrmOpportunityDto> Handle(CreateCrmOpportunityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmPipelineStage> ResolveStageAsync(CreateCrmOpportunityCommand command, CancellationToken cancellationToken)
    {
        var code = command.StageCode;
        if (command.PipelineId is { } pipelineId)
        {
            if (!await pipelines.AnyAsync(p => p.Id == pipelineId, cancellationToken).ConfigureAwait(false))
            {
                throw CrmReferences.Unknown("pipeline_id");
            }

            var own = await stages.ListAsync(s => s.PipelineId == pipelineId && s.IsActive, cancellationToken).ConfigureAwait(false);
            var wanted = code ?? "discovery";
            return own.FirstOrDefault(s => string.Equals(s.Code, wanted, StringComparison.Ordinal))
                ?? own.Where(s => !s.IsWon && !s.IsLost).OrderBy(s => s.Sequence).FirstOrDefault()
                ?? throw new FieldRuleViolationException("crm_pipeline_without_stage", "pipeline_id", "The pipeline has no stage.");
        }

        var all = await stages.ListAsync(s => s.IsActive, cancellationToken).ConfigureAwait(false);
        var found = code is null
            ? all.OrderBy(s => s.Sequence).ThenBy(s => s.Code, StringComparer.Ordinal).FirstOrDefault()
            : all.FirstOrDefault(s => string.Equals(s.Code, code, StringComparison.Ordinal));
        return found ?? throw CrmReferences.Unknown("stage_code");
    }

    private async Task<CrmOpportunityDto> HandleCoreAsync(CreateCrmOpportunityCommand request, CancellationToken cancellationToken)
    {
        await references.EnsureAccountAsync(request.AccountId, "account_id", cancellationToken).ConfigureAwait(false);
        await references.EnsureContactAsync(request.ContactId, "contact_id", cancellationToken).ConfigureAwait(false);
        await references.EnsureLeadAsync(request.LeadId, "lead_id", cancellationToken).ConfigureAwait(false);
        await references.EnsureMemberAsync(request.OwnerUserId, "owner_user_id", cancellationToken).ConfigureAwait(false);
        if (request.CampaignId is { } campaignId && !await campaigns.AnyAsync(c => c.Id == campaignId, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("campaign_id");
        }

        var stage = await ResolveStageAsync(request, cancellationToken).ConfigureAwait(false);
        var deal = new CrmOpportunity
        {
            AccountId = request.AccountId!.Value,
            ContactId = request.ContactId,
            LeadId = request.LeadId,
            CampaignId = request.CampaignId,
            Name = request.Name!,
            Amount = request.Amount!.Value,
            Currency = (request.Currency ?? "EUR").ToUpperInvariant(),
            ForecastCategory = request.ForecastCategory ?? string.Empty,
            ExpectedCloseDate = request.ExpectedCloseDate ?? DateOnly.FromDateTime(clock.UtcNow).AddDays(30),
            DiscountPercentage = request.DiscountPercentage ?? 0m,
            OwnerUserId = request.OwnerUserId ?? references.ActorId,
            Tags = CrmText.Tags(request.Tags),
        };
        await factory.AddAsync(deal, stage, cancellationToken).ConfigureAwait(false);
        var order = 0;
        foreach (var line in request.LineItems ?? [])
        {
            await lines.AddAsync(
                new CrmOpportunityLineItem
                {
                    OpportunityId = deal.Id,
                    ProductId = line.ProductId,
                    Description = line.Description!,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    DiscountPercent = line.DiscountPercent,
                    TotalPrice = Math.Round(line.Quantity * line.UnitPrice * (1m - (line.DiscountPercent / 100m)), 2, MidpointRounding.AwayFromZero),
                    SortOrder = ++order,
                },
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await realtime.PublishSalesPipelineChangedAsync(
            references.TenantId,
            new SalesPipelineChangedEvent(deal.Id, "created", deal.PipelineId, deal.StageId, references.ActorId),
            cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(deal, cancellationToken).ConfigureAwait(false);
    }
}
