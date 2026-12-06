// <copyright file="ApprovalMatrixPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the creation of an approval matrix: target (procurement matrices only), name, cost_center_id and the tiers
/// (tier_level, approver_type, approver_value, threshold_min, threshold_max and, for procurement matrices, currency).
/// </summary>
public sealed class ApprovalMatrixPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ApprovalMatrixInput _input;

    private ApprovalMatrixPayload(JsonFieldReader reader, ApprovalMatrixInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="procurement">Whether the body is a procurement matrix (target and tier currency) rather than an invoice matrix.</param>
    /// <returns>The payload.</returns>
    public static ApprovalMatrixPayload Parse(JsonElement body, bool procurement)
    {
        var reader = new JsonFieldReader();
        var input = new ApprovalMatrixInput
        {
            Target = procurement ? reader.ReadString(body, "target") : default,
            Name = reader.ReadString(body, "name"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            Tiers = reader.ReadArray(body, "tiers").Select((tier, index) => ReadTier(reader, tier, index, procurement)),
        };
        return new ApprovalMatrixPayload(reader, input);
    }

    /// <summary>
    /// Builds the procurement matrix command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateProcurementApprovalMatrixCommand> EnsureProcurementAsync(IValidator<CreateProcurementApprovalMatrixCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateProcurementApprovalMatrixCommand(_input), validator, cancellationToken);

    /// <summary>
    /// Builds the invoice matrix command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateInvoiceApprovalMatrixCommand> EnsureInvoiceAsync(IValidator<CreateInvoiceApprovalMatrixCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateInvoiceApprovalMatrixCommand(_input), validator, cancellationToken);

    private static ApprovalMatrixTierInput ReadTier(JsonFieldReader reader, JsonElement tier, int index, bool procurement)
    {
        var key = "tiers." + index.ToString(CultureInfo.InvariantCulture);
        return new ApprovalMatrixTierInput(
            reader.ReadInt(tier, "tier_level", key + ".tier_level").Value,
            reader.ReadString(tier, "approver_type", key + ".approver_type").Value,
            reader.ReadString(tier, "approver_value", key + ".approver_value").Value,
            reader.ReadDecimal(tier, "threshold_min", key + ".threshold_min").Value,
            reader.ReadDecimal(tier, "threshold_max", key + ".threshold_max").Value,
            procurement ? reader.ReadString(tier, "currency", key + ".currency").Value : null);
    }
}
