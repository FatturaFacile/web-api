// <copyright file="DeletePayrollInputCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeletePayrollInputCommand"/>.</summary>
/// <param name="inputs">The inputs.</param>
public sealed class DeletePayrollInputCommandHandler(IRepository<PayrollTimeInput> inputs) : IRequestHandler<DeletePayrollInputCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePayrollInputCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePayrollInputCommand request, CancellationToken cancellationToken)
    {
        var input = await inputs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.InputNotFound();
        inputs.Remove(input);
        return Unit.Value;
    }
}
