// <copyright file="CreatePayrollAbsenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="CreatePayrollAbsenceCommand"/>.</summary>
/// <param name="writer">The absence writer.</param>
public sealed class CreatePayrollAbsenceCommandHandler(PayrollAbsenceWriter writer) : IRequestHandler<CreatePayrollAbsenceCommand, PayrollAbsenceDto>
{
    /// <inheritdoc/>
    public Task<PayrollAbsenceDto> Handle(CreatePayrollAbsenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SaveAsync(existing: null, request, cancellationToken);
    }
}
