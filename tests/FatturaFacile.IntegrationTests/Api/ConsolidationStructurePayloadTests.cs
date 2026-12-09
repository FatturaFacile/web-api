// <copyright file="ConsolidationStructurePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ConsolidationStructurePayloadTests
{
    [Fact]
    public async Task Member_ReadsEveryField()
    {
        var group = Guid.NewGuid();
        var member = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var holder = Guid.NewGuid();
        var body = $$"""{ "member_tenant_id": "{{tenant}}", "ownership_percentage": "75.5", "consolidation_method": "proportional", "holder_tenant_id": "{{holder}}", "fiscal_year_offset_months": -3, "consolidation_basis": "own_year", "tax_rate": 24 }""";

        var command = await ConsolidationStructurePayload.ReadMemberAsync(group, member, Json(body), new PassMember(), CancellationToken.None);

        Assert.Equal((group, member), (command.GroupId, command.MemberId));
        Assert.Equal((tenant, 75.5m, "proportional", holder, -3, "own_year", 24m), (command.MemberTenantId, command.OwnershipPercentage, command.ConsolidationMethod, command.HolderTenantId, command.FiscalYearOffsetMonths, command.ConsolidationBasis, command.TaxRate));
    }

    [Fact]
    public async Task Member_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var group = Guid.NewGuid();

        var command = await ConsolidationStructurePayload.ReadMemberAsync(group, memberId: null, Json("{}"), new PassMember(), CancellationToken.None);

        Assert.Equal(new SaveConsolidationMemberCommand(group), command);
    }

    [Fact]
    public async Task Member_ReportsEveryTypeErrorAtOnce()
    {
        const string Body = /*lang=json,strict*/ """{ "member_tenant_id": 1, "ownership_percentage": "x", "consolidation_method": 2, "holder_tenant_id": "nope", "fiscal_year_offset_months": "y", "consolidation_basis": [], "tax_rate": "z" }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ConsolidationStructurePayload.ReadMemberAsync(Guid.NewGuid(), null, Json(Body), new PassMember(), CancellationToken.None));

        Assert.Equal(
            ["consolidation_basis", "consolidation_method", "fiscal_year_offset_months", "holder_tenant_id", "member_tenant_id", "ownership_percentage", "tax_rate"],
            error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Relation_ReadsEveryFieldAndCapitalisesTheCurrency()
    {
        var group = Guid.NewGuid();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var body = $$"""{ "entity_a_tenant_id": "{{a}}", "entity_b_tenant_id": "{{b}}", "tolerance_amount": "0.5", "currency": " chf ", "description": "D" }""";

        var command = await ConsolidationStructurePayload.ReadRelationAsync(group, Json(body), new PassRelation(), CancellationToken.None);

        Assert.Equal(group, command.GroupId);
        Assert.Equal((a, b, 0.5m, "CHF", "D"), (command.EntityATenantId, command.EntityBTenantId, command.ToleranceAmount, command.Currency, command.Description));
    }

    [Fact]
    public async Task Relation_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var group = Guid.NewGuid();

        var command = await ConsolidationStructurePayload.ReadRelationAsync(group, Json("{}"), new PassRelation(), CancellationToken.None);

        Assert.Equal(new CreateIntercompanyRelationCommand(group), command);
        Assert.Null(command.Currency);
    }

    [Fact]
    public async Task Relation_ReportsEveryTypeErrorAtOnce()
    {
        const string Body = /*lang=json,strict*/ """{ "entity_a_tenant_id": 1, "entity_b_tenant_id": "x", "tolerance_amount": "y", "currency": 5, "description": [] }""";

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ConsolidationStructurePayload.ReadRelationAsync(Guid.NewGuid(), Json(Body), new PassRelation(), CancellationToken.None));

        Assert.Equal(["currency", "description", "entity_a_tenant_id", "entity_b_tenant_id", "tolerance_amount"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Mapping_ReadsEveryField()
    {
        var relation = Guid.NewGuid();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var body = $$"""{ "mapping_type": "revenue_cost", "account_a_id": "{{a}}", "account_b_id": "{{b}}" }""";

        var command = await ConsolidationStructurePayload.ReadMappingAsync(relation, Json(body), new PassMapping(), CancellationToken.None);

        Assert.Equal(relation, command.RelationId);
        Assert.Equal(("revenue_cost", a, b), (command.MappingType, command.AccountAId, command.AccountBId));
    }

    [Fact]
    public async Task Mapping_AnEmptyObjectLeavesEveryFieldUnset()
    {
        var relation = Guid.NewGuid();

        var command = await ConsolidationStructurePayload.ReadMappingAsync(relation, Json("{}"), new PassMapping(), CancellationToken.None);

        Assert.Equal(new AddIntercompanyMappingCommand(relation), command);
    }

    [Fact]
    public async Task Mapping_ReportsEveryTypeErrorAtOnce()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            ConsolidationStructurePayload.ReadMappingAsync(Guid.NewGuid(), Json(/*lang=json,strict*/ """{ "mapping_type": 1, "account_a_id": "x", "account_b_id": 2 }"""), new PassMapping(), CancellationToken.None));

        Assert.Equal(["account_a_id", "account_b_id", "mapping_type"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassMember : AbstractValidator<SaveConsolidationMemberCommand>;

    private sealed class PassRelation : AbstractValidator<CreateIntercompanyRelationCommand>;

    private sealed class PassMapping : AbstractValidator<AddIntercompanyMappingCommand>;
}
