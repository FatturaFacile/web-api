// <copyright file="RebatePromotionLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Rebates;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// The checks of the promotion form that need the database: the unique code and the records the promotion points to.
/// </summary>
/// <param name="promotions">The promotions.</param>
/// <param name="products">The lookup of the products of the catalogue.</param>
/// <param name="contacts">The customers.</param>
public sealed class RebatePromotionLookups(IRepository<RebatePromotion> promotions, IProductLookup products, IRepository<Contact> contacts)
{
    /// <summary>Checks the code, the product and the customer of the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="ignoredPromotion">The promotion being changed, whose own code is allowed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, IRebatePromotionBody body, Guid? ignoredPromotion, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, ignoredPromotion, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, IRebatePromotionBody body, Guid? ignoredPromotion, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= RebatePromotion.CodeMaxLength } code
            && await promotions.AnyAsync(p => p.Code == code && p.Id != ignoredPromotion, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", $"The code {code} is already used by another promotion.");
        }

        if (body.ProductId.Value is { } productId && !await products.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
        }

        if (body.ContactId.Value is { } contactId && !await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "contact_id", "The selected contact id is invalid.");
        }
    }
}
