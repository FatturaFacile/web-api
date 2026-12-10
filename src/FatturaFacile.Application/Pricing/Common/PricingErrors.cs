// <copyright file="PricingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Pricing.Common;

/// <summary>
/// The errors of the advanced pricing endpoints.
/// </summary>
public static class PricingErrors
{
    /// <summary>The code of a price list item that does not exist in the price list.</summary>
    public const string ItemNotFound = "price_list_item_not_found";

    /// <summary>The code of a customer special price that does not exist.</summary>
    public const string SpecialPriceNotFound = "special_price_not_found";

    /// <summary>The code of a margin policy that does not exist.</summary>
    public const string MarginPolicyNotFound = "margin_policy_not_found";

    /// <summary>The code of a promotion that does not exist.</summary>
    public const string PromotionNotFound = "promotion_not_found";

    /// <summary>The code of a sales document the margin guardrail cannot find.</summary>
    public const string MarginDocumentNotFound = "margin_document_not_found";

    /// <summary>The code of a margin override asked for a document that meets its margin.</summary>
    public const string MarginOverrideNotRequired = "margin_override_not_required";

    /// <summary>The code of a document blocked by the margin guardrail.</summary>
    public const string MarginOverrideRequired = "margin_override_required";

    /// <summary>Gets the error of a promotion that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Promotion() => new(PromotionNotFound, "Promotion not found.", parameters: null);

    /// <summary>Gets the error of a sales document that does not exist (or is not a quote or an order).</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException MarginDocument() => new(MarginDocumentNotFound, "Document not found.", parameters: null);

    /// <summary>Gets the error of an override asked for a document that is not below the margin threshold.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException OverrideNotRequired() =>
        new(MarginOverrideNotRequired, "document_id", "The document is not below the margin threshold: no override is needed.");

    /// <summary>Gets the error of a document that cannot be confirmed without a margin override.</summary>
    /// <param name="marginPercent">The margin of the document, or <see langword="null"/>.</param>
    /// <param name="thresholdPercent">The minimum margin, or <see langword="null"/>.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException OverrideRequired(string? marginPercent, string? thresholdPercent) =>
        new(MarginOverrideRequired, $"Margin {marginPercent ?? "n/a"}% is below the minimum {thresholdPercent ?? "n/a"}%: a margin override approval is required.");

    /// <summary>Gets the error of a price list item that does not exist in the price list.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException Item() => new(ItemNotFound, "Price list item not found.", parameters: null);

    /// <summary>Gets the error of a special price that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException SpecialPrice() => new(SpecialPriceNotFound, "Special price not found.", parameters: null);

    /// <summary>Gets the error of a margin policy that does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException MarginPolicy() => new(MarginPolicyNotFound, "Margin policy not found.", parameters: null);
}
