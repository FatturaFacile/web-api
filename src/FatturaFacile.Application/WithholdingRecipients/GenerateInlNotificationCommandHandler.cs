// <copyright file="GenerateInlNotificationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.WithholdingRecipients;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GenerateInlNotificationCommand"/>: the communication starts as a draft.</summary>
/// <param name="records">The recipients.</param>
/// <param name="notifications">The communications.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateInlNotificationCommandHandler(
    RecipientRecords records,
    IRepository<OccasionalInlNotification> notifications,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateInlNotificationCommand, RecipientInlNotificationDto>
{
    /// <inheritdoc/>
    public Task<RecipientInlNotificationDto> Handle(GenerateInlNotificationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientInlNotificationDto> HandleCoreAsync(GenerateInlNotificationCommand request, CancellationToken cancellationToken)
    {
        var profile = await records.RequireAsync(request.RecipientId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(profile.Regime, RecipientRegimes.OccasionalWorker, StringComparison.Ordinal))
        {
            throw WithholdingRecipientErrors.InlNotApplicable();
        }

        var notification = new OccasionalInlNotification
        {
            RecipientProfileId = profile.Id,
            WorkStartDate = request.WorkStartDate!.Value,
            WorkEndDate = request.WorkEndDate!.Value,
            ActivityDescription = request.ActivityDescription!,
            WorkPlace = request.WorkPlace,
            EstimatedCompensation = request.EstimatedCompensation ?? 0m,
        };
        var company = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var payload = InlDocument.Payload(company, profile, notification);
        notification.Payload = payload.ToJsonString();
        notification.Xml = InlDocument.Xml(payload);
        await notifications.AddAsync(notification, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RecipientInlNotificationDto>(notification);
    }
}
