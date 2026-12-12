// <copyright file="CartonTypeLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// The check of the carton type form that needs the database: the unique code.
/// </summary>
/// <param name="cartons">The carton types.</param>
public sealed class CartonTypeLookups(IRepository<CartonType> cartons)
{
    /// <summary>Checks the code.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="ignoredCarton">The carton type being changed, whose own code is allowed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, ICartonTypeBody body, Guid? ignoredCarton, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, ignoredCarton, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, ICartonTypeBody body, Guid? ignoredCarton, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= CartonType.CodeMaxLength } code
            && await cartons.AnyAsync(c => c.Code == code && c.Id != ignoredCarton, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
