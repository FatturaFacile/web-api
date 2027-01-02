// <copyright file="CreateCrmCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="CreateCrmCampaignCommand"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCrmCampaignCommandHandler(IRepository<CrmCampaign> campaigns, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCrmCampaignCommand, CrmCampaignDto>
{
    /// <inheritdoc/>
    public Task<CrmCampaignDto> Handle(CreateCrmCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCampaignDto> HandleCoreAsync(CreateCrmCampaignCommand request, CancellationToken cancellationToken)
    {
        var code = request.Code ?? ("CMP-" + RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 6));
        if (await campaigns.AnyAsync(c => c.Code == code, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
        }

        var campaign = new CrmCampaign
        {
            Code = code,
            Name = request.Name!,
            Status = request.Status ?? CrmCampaignStatuses.Planned,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            BudgetedCost = request.BudgetedCost ?? 0m,
            ActualCost = request.ActualCost ?? 0m,
            ExpectedRevenue = request.ExpectedRevenue ?? 0m,
            ActualRevenue = request.ActualRevenue ?? 0m,
            UtmSource = request.UtmSource,
            UtmMedium = request.UtmMedium,
            UtmCampaign = request.UtmCampaign,
        };
        await campaigns.AddAsync(campaign, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmCampaignDto.From(campaign);
    }
}
