// <copyright file="SavePlantAssetProfileCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Validates <see cref="SavePlantAssetProfileCommand"/>.</summary>
public sealed partial class SavePlantAssetProfileCommandValidator : AbstractValidator<SavePlantAssetProfileCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SavePlantAssetProfileCommandValidator"/> class.</summary>
    /// <param name="products">The products.</param>
    public SavePlantAssetProfileCommandValidator(IRepository<CatalogProduct> products)
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "criticality", command.Criticality, Presence.Optional, QmcPlantVocabulary.Criticalities);
            ContractRules.OneOf(failures, "operational_status", command.OperationalStatus, Presence.Optional, QmcPlantVocabulary.OperationalStatuses);
            ContractRules.OneOf(failures, "node_type", command.NodeType, Presence.Optional, QmcPlantVocabulary.NodeTypes);
            ContractRules.Text(failures, "manufacturer", command.Manufacturer, Presence.Optional, 160);
            ContractRules.Text(failures, "model", command.Model, Presence.Optional, 160);
            AssetRules.DecimalPlaces(failures, "operating_hours", command.OperatingHours, 2, 0m, 999_999_999_999m);
            ContractRules.WholeNumber(failures, "cycle_count", command.CycleCount, Presence.Optional, 0);
            ContractRules.Text(failures, "hours_meter_code", command.HoursMeterCode, Presence.Optional, 40);
            if (command.HoursMeterCode.Value is { Length: > 0 } code && !MeterPattern.IsMatch(code))
            {
                ContractRules.Add(failures, "hours_meter_code", "The hours meter code field format is invalid.");
            }

            if (command.SpareParts.Value is { } parts && (parts.Count > 200 || parts.Any(x => x.ProductId is null || x.Quantity is null or < 0 || x.Notes?.Length > 500)))
            {
                ContractRules.Add(failures, "spare_parts", "Each spare part needs a product and a quantity of zero or more.");
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            var ids = (command.SpareParts.Value ?? []).Where(x => x.ProductId is not null).Select(x => x.ProductId!.Value).Distinct().ToList();
            if (ids.Count > 0 && (await products.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).Count != ids.Count)
            {
                ContractRules.Add(failures, "spare_parts", "A spare part product is invalid.");
            }
        });
    }

    [GeneratedRegex("^[A-Za-z0-9_.-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex MeterPattern { get; }
}
