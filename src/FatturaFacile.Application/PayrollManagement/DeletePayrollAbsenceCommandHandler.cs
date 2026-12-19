// <copyright file="DeletePayrollAbsenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeletePayrollAbsenceCommand"/>.</summary>
/// <param name="absences">The absences.</param>
public sealed class DeletePayrollAbsenceCommandHandler(IRepository<PayrollAbsence> absences) : IRequestHandler<DeletePayrollAbsenceCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePayrollAbsenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePayrollAbsenceCommand request, CancellationToken cancellationToken)
    {
        var absence = await absences.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.AbsenceNotFound();
        absences.Remove(absence);
        return Unit.Value;
    }
}
