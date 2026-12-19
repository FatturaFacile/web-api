// <copyright file="CreatePayrollInputCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="CreatePayrollInputCommand"/>.</summary>
/// <param name="writer">The input writer.</param>
public sealed class CreatePayrollInputCommandHandler(PayrollInputWriter writer) : IRequestHandler<CreatePayrollInputCommand, PayrollInputDto>
{
    /// <inheritdoc/>
    public Task<PayrollInputDto> Handle(CreatePayrollInputCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SaveAsync(existing: null, request, cancellationToken);
    }
}
