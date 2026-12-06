// <copyright file="LedgerAccountMappingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.Mappings;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of an account mapping request body: the body of the creation and of the replacement of a mapping (Laravel
/// "StoreAccountMappingRequest").
/// </summary>
public sealed class LedgerAccountMappingPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveLedgerAccountMappingCommand _template;

    private LedgerAccountMappingPayload(JsonFieldReader reader, SaveLedgerAccountMappingCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static LedgerAccountMappingPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveLedgerAccountMappingCommand
        {
            SourceAccountId = reader.ReadGuid(body, "source_account_id").Value,
            TargetAccountId = reader.ReadGuid(body, "target_account_id").Value,
            SourceStandard = reader.ReadString(body, "source_standard").Value,
            TargetStandard = reader.ReadString(body, "target_standard").Value,
            TargetAccountCode = reader.ReadString(body, "target_account_code").Value,
            TargetAccountName = reader.ReadString(body, "target_account_name").Value,
            MappingType = reader.ReadString(body, "mapping_type").Value,
            IsBidirectional = reader.ReadBoolean(body, "is_bidirectional").Value,
            AllocationPercentage = reader.ReadDecimal(body, "allocation_percentage").Value,
            Notes = reader.ReadString(body, "notes").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
        };
        return new LedgerAccountMappingPayload(reader, template);
    }

    /// <summary>
    /// Builds the save command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The mapping to replace, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveLedgerAccountMappingCommand> EnsureTypesAsync(Guid? id, IValidator<SaveLedgerAccountMappingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);
}
