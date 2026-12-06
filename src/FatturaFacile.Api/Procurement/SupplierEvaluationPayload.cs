// <copyright file="SupplierEvaluationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Suppliers;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a formal supplier evaluation: evaluation_period_start, evaluation_period_end, on_time_delivery_rate,
/// quality_acceptance_rate, price_competitiveness_score, overall_rating, is_approved_vendor and comments.
/// </summary>
public sealed class SupplierEvaluationPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierEvaluationInput _input;

    private SupplierEvaluationPayload(JsonFieldReader reader, SupplierEvaluationInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierEvaluationPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierEvaluationInput
        {
            EvaluationPeriodStart = reader.ReadString(body, "evaluation_period_start"),
            EvaluationPeriodEnd = reader.ReadString(body, "evaluation_period_end"),
            OnTimeDeliveryRate = reader.ReadDecimal(body, "on_time_delivery_rate"),
            QualityAcceptanceRate = reader.ReadDecimal(body, "quality_acceptance_rate"),
            PriceCompetitivenessScore = reader.ReadDecimal(body, "price_competitiveness_score"),
            OverallRating = reader.ReadString(body, "overall_rating"),
            IsApprovedVendor = reader.ReadBoolean(body, "is_approved_vendor"),
            Comments = reader.ReadString(body, "comments"),
        };
        return new SupplierEvaluationPayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="supplierId">The supplier of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<RecordSupplierEvaluationCommand> EnsureAsync(Guid supplierId, IValidator<RecordSupplierEvaluationCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new RecordSupplierEvaluationCommand(supplierId, _input), validator, cancellationToken);
}
