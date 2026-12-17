// <copyright file="OpenNcrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Validates <see cref="OpenNcrCommand"/>.</summary>
public sealed class OpenNcrCommandValidator : AbstractValidator<OpenNcrCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OpenNcrCommandValidator"/> class.</summary>
    /// <param name="inspections">The inspections.</param>
    /// <param name="products">The products.</param>
    /// <param name="lots">The lots.</param>
    /// <param name="bins">The bins.</param>
    public OpenNcrCommandValidator(
        IRepository<QualityInspection> inspections,
        IRepository<CatalogProduct> products,
        IRepository<StockLot> lots,
        IRepository<WarehouseBin> bins)
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "title", command.Title, Presence.Required, 190);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 4000);
            ContractRules.OneOf(failures, "source_type", command.SourceType, Presence.Required, NcrVocabulary.SourceTypes);
            ContractRules.OneOf(failures, "severity", command.Severity, Presence.Required, QualityVocabulary.Severities);
            ContractRules.Text(failures, "lot_code", command.LotCode, Presence.Optional, 80);
            ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, 80);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, NcrRules.MaxQuantity);
            ContractRules.Text(failures, "unit", command.Unit, Presence.Optional, 20);
            ContractRules.Amount(failures, "unit_cost", command.UnitCost, Presence.Optional, 0m, NcrRules.MaxAmount);
            NcrRules.Currency(failures, command.Currency);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            await ExistsAsync(failures, "inspection_id", command.InspectionId.Value, inspections.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "product_id", command.ProductId.Value, products.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "lot_id", command.LotId.Value, lots.GetByIdAsync, cancellationToken).ConfigureAwait(false);
            await ExistsAsync(failures, "origin_location_id", command.OriginLocationId.Value, bins.GetByIdAsync, cancellationToken).ConfigureAwait(false);
        });
    }

    private static async Task ExistsAsync<T>(ICollection<ValidationFailure> failures, string field, Guid? id, Func<Guid, CancellationToken, Task<T?>> find, CancellationToken cancellationToken)
        where T : class
    {
        if (id is { } value && await find(value, cancellationToken).ConfigureAwait(false) is null)
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }
}
