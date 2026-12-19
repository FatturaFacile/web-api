// <copyright file="DeleteFamilyAllowanceRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="DeleteFamilyAllowanceRateCommand"/>.</summary>
/// <param name="rates">The family allowance rates.</param>
public sealed class DeleteFamilyAllowanceRateCommandHandler(IRepository<PayrollFamilyAllowanceRate> rates) : IRequestHandler<DeleteFamilyAllowanceRateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteFamilyAllowanceRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteFamilyAllowanceRateCommand request, CancellationToken cancellationToken)
    {
        var rate = await rates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.FamilyAllowanceRateNotFound();
        if (rate.TenantId is null)
        {
            throw PayrollErrors.SharedRowReadOnly();
        }

        rates.Remove(rate);
        return Unit.Value;
    }
}
