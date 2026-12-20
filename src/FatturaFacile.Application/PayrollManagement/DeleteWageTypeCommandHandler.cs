// <copyright file="DeleteWageTypeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeleteWageTypeCommand"/>.</summary>
/// <param name="wageTypes">The wage types.</param>
public sealed class DeleteWageTypeCommandHandler(IRepository<PayrollWageTypeRecord> wageTypes) : IRequestHandler<DeleteWageTypeCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteWageTypeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteWageTypeCommand request, CancellationToken cancellationToken)
    {
        var wageType = await wageTypes.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.WageTypeNotFound();
        if (wageType.TenantId is null)
        {
            throw PayrollErrors.SharedRowReadOnly();
        }

        if (wageType.IsSystem)
        {
            throw PayrollErrors.WageTypeSystem();
        }

        wageTypes.Remove(wageType);
        return Unit.Value;
    }
}
