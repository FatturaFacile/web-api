// <copyright file="CreatePayrollChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="CreatePayrollChildCommand"/>.</summary>
/// <param name="writer">The child writer.</param>
public sealed class CreatePayrollChildCommandHandler(PayrollEmployeeChildWriter writer) : IRequestHandler<CreatePayrollChildCommand, PayrollEmployeeChildDto>
{
    /// <inheritdoc/>
    public Task<PayrollEmployeeChildDto> Handle(CreatePayrollChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SaveAsync(existing: null, request, cancellationToken);
    }
}
