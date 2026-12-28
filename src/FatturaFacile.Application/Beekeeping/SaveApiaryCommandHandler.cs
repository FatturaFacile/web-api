// <copyright file="SaveApiaryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="SaveApiaryCommand"/>.
/// </summary>
/// <param name="apiaries">The apiaries.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveApiaryCommandHandler(IRepository<Apiary> apiaries, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveApiaryCommand, ApiaryDto>
{
    /// <inheritdoc/>
    public Task<ApiaryDto> Handle(SaveApiaryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(Apiary apiary, SaveApiaryCommand request)
    {
        apiary.Name = request.Name.Value ?? apiary.Name;
        apiary.Country = request.Country.Value ?? apiary.Country;
        apiary.Municipality = request.Municipality.Or(apiary.Municipality);
        apiary.ProvinceCanton = request.ProvinceCanton.Or(apiary.ProvinceCanton);
        apiary.RegistryCode = request.RegistryCode.Or(apiary.RegistryCode);
        apiary.ApiaryType = request.ApiaryType.Value ?? apiary.ApiaryType;
        apiary.Latitude = request.Latitude.Or(apiary.Latitude);
        apiary.Longitude = request.Longitude.Or(apiary.Longitude);
        apiary.AltitudeM = request.AltitudeM.Or(apiary.AltitudeM);
        apiary.ForagingRadiusM = request.ForagingRadiusM.Value ?? apiary.ForagingRadiusM;
        apiary.FloraNotes = request.FloraNotes.Or(apiary.FloraNotes);
        apiary.BloomingCalendar = request.BloomingCalendar.Or(apiary.BloomingCalendar);
        apiary.WeatherNotes = request.WeatherNotes.Or(apiary.WeatherNotes);
        apiary.IsActive = request.IsActive.Value ?? apiary.IsActive;
    }

    private async Task<ApiaryDto> HandleCoreAsync(SaveApiaryCommand request, CancellationToken cancellationToken)
    {
        var apiary = request.Id is { } id
            ? await apiaries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.ApiaryNotFound()
            : new Apiary();

        if (request.Code.Value is { } code)
        {
            var ownId = apiary.Id;
            if (await apiaries.AnyAsync(a => a.Code == code && a.Id != ownId, cancellationToken).ConfigureAwait(false))
            {
                throw BeekeepingErrors.ApiaryCodeTaken();
            }

            apiary.Code = code;
        }

        Apply(apiary, request);
        if (request.Id is null)
        {
            await apiaries.AddAsync(apiary, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            apiaries.Update(apiary);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ApiaryDto>(apiary);
    }
}
