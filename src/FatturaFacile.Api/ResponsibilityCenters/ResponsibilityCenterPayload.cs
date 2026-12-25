// <copyright file="ResponsibilityCenterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ResponsibilityCenters;
using FluentValidation;

namespace FatturaFacile.Api.ResponsibilityCenters;

/// <summary>Reads the bodies of the requests of the responsibility center accounting.</summary>
public static class ResponsibilityCenterPayload
{
    /// <summary>Reads the body of <see cref="SaveResponsibilityCenterCommand"/>.</summary>
    /// <param name="id">The center to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveResponsibilityCenterCommand> CenterAsync(
        Guid? id,
        JsonElement body,
        IValidator<SaveResponsibilityCenterCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveResponsibilityCenterCommand
        {
            Id = id,
            ParentId = reader.ReadGuid(body, "parent_id"),
            CompanyId = reader.ReadGuid(body, "company_id"),
            AnalyticalCostCenterId = reader.ReadGuid(body, "analytical_cost_center_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            CenterType = reader.ReadString(body, "center_type"),
            ManagerUserId = reader.ReadGuid(body, "manager_user_id"),
            ManagerName = reader.ReadString(body, "manager_name"),
            Currency = reader.ReadString(body, "currency"),
            InvestedCapital = reader.ReadDecimal(body, "invested_capital"),
            InternalTransferPricingRule = reader.ReadString(body, "internal_transfer_pricing_rule"),
            InternalMarkupPct = reader.ReadDecimal(body, "internal_markup_pct"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordInternalTransferCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordInternalTransferCommand> TransferAsync(
        JsonElement body,
        IValidator<RecordInternalTransferCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordInternalTransferCommand(
            reader.ReadGuid(body, "from_center_id").Value,
            reader.ReadGuid(body, "to_center_id").Value,
            reader.ReadDateOnly(body, "transfer_date").Value,
            reader.ReadString(body, "description").Value,
            reader.ReadDecimal(body, "quantity").Value,
            reader.ReadDecimal(body, "unit_cost").Value,
            reader.ReadString(body, "pricing_rule").Value,
            reader.ReadDecimal(body, "markup_pct").Value,
            reader.ReadDecimal(body, "transfer_price").Value,
            reader.ReadString(body, "reference").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
