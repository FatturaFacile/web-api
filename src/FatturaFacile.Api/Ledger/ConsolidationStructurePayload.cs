// <copyright file="ConsolidationStructurePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the JSON bodies that shape a consolidation group: the members, the intercompany relations and their account mappings (Laravel
/// "StoreConsolidationMemberRequest", "StoreIntercompanyRelationRequest" and "StoreIntercompanyMappingRequest"). JSON type mistakes are
/// kept for the validation step.
/// </summary>
public static class ConsolidationStructurePayload
{
    /// <summary>
    /// Reads the body of the addition or the change of a member and validates it.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="memberId">The member to change, or <see langword="null"/> to add one.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveConsolidationMemberCommand> ReadMemberAsync(Guid groupId, Guid? memberId, JsonElement body, IValidator<SaveConsolidationMemberCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveConsolidationMemberCommand(groupId, memberId)
        {
            MemberTenantId = reader.ReadGuid(body, "member_tenant_id").Value,
            OwnershipPercentage = reader.ReadDecimal(body, "ownership_percentage").Value,
            ConsolidationMethod = reader.ReadString(body, "consolidation_method").Value,
            HolderTenantId = reader.ReadGuid(body, "holder_tenant_id").Value,
            FiscalYearOffsetMonths = reader.ReadInt(body, "fiscal_year_offset_months").Value,
            ConsolidationBasis = reader.ReadString(body, "consolidation_basis").Value,
            TaxRate = reader.ReadDecimal(body, "tax_rate").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of the creation of an intercompany relation and validates it; the currency is trimmed and put in capitals first.
    /// </summary>
    /// <param name="groupId">The group.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateIntercompanyRelationCommand> ReadRelationAsync(Guid groupId, JsonElement body, IValidator<CreateIntercompanyRelationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateIntercompanyRelationCommand(groupId)
        {
            EntityATenantId = reader.ReadGuid(body, "entity_a_tenant_id").Value,
            EntityBTenantId = reader.ReadGuid(body, "entity_b_tenant_id").Value,
            ToleranceAmount = reader.ReadDecimal(body, "tolerance_amount").Value,
            Currency = reader.ReadString(body, "currency").Value?.ToUpperInvariant(),
            Description = reader.ReadString(body, "description").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of the addition of an account mapping to a relation and validates it.
    /// </summary>
    /// <param name="relationId">The relation.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddIntercompanyMappingCommand> ReadMappingAsync(Guid relationId, JsonElement body, IValidator<AddIntercompanyMappingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddIntercompanyMappingCommand(relationId)
        {
            MappingType = reader.ReadString(body, "mapping_type").Value,
            AccountAId = reader.ReadGuid(body, "account_a_id").Value,
            AccountBId = reader.ReadGuid(body, "account_b_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
