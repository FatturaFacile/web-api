// <copyright file="ProcurementAgreementPayloadsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.ApprovalMatrices;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FluentValidation;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ProcurementAgreementPayloadsTests
{
    private static readonly Guid Route = Guid.NewGuid();

    [Fact]
    public async Task Catalog_ReadsEveryFieldAndTheRouteIdentifier()
    {
        var supplier = Guid.NewGuid();
        var body = Json($$"""{ "supplier_id": "{{supplier}}", "supplier_part_number": "PN-1", "internal_sku": "SKU", "name": "Bolt", "description": "M8", "uom": "BOX", "lead_time_days": 4, "minimum_order_quantity": "2.5", "is_active": false }""");

        var create = await CatalogPayload(body).EnsureCreateAsync(new PassThrough<CreateSupplierCatalogCommand>(), CancellationToken.None);
        var update = await CatalogPayload(body).EnsureUpdateAsync(Route, new PassThrough<UpdateSupplierCatalogCommand>(), CancellationToken.None);

        Assert.Equal((supplier, "PN-1", "SKU", "Bolt", "M8", "BOX", 4, 2.5m, false), (create.Input.SupplierId.Value, create.Input.SupplierPartNumber.Value, create.Input.InternalSku.Value, create.Input.Name.Value, create.Input.Description.Value, create.Input.Uom.Value, create.Input.LeadTimeDays.Value, create.Input.MinimumOrderQuantity.Value, create.Input.IsActive.Value));
        Assert.Equal(Route, update.Id);
    }

    [Fact]
    public async Task Catalog_AnAbsentFieldIsNotPresentAndAnExplicitNullIs()
    {
        var command = await CatalogPayload(Json(/*lang=json,strict*/ """{ "description": null }""")).EnsureCreateAsync(new PassThrough<CreateSupplierCatalogCommand>(), CancellationToken.None);

        Assert.False(command.Input.Name.HasValue);
        Assert.True(command.Input.Description.HasValue);
        Assert.Null(command.Input.Description.Value);
    }

    [Fact]
    public async Task Catalog_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "supplier_id": "not-a-guid", "supplier_part_number": 5, "lead_time_days": "soon", "minimum_order_quantity": "x", "is_active": "yes", "name": [] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => CatalogPayload(body).EnsureCreateAsync(new PassThrough<CreateSupplierCatalogCommand>(), CancellationToken.None));

        Assert.Equal(["is_active", "lead_time_days", "minimum_order_quantity", "name", "supplier_id", "supplier_part_number"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Price_ReadsTheTierAndTheRouteCatalog()
    {
        var body = Json(/*lang=json,strict*/ """{ "currency": "chf", "min_quantity": 10, "unit_price": "1.25", "valid_from": "2026-01-01", "valid_to": null }""");

        var command = await SupplierPricePayload.Parse(body).EnsureAsync(Route, new PassThrough<AddSupplierPriceCommand>(), CancellationToken.None);

        Assert.Equal((Route, "chf", 10m, 1.25m, new DateOnly(2026, 1, 1)), (command.CatalogId, command.Input.Currency.Value, command.Input.MinQuantity.Value, command.Input.UnitPrice.Value, command.Input.ValidFrom.Value));
        Assert.True(command.Input.ValidTo.HasValue);
        Assert.Null(command.Input.ValidTo.Value);
    }

    [Fact]
    public async Task Price_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "currency": 3, "min_quantity": "many", "unit_price": {}, "valid_from": "01/02/2026", "valid_to": "x" }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => SupplierPricePayload.Parse(body).EnsureAsync(Route, new PassThrough<AddSupplierPriceCommand>(), CancellationToken.None));

        Assert.Equal(["currency", "min_quantity", "unit_price", "valid_from", "valid_to"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Contract_ReadsEveryField()
    {
        var supplier = Guid.NewGuid();
        var body = Json($$"""{ "supplier_id": "{{supplier}}", "contract_number": "C-1", "title": "T", "contract_type": "blanket", "status": "active", "starts_at": "2026-01-01", "ends_at": "2026-12-31", "total_committed_amount": 1000, "consumed_amount": "5.5", "minimum_spend_amount": null, "alert_threshold_percent": 75, "currency": "chf", "payment_terms_code": "NET30", "incoterms": "EXW" }""");

        var create = await SupplierContractPayload.Parse(body).EnsureCreateAsync(new PassThrough<CreateSupplierContractCommand>(), CancellationToken.None);
        var update = await SupplierContractPayload.Parse(body).EnsureUpdateAsync(Route, new PassThrough<UpdateSupplierContractCommand>(), CancellationToken.None);

        var input = create.Input;
        Assert.Equal((supplier, "C-1", "T", "blanket", "active"), (input.SupplierId.Value, input.ContractNumber.Value, input.Title.Value, input.ContractType.Value, input.Status.Value));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), 1000m, 5.5m, 75m), (input.StartsAt.Value, input.EndsAt.Value, input.TotalCommittedAmount.Value, input.ConsumedAmount.Value, input.AlertThresholdPercent.Value));
        Assert.Equal(("chf", "NET30", "EXW"), (input.Currency.Value, input.PaymentTermsCode.Value, input.Incoterms.Value));
        Assert.True(input.MinimumSpendAmount.HasValue);
        Assert.Null(input.MinimumSpendAmount.Value);
        Assert.Equal(Route, update.Id);
    }

    [Fact]
    public async Task Contract_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "supplier_id": 1, "contract_number": 2, "starts_at": "tomorrow", "ends_at": 5, "total_committed_amount": "lots", "alert_threshold_percent": [] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => SupplierContractPayload.Parse(body).EnsureCreateAsync(new PassThrough<CreateSupplierContractCommand>(), CancellationToken.None));

        Assert.Equal(["alert_threshold_percent", "contract_number", "ends_at", "starts_at", "supplier_id", "total_committed_amount"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task ContractLine_ReadsEveryFieldAndTheRouteContract()
    {
        var catalog = Guid.NewGuid();
        var body = Json($$"""{ "supplier_catalog_id": "{{catalog}}", "description": "Bolts", "uom": "BOX", "unit_price": 1.5, "tax_rate": 7.7, "committed_quantity": 100, "price_valid_from": "2026-01-01", "price_valid_to": "2026-06-30" }""");

        var command = await SupplierContractLinePayload.Parse(body).EnsureAsync(Route, new PassThrough<AddSupplierContractLineCommand>(), CancellationToken.None);

        Assert.Equal((Route, catalog, "Bolts", "BOX", 1.5m, 7.7m, 100m), (command.ContractId, command.Input.SupplierCatalogId.Value, command.Input.Description.Value, command.Input.Uom.Value, command.Input.UnitPrice.Value, command.Input.TaxRate.Value, command.Input.CommittedQuantity.Value));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 6, 30)), (command.Input.PriceValidFrom.Value, command.Input.PriceValidTo.Value));
    }

    [Fact]
    public async Task ContractLine_ReportsTheTypeErrorsByField()
    {
        var body = Json(/*lang=json,strict*/ """{ "supplier_catalog_id": "x", "description": 1, "unit_price": "free", "price_valid_from": "soon" }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => SupplierContractLinePayload.Parse(body).EnsureAsync(Route, new PassThrough<AddSupplierContractLineCommand>(), CancellationToken.None));

        Assert.Equal(["description", "price_valid_from", "supplier_catalog_id", "unit_price"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task CallOff_ReadsTheHeaderAndTheLines()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        var center = Guid.NewGuid();
        var body = Json($$"""{ "order_date": "2026-12-01", "expected_delivery_date": "2026-12-20", "cost_center_id": "{{center}}", "notes": "Rush", "lines": [ { "supplier_contract_line_id": "{{first}}", "quantity_ordered": 5, "expected_delivery_date": "2026-12-22" }, { "supplier_contract_line_id": "{{second}}", "quantity_ordered": "2.5" } ] }""");

        var command = await ContractCallOffPayload.Parse(body).EnsureAsync(Route, new PassThrough<CreateContractCallOffCommand>(), CancellationToken.None);

        Assert.Equal((Route, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 20), center, "Rush"), (command.ContractId, command.Input.OrderDate.Value, command.Input.ExpectedDeliveryDate.Value, command.Input.CostCenterId.Value, command.Input.Notes.Value));
        var lines = command.Input.Lines.Value!;
        Assert.Equal(2, lines.Count);
        Assert.Equal((first, 5m, new DateOnly(2026, 12, 22)), (lines[0].SupplierContractLineId, lines[0].QuantityOrdered, lines[0].ExpectedDeliveryDate));
        Assert.Equal((second, 2.5m, null), (lines[1].SupplierContractLineId, lines[1].QuantityOrdered, lines[1].ExpectedDeliveryDate));
    }

    [Fact]
    public async Task CallOff_ReportsTheTypeErrorsOfTheLinesWithTheirIndex()
    {
        var body = Json(/*lang=json,strict*/ """{ "expected_delivery_date": "2026-12-20", "lines": [ { "supplier_contract_line_id": "x", "quantity_ordered": "many", "expected_delivery_date": "soon" } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ContractCallOffPayload.Parse(body).EnsureAsync(Route, new PassThrough<CreateContractCallOffCommand>(), CancellationToken.None));

        Assert.Equal(["lines.0.expected_delivery_date", "lines.0.quantity_ordered", "lines.0.supplier_contract_line_id"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task CallOff_AnInvalidLinesFieldIsReported()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ContractCallOffPayload.Parse(Json(/*lang=json,strict*/ """{ "lines": 5, "notes": 4 }""")).EnsureAsync(Route, new PassThrough<CreateContractCallOffCommand>(), CancellationToken.None));

        Assert.Contains("lines", error.Errors.Keys);
        Assert.Contains("notes", error.Errors.Keys);
    }

    [Fact]
    public async Task ProcurementMatrix_ReadsTheTargetTheCurrencyAndTheTiers()
    {
        var center = Guid.NewGuid();
        var body = Json($$"""{ "target": "purchase_order", "name": "Spend", "cost_center_id": "{{center}}", "tiers": [ { "tier_level": 1, "approver_type": "role", "approver_value": "admin", "threshold_min": 0, "threshold_max": "1000.5", "currency": "chf" } ] }""");

        var command = await ApprovalMatrixPayload.Parse(body, procurement: true).EnsureProcurementAsync(new PassThrough<CreateProcurementApprovalMatrixCommand>(), CancellationToken.None);

        Assert.Equal(("purchase_order", "Spend", center), (command.Input.Target.Value, command.Input.Name.Value, command.Input.CostCenterId.Value));
        var tier = Assert.Single(command.Input.Tiers.Value!);
        Assert.Equal((1, "role", "admin", 0m, 1000.5m, "chf"), (tier.TierLevel, tier.ApproverType, tier.ApproverValue, tier.ThresholdMin, tier.ThresholdMax, tier.Currency));
    }

    [Fact]
    public async Task InvoiceMatrix_IgnoresTheTargetAndTheCurrency()
    {
        var body = Json(/*lang=json,strict*/ """{ "target": "purchase_order", "name": "Spend", "tiers": [ { "tier_level": 2, "approver_type": "user", "approver_value": "u", "currency": "chf" } ] }""");

        var command = await ApprovalMatrixPayload.Parse(body, procurement: false).EnsureInvoiceAsync(new PassThrough<CreateInvoiceApprovalMatrixCommand>(), CancellationToken.None);

        Assert.False(command.Input.Target.HasValue);
        var tier = Assert.Single(command.Input.Tiers.Value!);
        Assert.Equal((2, "user", null, null, null), (tier.TierLevel, tier.ApproverType, tier.ThresholdMin, tier.ThresholdMax, tier.Currency));
    }

    [Fact]
    public async Task Matrix_ReportsTheTypeErrorsOfTheTiersWithTheirIndex()
    {
        var body = Json(/*lang=json,strict*/ """{ "target": 1, "name": 2, "tiers": [ { "tier_level": "one", "approver_type": 3, "approver_value": 4, "threshold_min": "x", "threshold_max": [], "currency": 5 } ] }""");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ApprovalMatrixPayload.Parse(body, procurement: true).EnsureProcurementAsync(new PassThrough<CreateProcurementApprovalMatrixCommand>(), CancellationToken.None));

        Assert.Equal(["name", "target", "tiers.0.approver_type", "tiers.0.approver_value", "tiers.0.currency", "tiers.0.threshold_max", "tiers.0.threshold_min", "tiers.0.tier_level"], error.Errors.Keys.Order(StringComparer.Ordinal));
    }

    private static SupplierCatalogPayload CatalogPayload(JsonElement body) => SupplierCatalogPayload.Parse(body);

    private static JsonElement Json(string text) => JsonElement.Parse(text);

    private sealed class PassThrough<T> : AbstractValidator<T>;
}
