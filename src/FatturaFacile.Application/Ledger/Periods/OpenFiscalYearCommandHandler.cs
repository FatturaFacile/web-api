// <copyright file="OpenFiscalYearCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="OpenFiscalYearCommand"/>.
/// </summary>
/// <param name="calendars">The fiscal calendar repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="opener">The fiscal year opener.</param>
/// <param name="permissions">The period permissions.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenFiscalYearCommandHandler(
    IRepository<FiscalCalendar> calendars,
    IRepository<FiscalPeriod> periods,
    FiscalYearOpener opener,
    IPeriodPermissions permissions,
    PeriodAuditTrail audit,
    IUnitOfWork unitOfWork) : IRequestHandler<OpenFiscalYearCommand, FiscalYearDto>
{
    /// <inheritdoc/>
    public Task<FiscalYearDto> Handle(OpenFiscalYearCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalYearDto> HandleCoreAsync(OpenFiscalYearCommand command, CancellationToken cancellationToken)
    {
        await permissions.RequireAsync(PermissionCatalog.YearClose, cancellationToken).ConfigureAwait(false);
        var calendar = await calendars.GetByIdAsync(command.CalendarId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false)
            ?? throw PeriodErrors.CalendarMissing();
        var year = await opener.OpenFromCalendarAsync(calendar, command.FiscalYear.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync("year.open", PeriodAuditTrail.YearResource, year.Id, previousStatus: null, year.Status, reason: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var yearId = year.Id;
        return FiscalYearDto.From(year, await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false));
    }
}
