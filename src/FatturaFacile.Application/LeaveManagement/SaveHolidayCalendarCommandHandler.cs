// <copyright file="SaveHolidayCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="SaveHolidayCalendarCommand"/>.</summary>
/// <param name="calendars">The calendars.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveHolidayCalendarCommandHandler(IRepository<LmHolidayCalendar> calendars, LmActors actors, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveHolidayCalendarCommand, LmHolidayCalendarDto>
{
    /// <inheritdoc/>
    public Task<LmHolidayCalendarDto> Handle(SaveHolidayCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(LmHolidayCalendar calendar, SaveHolidayCalendarCommand request, bool creating)
    {
        var country = request.Country!;
        var canton = string.IsNullOrEmpty(request.CantonOrProvinceCode) ? null : request.CantonOrProvinceCode.ToUpperInvariant();
        calendar.Code = request.Code!.Trim();
        calendar.Name = request.Name!.Trim();
        calendar.Country = country;
        calendar.CantonOrProvinceCode = canton;
        calendar.MunicipalityName = request.MunicipalityName;
        calendar.MunicipalityPatronSaintDate = request.MunicipalityPatronSaintDate;
        calendar.MunicipalityPatronSaintName = request.MunicipalityPatronSaintName;
        calendar.Year = request.Year!.Value;
        calendar.SundayHolidayRule = request.SundayHolidayRule ?? (creating ? LmSundayHolidayRules.CompensatoryPayOrDay : calendar.SundayHolidayRule);
        calendar.IsActive = request.IsActive ?? (creating || calendar.IsActive);
        if (request.HolidaysJson is not null)
        {
            calendar.HolidaysJson = request.HolidaysJson;
        }
        else if (creating)
        {
            calendar.HolidaysJson = LmHolidayJson.Serialize(LmHolidayCatalog.Generate(
                country,
                calendar.Year,
                canton,
                request.MunicipalityName,
                request.MunicipalityPatronSaintDate,
                request.MunicipalityPatronSaintName,
                calendar.SundayHolidayRule));
        }

        if (request.WorkingDays is not null)
        {
            calendar.WorkingDaysJson = LmHolidayJson.SerializeWorkingDays(request.WorkingDays);
        }
        else if (creating)
        {
            calendar.WorkingDaysJson = LmHolidayJson.SerializeWorkingDays(LmHolidayJson.DefaultWorkingDays);
        }
    }

    private async Task<LmHolidayCalendarDto> HandleCoreAsync(SaveHolidayCalendarCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var calendar = request.Id is { } id
            ? await calendars.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.CalendarNotFound()
            : null;
        var code = request.Code!.Trim();
        var year = request.Year!.Value;
        var ownId = calendar?.Id;
        if (await calendars.AnyAsync(x => x.Code == code && x.Year == year && x.Id != ownId, cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.CalendarExists();
        }

        var creating = calendar is null;
        calendar ??= new LmHolidayCalendar();
        Apply(calendar, request, creating);
        if (creating)
        {
            await calendars.AddAsync(calendar, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            calendars.Update(calendar);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<LmHolidayCalendarDto>(calendar);
    }
}
