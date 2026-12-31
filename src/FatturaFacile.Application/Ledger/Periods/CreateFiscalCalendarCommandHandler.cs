// <copyright file="CreateFiscalCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="CreateFiscalCalendarCommand"/>.
/// </summary>
/// <param name="calendars">The fiscal calendar repository.</param>
/// <param name="permissions">The period permissions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateFiscalCalendarCommandHandler(IRepository<FiscalCalendar> calendars, IPeriodPermissions permissions, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateFiscalCalendarCommand, FiscalCalendarDto>
{
    /// <inheritdoc/>
    public Task<FiscalCalendarDto> Handle(CreateFiscalCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalCalendarDto> HandleCoreAsync(CreateFiscalCalendarCommand command, CancellationToken cancellationToken)
    {
        await permissions.RequireAsync(PermissionCatalog.YearClose, cancellationToken).ConfigureAwait(false);
        var calendar = new FiscalCalendar
        {
            Code = command.Code!.Trim(),
            Name = command.Name!.Trim(),
            LedgerType = command.LedgerType ?? JournalTypes.StatutoryLedger,
            CalendarType = command.CalendarType!,
            StartMonth = command.StartMonth ?? 1,
            WeekEndDay = command.WeekEndDay is { } day ? (DayOfWeek)day : DayOfWeek.Saturday,
            EndsOnLastWeekdayOfMonth = command.EndsOnLastWeekdayOfMonth ?? true,
            HasSpecialPeriod = command.HasSpecialPeriod ?? false,
        };
        await calendars.AddAsync(calendar, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FiscalCalendarDto.From(calendar);
    }
}
