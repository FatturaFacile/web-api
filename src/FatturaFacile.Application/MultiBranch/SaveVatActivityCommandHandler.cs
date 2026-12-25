// <copyright file="SaveVatActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="SaveVatActivityCommand"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="jurisdiction">The jurisdiction of the tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveVatActivityCommandHandler(
    IRepository<SeparateVatActivityArt36> activities,
    MultiBranchJurisdiction jurisdiction,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SaveVatActivityCommand, VatActivityDto>
{
    /// <inheritdoc/>
    public Task<VatActivityDto> Handle(SaveVatActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VatActivityDto> HandleCoreAsync(SaveVatActivityCommand request, CancellationToken cancellationToken)
    {
        if (await jurisdiction.IsSwissAsync(cancellationToken).ConfigureAwait(false))
        {
            throw MultiBranchErrors.Art36NotApplicable();
        }

        var existing = request.Id is { } id
            ? await activities.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw MultiBranchErrors.ActivityNotFound()
            : null;
        var activity = existing ?? new SeparateVatActivityArt36();
        var own = activity.Id;
        if (request.ActivityCode.Value is { } raw)
        {
            var code = raw.Trim().ToUpperInvariant();
            if (await activities.AnyAsync(a => a.ActivityCode == code && a.Id != own, cancellationToken).ConfigureAwait(false))
            {
                throw RequestValidationException.ForField("activity_code", "The activity code has already been taken.");
            }

            activity.ActivityCode = code;
        }

        if (request.AtecoCode.HasValue)
        {
            activity.AtecoCode = string.IsNullOrWhiteSpace(request.AtecoCode.Value) ? null : request.AtecoCode.Value.Trim();
        }

        activity.Description = request.Description.Value ?? activity.Description;
        activity.RegimeType = request.RegimeType.Value ?? activity.RegimeType;
        activity.ProRataDeductionPct = request.ProRataDeductionPct.Value ?? activity.ProRataDeductionPct;
        activity.IsMainActivity = request.IsMainActivity.Value ?? activity.IsMainActivity;
        activity.IsActive = request.IsActive.Value ?? activity.IsActive;

        if (request.IsMainActivity.Value == true)
        {
            foreach (var other in await activities.ListAsync(a => a.IsMainActivity && a.Id != own, cancellationToken).ConfigureAwait(false))
            {
                other.IsMainActivity = false;
                activities.Update(other);
            }
        }

        if (existing is null)
        {
            await activities.AddAsync(activity, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            activities.Update(activity);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<VatActivityDto>(activity);
    }
}
