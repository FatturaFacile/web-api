// <copyright file="UpdatePayrollAbsenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="UpdatePayrollAbsenceCommand"/>.</summary>
/// <param name="absences">The absences.</param>
/// <param name="writer">The absence writer.</param>
public sealed class UpdatePayrollAbsenceCommandHandler(IRepository<PayrollAbsence> absences, PayrollAbsenceWriter writer) : IRequestHandler<UpdatePayrollAbsenceCommand, PayrollAbsenceDto>
{
    /// <inheritdoc/>
    public Task<PayrollAbsenceDto> Handle(UpdatePayrollAbsenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollAbsenceDto> HandleCoreAsync(UpdatePayrollAbsenceCommand request, CancellationToken cancellationToken)
    {
        var absence = await absences.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.AbsenceNotFound();
        return await writer.SaveAsync(absence, request, cancellationToken).ConfigureAwait(false);
    }
}
