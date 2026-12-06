// <copyright file="CreatePrivacyProcessingActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Compliance.Activities;

/// <summary>
/// Handles <see cref="CreatePrivacyProcessingActivityCommand"/>.
/// </summary>
/// <param name="activities">The activity repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreatePrivacyProcessingActivityCommandHandler(IRepository<PrivacyProcessingActivity> activities, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreatePrivacyProcessingActivityCommand, PrivacyProcessingActivityDto>
{
    /// <inheritdoc/>
    public Task<PrivacyProcessingActivityDto> Handle(CreatePrivacyProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrivacyProcessingActivityDto> HandleCoreAsync(CreatePrivacyProcessingActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = new PrivacyProcessingActivity(request.Title!, request.Purpose!, request.LegalBasis!, request.RetentionPeriod!);
        activity.Describe(request.DataCategories ?? [], request.SubjectCategories ?? [], request.Recipients, request.CrossBorderCountries, request.TransferSafeguards, request.SecurityMeasures, request.Status);
        await activities.AddAsync(activity, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PrivacyProcessingActivityDto>(activity);
    }
}
