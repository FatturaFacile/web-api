// <copyright file="ContractCallOffPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ContractCallOffPlannerTests
{
    private static readonly DateOnly Today = TestDays.Of("2026-12-01");

    [Fact]
    public void Plan_PricesEveryLineAtTheAgreedPrice()
    {
        var contract = Contract();
        var bolts = Line(contract, "Bolts", 10m);
        bolts.SetUom("BOX");
        bolts.SetCatalog(Guid.NewGuid());
        var nuts = Line(contract, "Nuts", 2.5m);
        var input = Input("2026-12-15", notes: " Rush ", items: [new ContractCallOffLineInput(bolts.Id, 5m, TestDays.Of("2026-12-20")), new ContractCallOffLineInput(nuts.Id, 3m, null)]);

        var draft = ContractCallOffPlanner.Plan(contract, Lines(bolts, nuts), input, Today);

        Assert.Equal((contract.Id, contract.SupplierId, "EUR", Today, TestDays.Of("2026-12-15"), "Rush", 57.5m), (draft.SupplierContractId, draft.SupplierId, draft.Currency, draft.OrderDate, draft.ExpectedDeliveryDate, draft.Notes, draft.NetAmount));
        Assert.Equal(("BOX", 10m, 22m, 50m, TestDays.Of("2026-12-20")), (draft.Lines[0].Uom, draft.Lines[0].UnitPrice, draft.Lines[0].TaxRate, draft.Lines[0].NetAmount, draft.Lines[0].ExpectedDeliveryDate));
        Assert.Equal(("Nuts", 3m, 7.5m, TestDays.Of("2026-12-15")), (draft.Lines[1].Description, draft.Lines[1].Quantity, draft.Lines[1].NetAmount, draft.Lines[1].ExpectedDeliveryDate));
        Assert.NotNull(draft.Lines[0].SupplierCatalogId);
    }

    [Fact]
    public void Plan_UsesTheGivenOrderDateCostCenterAndProject()
    {
        var contract = Contract();
        var line = Line(contract, "Bolts", 10m);
        var costCenter = Guid.NewGuid();
        var project = Guid.NewGuid();
        var input = Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 1m, null)]) with
        {
            OrderDate = ProcurementOpt.Day("2026-06-01"),
            CostCenterId = ProcurementOpt.G(costCenter),
            ProjectId = ProcurementOpt.G(project),
        };

        var draft = ContractCallOffPlanner.Plan(contract, Lines(line), input, Today);

        Assert.Equal((TestDays.Of("2026-06-01"), costCenter, project, "Call-off of agreement C-1"), (draft.OrderDate, draft.CostCenterId, draft.ProjectId, draft.Notes));
    }

    [Fact]
    public void Plan_RefusesAnAgreementThatIsNotActive()
    {
        var contract = Contract(status: SupplierContractStatuses.Draft);
        var line = Line(contract, "Bolts", 10m);

        var error = Assert.Throws<RequestValidationException>(() => ContractCallOffPlanner.Plan(contract, Lines(line), Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 1m, null)]), Today));

        Assert.Equal(["The agreement is draft: no call-off can be ordered."], error.Errors["supplier_contract_id"]);
    }

    [Fact]
    public void Plan_RefusesAnOrderDateOutsideTheAgreement()
    {
        var contract = Contract();
        var line = Line(contract, "Bolts", 10m);
        var input = Input("2027-02-01", items: [new ContractCallOffLineInput(line.Id, 1m, null)]) with { OrderDate = ProcurementOpt.Day("2027-01-05") };

        var error = Assert.Throws<RequestValidationException>(() => ContractCallOffPlanner.Plan(contract, Lines(line), input, Today));

        Assert.Equal(["The order date is outside the validity of the agreement."], error.Errors["supplier_contract_id"]);
    }

    [Fact]
    public void Plan_RefusesALineOfAnotherAgreement()
    {
        var contract = Contract();
        var line = Line(contract, "Bolts", 10m);
        var input = Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 1m, null), new ContractCallOffLineInput(Guid.NewGuid(), 1m, null)]);

        var error = Assert.Throws<RequestValidationException>(() => ContractCallOffPlanner.Plan(contract, Lines(line), input, Today));

        Assert.Equal(["The agreement line does not belong to the agreement of the order."], error.Errors["lines.1.supplier_contract_line_id"]);
    }

    [Fact]
    public void Plan_RefusesAPriceThatIsNotValidOnTheOrderDate()
    {
        var contract = Contract();
        var line = Line(contract, "Bolts", 10m, validFrom: "2026-12-15");

        var error = Assert.Throws<RequestValidationException>(() => ContractCallOffPlanner.Plan(contract, Lines(line), Input("2026-12-20", items: [new ContractCallOffLineInput(line.Id, 1m, null)]), Today));

        Assert.Equal(["The agreed price of line 1 is not valid on the order date."], error.Errors["lines.0.supplier_contract_line_id"]);
    }

    [Fact]
    public void Plan_RefusesMoreThanTheRemainingCommittedQuantity()
    {
        var contract = Contract();
        var line = Line(contract, "Bolts", 10m);
        line.SetCommittedQuantity(10m);
        line.Release(4m);

        var error = Assert.Throws<RequestValidationException>(() => ContractCallOffPlanner.Plan(contract, Lines(line), Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 7m, null)]), Today));
        var exact = ContractCallOffPlanner.Plan(contract, Lines(line), Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 6m, null)]), Today);

        Assert.Equal(["Line 1 exceeds the remaining quantity of the agreement (6.0000)."], error.Errors["lines.0.supplier_contract_line_id"]);
        Assert.Equal(60m, exact.NetAmount);
    }

    [Fact]
    public void Plan_CountsTheEarlierLinesOfTheSameRequestAgainstTheRemainingQuantity()
    {
        var contract = Contract();
        var line = Line(contract, "Bolts", 10m, configure: l => l.SetCommittedQuantity(10m));
        var input = Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 6m, null), new ContractCallOffLineInput(line.Id, 6m, null)]);

        var error = Assert.Throws<RequestValidationException>(() => ContractCallOffPlanner.Plan(contract, Lines(line), input, Today));

        Assert.Equal(["Line 2 exceeds the remaining quantity of the agreement (4.0000)."], error.Errors["lines.1.supplier_contract_line_id"]);
    }

    [Fact]
    public void Plan_AnUnlimitedLineAcceptsAnyQuantity()
    {
        var contract = Contract();
        var line = Line(contract, "Bolts", 1m);

        var draft = ContractCallOffPlanner.Plan(contract, Lines(line), Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 1_000_000m, null)]), Today);

        Assert.Equal(1_000_000m, draft.NetAmount);
    }

    [Fact]
    public void Plan_RefusesAnOrderAboveTheCeiling()
    {
        var contract = Contract(total: 100m, consumed: 50m);
        var line = Line(contract, "Bolts", 10m);

        var error = Assert.Throws<RequestValidationException>(() => ContractCallOffPlanner.Plan(contract, Lines(line), Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 6m, null)]), Today));
        var exact = ContractCallOffPlanner.Plan(contract, Lines(line), Input("2026-12-15", items: [new ContractCallOffLineInput(line.Id, 5m, null)]), Today);

        Assert.Equal(["The order exceeds the remaining amount of the framework agreement."], error.Errors["supplier_contract_id"]);
        Assert.Equal(50m, exact.NetAmount);
    }

    [Fact]
    public void Plan_RejectsMissingArguments()
    {
        var contract = Contract();
        var input = Input("2026-12-15", items: []);

        Assert.Throws<ArgumentNullException>(() => ContractCallOffPlanner.Plan(null!, Lines(), input, Today));
        Assert.Throws<ArgumentNullException>(() => ContractCallOffPlanner.Plan(contract, null!, input, Today));
        Assert.Throws<ArgumentNullException>(() => ContractCallOffPlanner.Plan(contract, Lines(), null!, Today));
    }

    private static Dictionary<Guid, SupplierContractLine> Lines(params SupplierContractLine[] items) => items.ToDictionary(l => l.Id);

    private static ContractCallOffInput Input(string delivery, string? notes = null, ContractCallOffLineInput[]? items = null) => new()
    {
        ExpectedDeliveryDate = ProcurementOpt.Day(delivery),
        Notes = Opt.S(notes),
        Lines = new Optional<IReadOnlyList<ContractCallOffLineInput>?>(items ?? []),
    };

    private static SupplierContract Contract(string status = SupplierContractStatuses.Active, decimal total = 0m, decimal consumed = 0m)
    {
        var contract = new SupplierContract(Guid.NewGuid(), "C-1", "Blanket", SupplierContractTypes.Blanket, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));
        contract.SetAmounts(total, consumed, null);
        contract.ChangeStatus(status);
        return contract;
    }

    private static SupplierContractLine Line(SupplierContract contract, string description, decimal price, string validFrom = "2026-01-01", Action<SupplierContractLine>? configure = null)
    {
        var line = new SupplierContractLine(contract.Id, description, price, TestDays.Of(validFrom));
        configure?.Invoke(line);
        return line;
    }
}
