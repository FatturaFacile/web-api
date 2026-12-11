// <copyright file="CheckWarrantyValidityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Handles <see cref="CheckWarrantyValidityQuery"/> (Laravel "WarrantyController::validity").
/// </summary>
/// <param name="warranties">The warranties.</param>
/// <param name="assembler">The view builder, which knows today.</param>
public sealed class CheckWarrantyValidityQueryHandler(IRepository<Warranty> warranties, WarrantyAssembler assembler)
    : IRequestHandler<CheckWarrantyValidityQuery, WarrantyValidityDto>
{
    /// <inheritdoc/>
    public Task<WarrantyValidityDto> Handle(CheckWarrantyValidityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarrantyValidityDto> HandleCoreAsync(CheckWarrantyValidityQuery request, CancellationToken cancellationToken)
    {
        var warranty = await warranties.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.Warranty();
        var on = DateOnly.TryParseExact(request.On, CheckWarrantyValidityQueryValidator.DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
            ? parsed
            : assembler.Today();
        return WarrantyValidityCalculator.Check(warranty, on);
    }
}
