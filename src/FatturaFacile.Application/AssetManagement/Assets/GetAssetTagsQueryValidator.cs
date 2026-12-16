// <copyright file="GetAssetTagsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Validates <see cref="GetAssetTagsQuery"/>.</summary>
public sealed class GetAssetTagsQueryValidator : AbstractValidator<GetAssetTagsQuery>
{
    private const int MaxAssets = 200;

    /// <summary>Initializes a new instance of the <see cref="GetAssetTagsQueryValidator"/> class.</summary>
    /// <param name="assets">The assets.</param>
    public GetAssetTagsQueryValidator(IRepository<ManagedAsset> assets)
    {
        ArgumentNullException.ThrowIfNull(assets);
        this.Check((query, failures) =>
        {
            if (query.AssetIds.Value is not { Count: > 0 } ids)
            {
                ContractRules.Add(failures, "asset_ids", "The asset ids field is required.");
                return;
            }

            if (ids.Count > MaxAssets)
            {
                ContractRules.Add(failures, "asset_ids", "The asset ids field must not have more than 200 items.");
            }

            ClmValidation.Uuids(failures, "asset_ids", query.AssetIds);
        });
        this.CheckLookups(async (query, failures, cancellationToken) =>
        {
            if (query.AssetIds.Value is not { } ids)
            {
                return;
            }

            for (var index = 0; index < ids.Count; index++)
            {
                if (Guid.TryParseExact(ids[index], "D", out var id) && !await assets.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
                {
                    var field = "asset_ids." + index.ToString(CultureInfo.InvariantCulture);
                    ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
                }
            }
        });
    }
}
