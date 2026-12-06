// <copyright file="EvaluationWeights.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// The weights (summing to 100) the bids of an RFQ are scored with.
/// </summary>
/// <param name="PriceWeight">The price weight.</param>
/// <param name="LeadTimeWeight">The lead time weight.</param>
/// <param name="SupplierRatingWeight">The supplier rating weight.</param>
/// <param name="PaymentTermsWeight">The payment terms weight.</param>
public sealed record EvaluationWeights(int PriceWeight, int LeadTimeWeight, int SupplierRatingWeight, int PaymentTermsWeight = 0)
{
    /// <summary>The code of the refusal of weights that do not sum to 100.</summary>
    public const string InvalidCode = "rfq_evaluation_weights_invalid";

    /// <summary>
    /// Gets the default weights (60, 25, 15, 0).
    /// </summary>
    public static EvaluationWeights Default { get; } = new(60, 25, 15);

    /// <summary>
    /// Builds validated weights.
    /// </summary>
    /// <param name="price">The price weight.</param>
    /// <param name="leadTime">The lead time weight.</param>
    /// <param name="rating">The supplier rating weight.</param>
    /// <param name="payment">The payment terms weight.</param>
    /// <returns>The weights.</returns>
    /// <exception cref="BusinessRuleViolationException">A weight is out of range or the sum is not 100.</exception>
    public static EvaluationWeights Create(int price, int leadTime, int rating, int payment)
    {
        int[] all = [price, leadTime, rating, payment];
        return all.Any(w => w is < 0 or > 100) || all.Sum() != 100
            ? throw new BusinessRuleViolationException(InvalidCode, "Evaluation weights must be between 0 and 100 and sum to 100.")
            : new EvaluationWeights(price, leadTime, rating, payment);
    }

    /// <summary>
    /// Reads the stored JSON, falling back to the default weights.
    /// </summary>
    /// <param name="json">The JSON ("price_weight", "lead_time_weight", "supplier_rating_weight", "payment_terms_weight").</param>
    /// <returns>The weights.</returns>
    public static EvaluationWeights FromJson(string? json)
    {
        var map = string.IsNullOrWhiteSpace(json) ? null : System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, int>>(json);
        return map is null || map.Count == 0
            ? Default
            : Create(
                map.GetValueOrDefault("price_weight", 60),
                map.GetValueOrDefault("lead_time_weight", 25),
                map.GetValueOrDefault("supplier_rating_weight", 15),
                map.GetValueOrDefault("payment_terms_weight", 0));
    }

    /// <summary>
    /// Serializes the weights.
    /// </summary>
    /// <returns>The JSON.</returns>
    public string ToJson() => System.Text.Json.JsonSerializer.Serialize(ToMap());

    /// <summary>
    /// Gets the weights as the API map.
    /// </summary>
    /// <returns>The map.</returns>
    public IReadOnlyDictionary<string, int> ToMap() => new Dictionary<string, int>(StringComparer.Ordinal)
    {
        ["price_weight"] = PriceWeight,
        ["lead_time_weight"] = LeadTimeWeight,
        ["supplier_rating_weight"] = SupplierRatingWeight,
        ["payment_terms_weight"] = PaymentTermsWeight,
    };
}
