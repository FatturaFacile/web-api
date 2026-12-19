// <copyright file="SendTeleworkNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SendTeleworkNoticeCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="telework">The teleworking ledger.</param>
/// <param name="notices">The notices.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class SendTeleworkNoticeCommandHandler(
    PayrollEmployees employees,
    FrontierTelework telework,
    IRepository<PayrollFrontierNotice> notices,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<SendTeleworkNoticeCommand, FrontierNoticeDto>
{
    /// <inheritdoc/>
    public Task<FrontierNoticeDto> Handle(SendTeleworkNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierNoticeDto> HandleCoreAsync(SendTeleworkNoticeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var year = request.Year.Value!.Value;
        var summary = await telework.YearSummaryAsync(employee, year, cancellationToken).ConfigureAwait(false);
        if (FrontierTeleworkLevels.Severity(summary.Level) < 1)
        {
            return new FrontierNoticeDto { EmployeeId = employee.Id, Year = year, Level = summary.Level, ProjectedRatioPercent = summary.ProjectedRatioPercent, Message = request.Message.Value };
        }

        var notice = new PayrollFrontierNotice
        {
            EmployeeId = employee.Id,
            Year = year,
            Level = summary.Level,
            RatioPercent = (decimal)summary.ProjectedRatioPercent,
            Message = request.Message.Value,
            SentBy = currentUser.UserId,
            SentAt = clock.UtcNow,
        };
        await notices.AddAsync(notice, cancellationToken).ConfigureAwait(false);
        return new FrontierNoticeDto
        {
            Id = notice.Id,
            EmployeeId = employee.Id,
            Year = year,
            Level = summary.Level,
            ProjectedRatioPercent = summary.ProjectedRatioPercent,
            Sent = true,
            Message = notice.Message,
            SentAt = notice.SentAt,
        };
    }
}
