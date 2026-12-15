// <copyright file="PurchaseOrderWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.ProcurementOrderFixtures;

#pragma warning disable SA1312, IDE0059 // Deconstructed tuple elements keep the names of the recorded values.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderWriterTests : IDisposable
{
    private const string ContractField = "supplier_contract_id";

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_WritesTheOrderWithTheDefaultsOfTheSupplier()
    {
        var supplier = _harness.AddOrderableSupplier(configure: s => s.SetCommercialTerms("EUR", "NET30", "EXW", 0m, "B"));
        var input = NewOrder(supplier.Id, Line(2m, 5m)) with
        {
            Currency = Text(" usd "),
            Notes = Text("Handle with care"),
            ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-20"),
        };

        var order = await Writer().CreateAsync(input, CancellationToken.None);

        Assert.Equal(("PO-2026-0001", "PO-2026-0001", "USD", PurchaseOrderTypes.Standard), (order.OrderNumber, order.PoNumber, order.Currency, order.OrderType));
        Assert.Equal(("NET30", "EXW", "[]", 1m), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress, order.ExchangeRate));
        Assert.Equal((TestDays.Of("2026-12-20"), "Handle with care", 12.20m), (order.ExpectedDeliveryDate, order.Notes, order.TotalGross));
        Assert.Same(order, Assert.Single(_harness.Repository<PurchaseOrder>().Items));
        var (DocumentType, DocumentId, Name, Payload) = Assert.Single(_harness.Events);
        Assert.Equal((DocumentTypes.PurchaseOrder, order.Id, "created"), (DocumentType, DocumentId, Name));
        Assert.Equal("PO-2026-0001", Payload!["po_number"]);
    }

    [Fact]
    public async Task Create_TakesEveryHeaderFieldOfTheRequest()
    {
        var supplier = _harness.AddOrderableSupplier();
        var (branch, department, costCenter, project, requisition) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var input = NewOrder(supplier.Id, Line(1m, 1m)) with
        {
            OrderType = Text("subcontract"),
            ExchangeRate = ProcurementOpt.M(1.1m),
            ExchangeRateDate = ProcurementOpt.Day("2026-11-30"),
            ExchangeRateSource = Text(" ECB "),
            BranchId = ProcurementOpt.G(branch),
            DepartmentId = ProcurementOpt.G(department),
            CostCenterId = ProcurementOpt.G(costCenter),
            ProjectId = ProcurementOpt.G(project),
            PaymentTermsCode = Text("NET60"),
            Incoterms = Text("FOB"),
            ShippingAddress = Text(/*lang=json,strict*/ """{"city":"Zurich"}"""),
            PurchaseRequisitionId = ProcurementOpt.G(requisition),
        };

        var order = await Writer().CreateAsync(input, CancellationToken.None);

        Assert.Equal(("subcontract", "EUR", 1.1m, TestDays.Of("2026-11-30"), "ECB"), (order.OrderType, order.Currency, order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));
        Assert.Equal((branch, department, costCenter, project), (order.BranchId, order.DepartmentId, order.CostCenterId, order.ProjectId));
        Assert.Equal(("NET60", "FOB", /*lang=json,strict*/ """{"city":"Zurich"}""", requisition), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress, order.PurchaseRequisitionId));
    }

    [Fact]
    public async Task Create_ANullExchangeRateMeansOne()
    {
        var supplier = _harness.AddOrderableSupplier();
        var input = NewOrder(supplier.Id) with { ExchangeRate = ProcurementOpt.M(null) };

        var order = await Writer().CreateAsync(input, CancellationToken.None);

        Assert.Equal(1m, order.ExchangeRate);
    }

    [Fact]
    public async Task Create_NumbersFromTheYearOfTheOrderDate()
    {
        var supplier = _harness.AddOrderableSupplier();
        var input = NewOrder(supplier.Id) with { OrderDate = ProcurementOpt.Day("2027-01-15") };

        var order = await Writer().CreateAsync(input, CancellationToken.None);

        Assert.Equal("PO-2027-0001", order.OrderNumber);
        _harness.Sequence.Verify(s => s.NextAsync(DocumentTypes.PurchaseOrder, 2027, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_WithAnActiveAgreementIsABlanketReleaseThatConsumesTheAgreement()
    {
        var supplier = _harness.AddOrderableSupplier();
        var contract = ActiveContract(supplier);
        var input = NewOrder(supplier.Id, Line(2m, 5m)) with
        {
            OrderType = Text(PurchaseOrderTypes.Standard),
            SupplierContractId = ProcurementOpt.G(contract.Id),
        };

        var order = await Writer().CreateAsync(input, CancellationToken.None);

        Assert.Equal((PurchaseOrderTypes.BlanketRelease, contract.Id, 10m), (order.OrderType, order.SupplierContractId, contract.ConsumedAmount));
    }

    [Fact]
    public async Task Create_RefusesAnAgreementOfAnotherSupplierOrAMissingOne()
    {
        var supplier = _harness.AddOrderableSupplier();
        var other = _harness.AddOrderableSupplier("SUP-2");
        var foreign = _harness.AddContract(other.Id, configure: c => c.ChangeStatus(SupplierContractStatuses.Active));

        var ofOther = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().CreateAsync(WithContract(supplier, foreign.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().CreateAsync(WithContract(supplier, Guid.NewGuid()), CancellationToken.None));

        Assert.Contains("does not belong", Assert.Single(ofOther.Errors[ContractField]), StringComparison.Ordinal);
        Assert.Contains(ContractField, missing.Errors.Keys);
        Assert.Empty(_harness.Events);
    }

    [Fact]
    public async Task Create_RefusesAnAgreementThatIsNotActive()
    {
        var supplier = _harness.AddOrderableSupplier();
        var draft = _harness.AddContract(supplier.Id);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().CreateAsync(WithContract(supplier, draft.Id), CancellationToken.None));

        Assert.Contains("draft", Assert.Single(error.Errors[ContractField]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_RefusesAnOrderDateOutsideTheAgreementValidity()
    {
        var supplier = _harness.AddOrderableSupplier();
        var contract = ActiveContract(supplier);
        var input = WithContract(supplier, contract.Id) with { OrderDate = ProcurementOpt.Day("2027-02-01") };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().CreateAsync(input, CancellationToken.None));

        Assert.Contains("outside the validity", Assert.Single(error.Errors[ContractField]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_RefusesAnIneligibleOrMissingSupplier()
    {
        var unlinked = _harness.AddSupplier();
        _harness.UnlinkContact(unlinked);

        var ineligible = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().CreateAsync(NewOrder(unlinked.Id), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Writer().CreateAsync(NewOrder(Guid.NewGuid()), CancellationToken.None));

        Assert.Contains("supplier_id", ineligible.Errors.Keys);
        Assert.Equal("supplier_not_found", missing.Code);
    }

    [Fact]
    public async Task Update_ChangesTheHeaderFieldsThatAreSent()
    {
        var order = DraftOrder();
        _ = _harness.AddOrderLine(order);
        var (branch, department, costCenter, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var input = new PurchaseOrderInput
        {
            OrderDate = ProcurementOpt.Day("2026-12-10"),
            ExpectedDeliveryDate = ProcurementOpt.Day("2026-12-20"),
            Currency = Text("chf"),
            ExchangeRate = ProcurementOpt.M(2m),
            ExchangeRateDate = ProcurementOpt.Day("2026-12-09"),
            ExchangeRateSource = Text("ECB"),
            BranchId = ProcurementOpt.G(branch),
            DepartmentId = ProcurementOpt.G(department),
            CostCenterId = ProcurementOpt.G(costCenter),
            ProjectId = ProcurementOpt.G(project),
            PaymentTermsCode = Text("NET45"),
            Incoterms = Text("FOB"),
            ShippingAddress = Text(/*lang=json,strict*/ """{"city":"Bern"}"""),
            Notes = Text("Updated"),
        };

        await Writer().UpdateAsync(order, input, CancellationToken.None);

        Assert.Equal((TestDays.Of("2026-12-10"), TestDays.Of("2026-12-20"), "CHF"), (order.Date, order.ExpectedDeliveryDate, order.Currency));
        Assert.Equal((2m, TestDays.Of("2026-12-09"), "ECB"), (order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));
        Assert.Equal((branch, department, costCenter, project), (order.BranchId, order.DepartmentId, order.CostCenterId, order.ProjectId));
        Assert.Equal(("NET45", "FOB", /*lang=json,strict*/ """{"city":"Bern"}""", "Updated"), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress, order.Notes));
        Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        var (DocumentType, DocumentId, Name, Payload) = Assert.Single(_harness.Events);
        Assert.Equal("updated", Name);
        Assert.Null(Payload);
    }

    [Fact]
    public async Task Update_LeavesUntouchedWhatIsNotSent()
    {
        var order = DraftOrder();
        var (branch, department, costCenter, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        order.SetDeliveryDueDate(TestDays.Of("2026-12-20"));
        order.SetExchange(1.5m, TestDays.Of("2026-11-01"), "SRC");
        order.SetDimensions(branch, department, costCenter, project);
        order.SetCommercialTerms("NET30", "EXW", "[1]");
        order.SetNotes("keep");

        await Writer().UpdateAsync(order, new PurchaseOrderInput(), CancellationToken.None);

        Assert.Equal((TestDays.Of("2026-12-01"), TestDays.Of("2026-12-20"), "EUR"), (order.Date, order.ExpectedDeliveryDate, order.Currency));
        Assert.Equal((1.5m, TestDays.Of("2026-11-01"), "SRC"), (order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));
        Assert.Equal((branch, department, costCenter, project), (order.BranchId, order.DepartmentId, order.CostCenterId, order.ProjectId));
        Assert.Equal(("NET30", "EXW", "[1]", "keep"), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress, order.Notes));
    }

    [Fact]
    public async Task Update_AppliesThePartsOfTheExchangeThatAreSent()
    {
        var order = DraftOrder();
        order.SetExchange(1.5m, TestDays.Of("2026-11-01"), "SRC");

        await Writer().UpdateAsync(order, new PurchaseOrderInput { ExchangeRate = ProcurementOpt.M(2m) }, CancellationToken.None);
        Assert.Equal((2m, TestDays.Of("2026-11-01"), "SRC"), (order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));

        await Writer().UpdateAsync(order, new PurchaseOrderInput { ExchangeRateDate = ProcurementOpt.Day("2026-12-05") }, CancellationToken.None);
        Assert.Equal((2m, TestDays.Of("2026-12-05"), "SRC"), (order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));

        await Writer().UpdateAsync(order, new PurchaseOrderInput { ExchangeRateSource = Text(null) }, CancellationToken.None);
        Assert.Equal((2m, TestDays.Of("2026-12-05"), null), (order.ExchangeRate, order.ExchangeRateDate, order.ExchangeRateSource));

        await Writer().UpdateAsync(order, new PurchaseOrderInput { ExchangeRate = ProcurementOpt.M(null) }, CancellationToken.None);
        Assert.Equal(1m, order.ExchangeRate);
    }

    [Fact]
    public async Task Update_AppliesThePartsOfTheDimensionsThatAreSent()
    {
        var order = DraftOrder();
        var (branch, department, costCenter, project) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        order.SetDimensions(branch, department, costCenter, project);
        var newBranch = Guid.NewGuid();

        await Writer().UpdateAsync(order, new PurchaseOrderInput { CostCenterId = ProcurementOpt.G(null) }, CancellationToken.None);
        Assert.Equal((branch, department, null, project), (order.BranchId, order.DepartmentId, order.CostCenterId, order.ProjectId));

        await Writer().UpdateAsync(order, new PurchaseOrderInput { BranchId = ProcurementOpt.G(newBranch) }, CancellationToken.None);
        Assert.Equal((newBranch, department, null, project), (order.BranchId, order.DepartmentId, order.CostCenterId, order.ProjectId));
    }

    [Fact]
    public async Task Update_AppliesThePartsOfTheTermsThatAreSent()
    {
        var order = DraftOrder();
        order.SetCommercialTerms("NET30", "EXW", "[1]");

        await Writer().UpdateAsync(order, new PurchaseOrderInput { ShippingAddress = Text(null) }, CancellationToken.None);
        Assert.Equal(("NET30", "EXW", "[]"), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress));

        await Writer().UpdateAsync(order, new PurchaseOrderInput { PaymentTermsCode = Text("  ") }, CancellationToken.None);
        Assert.Equal((null, "EXW", "[]"), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress));

        await Writer().UpdateAsync(order, new PurchaseOrderInput { Incoterms = Text("FOB") }, CancellationToken.None);
        Assert.Equal((null, "FOB", "[]"), (order.PaymentTermsCode, order.Incoterms, order.ShippingAddress));
    }

    [Fact]
    public async Task Update_CanClearTheNotesAndTheDeliveryDate()
    {
        var order = DraftOrder();
        order.SetNotes("old");
        order.SetDeliveryDueDate(TestDays.Of("2026-12-20"));
        var input = new PurchaseOrderInput { Notes = Text(null), ExpectedDeliveryDate = ProcurementOpt.Day(null) };

        await Writer().UpdateAsync(order, input, CancellationToken.None);

        Assert.Equal((null, null), (order.Notes, order.ExpectedDeliveryDate));
    }

    [Fact]
    public async Task Update_ReplacesTheLines()
    {
        var order = DraftOrder();
        _ = _harness.AddOrderLine(order, 10m, 5m);
        var input = new PurchaseOrderInput { Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>([Line(3m, 4m)]) };

        await Writer().UpdateAsync(order, input, CancellationToken.None);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal((3m, 12m), (line.QuantityOrdered, order.TotalNet));
    }

    [Fact]
    public async Task Update_ReplacesTheLinesOfAnAgreementOrderAgainstTheAgreement()
    {
        var order = DraftOrder();
        var supplier = _harness.Repository<Supplier>().Items.Single();
        var contract = ActiveContract(supplier);
        order.LinkSources(contract.Id, purchaseRequisitionId: null);
        var contractLine = _harness.AddContractLine(contract.Id, configure: l => l.SetCommittedQuantity(100m));
        var line = new PurchaseOrderLineInput { QuantityOrdered = 5m, SupplierContractLineId = contractLine.Id };
        var input = new PurchaseOrderInput { Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>([line]) };

        await Writer().UpdateAsync(order, input, CancellationToken.None);

        Assert.Equal((5m, 50m), (contractLine.ReleasedQuantity, contract.ConsumedAmount));
    }

    [Fact]
    public async Task Writer_RejectsNullArguments()
    {
        var order = DraftOrder();

        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().CreateAsync(input: null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().UpdateAsync(order: null!, new PurchaseOrderInput(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().UpdateAsync(order, input: null!, CancellationToken.None));
    }

    private static PurchaseOrderInput WithContract(Supplier supplier, Guid contractId) =>
        NewOrder(supplier.Id, Line(1m, 1m)) with { SupplierContractId = ProcurementOpt.G(contractId) };

    private PurchaseOrderWriter Writer() => _harness.Service<PurchaseOrderWriter>();

    private PurchaseOrder DraftOrder()
    {
        var supplier = _harness.AddOrderableSupplier();
        return _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
    }

    private SupplierContract ActiveContract(Supplier supplier) =>
        _harness.AddContract(supplier.Id, configure: c => c.ChangeStatus(SupplierContractStatuses.Active));
}
