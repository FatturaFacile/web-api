// <copyright file="DeliverPayslipsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeliverPayslipsCommand"/>: the delivery is recorded on the trail of the run; no e-mail is sent.</summary>
/// <param name="runs">The shared steps of the run routes.</param>
/// <param name="employees">The employees.</param>
/// <param name="links">The links the employees open their payslips with.</param>
public sealed class DeliverPayslipsCommandHandler(PayrollRuns runs, PayrollEmployees employees, PayslipLinks links) : IRequestHandler<DeliverPayslipsCommand, IReadOnlyList<PayslipDeliveryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PayslipDeliveryDto>> Handle(DeliverPayslipsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PayslipDeliveryDto>> HandleCoreAsync(DeliverPayslipsCommand request, CancellationToken cancellationToken)
    {
        var run = await runs.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(run.Status, PayrollRunStatuses.Final, StringComparison.Ordinal))
        {
            throw PayrollErrors.RunNotFinal();
        }

        var slips = await runs.PayslipsOfAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var people = await employees.ByIdAsync([.. slips.Select(p => p.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        List<PayslipDeliveryDto> result = [];
        foreach (var p in slips)
        {
            var person = people.GetValueOrDefault(p.EmployeeId);
            var email = string.IsNullOrWhiteSpace(person?.WorkEmail) ? null : person.WorkEmail;
            result.Add(new PayslipDeliveryDto
            {
                PayslipId = p.Id,
                EmployeeId = p.EmployeeId,
                EmployeeName = p.EmployeeName.Length > 0 ? p.EmployeeName : person?.FullName ?? string.Empty,
                Email = email,
                Status = email is null ? PayslipDeliveryDto.NoEmail : PayslipDeliveryDto.Recorded,
                PortalToken = email is null ? null : await links.IssueAsync(p.Id, p.EmployeeId, cancellationToken).ConfigureAwait(false),
            });
        }

        await runs.RecordAsync(run, PayrollRunEventActions.PayslipsDelivered, reason: null, PayrollRunTotals.Of(slips), cancellationToken).ConfigureAwait(false);
        return result;
    }
}
