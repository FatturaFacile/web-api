// <copyright file="LedgerAccountMappingPayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Mappings;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class LedgerAccountMappingPayloadTests
{
    [Fact]
    public async Task Parse_ReadsEveryField()
    {
        var source = Guid.NewGuid();
        var target = Guid.NewGuid();
        var id = Guid.NewGuid();
        var payload = LedgerAccountMappingPayload.Parse(Json($$"""{ "source_account_id": "{{source}}", "target_account_id": "{{target}}", "source_standard": "a", "target_standard": "b", "target_account_code": "c", "target_account_name": "d", "mapping_type": "split", "is_bidirectional": false, "allocation_percentage": 12.5, "notes": "n", "is_active": false }"""));

        var command = await payload.EnsureTypesAsync(id, new Pass(), CancellationToken.None);

        Assert.Equal(id, command.Id);
        Assert.Equal((source, target, "a", "b", "c", "d"), (command.SourceAccountId, command.TargetAccountId, command.SourceStandard, command.TargetStandard, command.TargetAccountCode, command.TargetAccountName));
        Assert.Equal(("split", false, 12.5m, "n", false), (command.MappingType, command.IsBidirectional, command.AllocationPercentage, command.Notes, command.IsActive));
    }

    [Fact]
    public async Task Parse_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var command = await LedgerAccountMappingPayload.Parse(Json("{}")).EnsureTypesAsync(id: null, new Pass(), CancellationToken.None);

        Assert.Null(command.Id);
        Assert.Null(command.SourceAccountId);
        Assert.Null(command.AllocationPercentage);
        Assert.Null(command.IsActive);
    }

    [Fact]
    public async Task Parse_ReportsTheTypeErrorsByField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            LedgerAccountMappingPayload.Parse(Json(/*lang=json,strict*/ """{ "source_account_id": "nope", "is_bidirectional": "x", "allocation_percentage": "y", "notes": 1 }""")).EnsureTypesAsync(null, new Pass(), CancellationToken.None));

        Assert.Equal(["allocation_percentage", "is_bidirectional", "notes", "source_account_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class Pass : AbstractValidator<SaveLedgerAccountMappingCommand>;
}
