// <copyright file="UpdatePayrollInputCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="UpdatePayrollInputCommand"/>.</summary>
/// <param name="inputs">The inputs.</param>
/// <param name="writer">The input writer.</param>
public sealed class UpdatePayrollInputCommandHandler(IRepository<PayrollTimeInput> inputs, PayrollInputWriter writer) : IRequestHandler<UpdatePayrollInputCommand, PayrollInputDto>
{
    /// <inheritdoc/>
    public Task<PayrollInputDto> Handle(UpdatePayrollInputCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollInputDto> HandleCoreAsync(UpdatePayrollInputCommand request, CancellationToken cancellationToken)
    {
        var input = await inputs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.InputNotFound();
        return await writer.SaveAsync(input, request, cancellationToken).ConfigureAwait(false);
    }
}
