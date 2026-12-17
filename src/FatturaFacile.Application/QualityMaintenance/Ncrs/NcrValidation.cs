// <copyright file="NcrValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>The rules of the fields of a non-conformity with details.</summary>
/// <param name="references">The references of the quality module.</param>
/// <param name="products">The products.</param>
public sealed class NcrValidation(NonconformityReferences references, IRepository<CatalogProduct> products)
{
    /// <summary>The largest amount accepted.</summary>
    private const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Checks the detail fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    public static void CheckDetail(ICollection<ValidationFailure> failures, NcrDetailFields body)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "lot_number", body.LotNumber, Presence.Optional, 80);
        ContractRules.Text(failures, "defect_code", body.DefectCode, Presence.Optional, 60);
        ContractRules.OneOf(failures, "containment_disposition", body.ContainmentDisposition, Presence.Optional, QmcVocabulary.Dispositions);
        ContractRules.Amount(failures, "quantity_affected", body.QuantityAffected, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "quantity_defective", body.QuantityDefective, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "estimated_cost", body.EstimatedCost, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "actual_cost", body.ActualCost, Presence.Optional, 0m, MaxAmount);
    }

    /// <summary>Checks all the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the record is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, NcrFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        CheckDetail(failures, body);
        ContractRules.Text(failures, "title", body.Title, creating ? Presence.Required : Presence.RequiredWhenSent, 190);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 4000);
        ContractRules.OneOf(failures, "severity", body.Severity, Presence.Optional, QualityVocabulary.Severities);
        ContractRules.Text(failures, "root_cause", body.RootCause, Presence.Optional, 4000);
        ContractRules.Text(failures, "containment_action", body.ContainmentAction, Presence.Optional, 4000);
        ContractRules.OneOf(
            failures,
            "extended_status",
            body.ExtendedStatus,
            Presence.Optional,
            creating ? QmcVocabulary.InitialNcrStatuses : QmcVocabulary.SettableNcrStatuses);
    }

    /// <summary>Checks the referenced owner and product.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="ownerId">The owner.</param>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public async Task CheckReferencesAsync(ICollection<ValidationFailure> failures, Optional<Guid?> ownerId, Optional<Guid?> productId, CancellationToken cancellationToken)
    {
        await references.CheckOwnerAsync(failures, ownerId.Value, cancellationToken).ConfigureAwait(false);
        if (productId.Value is { } product && !await products.AnyAsync(x => x.Id == product, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
        }
    }
}
