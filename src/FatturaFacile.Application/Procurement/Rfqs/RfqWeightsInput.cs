// <copyright file="RfqWeightsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The "evaluation_weights" object of an RFQ request.
/// </summary>
/// <param name="PriceWeight">The price weight (0 to 100).</param>
/// <param name="LeadTimeWeight">The lead time weight (0 to 100).</param>
/// <param name="SupplierRatingWeight">The supplier rating weight (0 to 100).</param>
/// <param name="PaymentTermsWeight">The payment terms weight (0 to 100).</param>
public sealed record RfqWeightsInput(int? PriceWeight, int? LeadTimeWeight, int? SupplierRatingWeight, int? PaymentTermsWeight)
{
    /// <summary>
    /// Resolves the weights of an optional input (Laravel "EvaluationWeights::fromArray": a missing weight takes its default
    /// of 60, 25, 15 and 0, no object at all means the default weights).
    /// </summary>
    /// <param name="input">The input, or <see langword="null"/>.</param>
    /// <returns>The weights.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">A weight is out of range or the weights do not sum to 100.</exception>
    public static EvaluationWeights Resolve(RfqWeightsInput? input) =>
        input is null
            ? EvaluationWeights.Default
            : EvaluationWeights.Create(input.PriceWeight ?? 60, input.LeadTimeWeight ?? 25, input.SupplierRatingWeight ?? 15, input.PaymentTermsWeight ?? 0);
}
