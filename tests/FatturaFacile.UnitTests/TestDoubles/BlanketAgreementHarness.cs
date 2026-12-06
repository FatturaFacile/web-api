// <copyright file="BlanketAgreementHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services every blanket agreement handler test needs, on top of the sales order harness.
/// </summary>
public sealed class BlanketAgreementHarness
{
    private int _sequenceNumber;

    public BlanketAgreementHarness()
    {
        Sales.Sequence
            .Setup(s => s.NextAsync(DocumentTypes.BlanketAgreement, It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .Returns((string _, int year, CancellationToken _) =>
            {
                _sequenceNumber++;
                var label = $"BA-{year.ToString(CultureInfo.InvariantCulture)}-{_sequenceNumber.ToString("D4", CultureInfo.InvariantCulture)}";
                return Task.FromResult(new DocumentNumber(label, _sequenceNumber, year));
            });
        Store = new BlanketAgreementLineStore(Sales.BlanketAgreementLines, Sales.Tenants.Object);
        Registrar = new BlanketAgreementRegistrar(Sales.BlanketAgreements, Store, Sales.Sequence.Object);
        Assembler = new BlanketAgreementAssembler(Store, Sales.Contacts, Sales.Calendar.Object, TestMapper.Create());
    }

    public SalesOrderHarness Sales { get; } = new();

    public InMemoryRepository<BlanketAgreement> Agreements => Sales.BlanketAgreements;

    public InMemoryRepository<BlanketAgreementLine> Lines => Sales.BlanketAgreementLines;

    public BlanketAgreementLineStore Store { get; }

    public BlanketAgreementRegistrar Registrar { get; }

    public BlanketAgreementAssembler Assembler { get; }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder mirrors the fields of the agreement.")]
    public BlanketAgreement AddAgreement(
        string type = BlanketAgreementTypes.QuantityBased,
        string status = BlanketAgreementStatuses.Draft,
        Guid? contact = null,
        DateOnly? validFrom = null,
        DateOnly? validTo = null,
        string number = "BA-2026-0001",
        decimal tolerance = 0m,
        decimal committed = 0m)
    {
        var agreement = new BlanketAgreement(contact ?? Guid.NewGuid(), number, type, validFrom ?? new DateOnly(2026, 1, 1), validTo ?? new DateOnly(2026, 12, 31));
        agreement.SetTerms("EUR", 1m, BlanketPricingLockModes.FixedContractPrice, tolerance, "30 days", null, null);
        agreement.SetCommitted(committed);
        agreement.AssignTenant(Sales.TenantId);
        agreement.StampCreated(SalesFixtures.Now, by: null);
        MoveTo(agreement, status);
        Agreements.Items.Add(agreement);
        return agreement;
    }

#pragma warning disable S107
    public BlanketAgreementLine AddLine(
        BlanketAgreement agreement,
        string description = "Widget",
        int number = 1,
        decimal target = 100m,
        decimal price = 10m,
        decimal discount = 0m,
        decimal taxRate = 22m,
        decimal calledOff = 0m,
        decimal? targetAmount = null)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        var line = new BlanketAgreementLine(agreement.Id, number, description, target, price, taxRate);
        line.AssignTenant(agreement.TenantId);
        line.SetCommitment(discount, targetAmount ?? BlanketAgreementMath.Truncate(target * BlanketAgreementMath.NetUnitPrice(price, discount)));
        if (calledOff > 0m)
        {
            line.AddCalledOff(calledOff, BlanketAgreementMath.Truncate(calledOff * line.NetUnitPrice));
        }

        Lines.Items.Add(line);
        return line;
    }
#pragma warning restore S107

    public SalesOrder AddCallOffOrder(BlanketAgreement agreement, params (BlanketAgreementLine Line, decimal Quantity, decimal Delivered)[] lines)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(lines);
        var order = Sales.AddOrder(contact: agreement.ContactId);
        order.MarkCallOff(agreement.Id, warehouseId: null, requestedDeliveryDate: null);
        var position = 0;
        foreach (var (line, quantity, delivered) in lines)
        {
            var item = Sales.AddItem(order, line.Description, position, quantity, line.UnitPrice, line.TaxRate, delivered);
            item.LinkBlanketLine(line.Id);
            position++;
        }

        return order;
    }

    public SaveBlanketAgreementCommandHandler SaveHandler() => new(Agreements, Store, Registrar, Assembler, Sales.UnitOfWork.Object);

    public ChangeBlanketAgreementStatusCommandHandler StatusHandler() => new(Agreements, Assembler, Sales.Clock.Object, Sales.UnitOfWork.Object);

    public RenewBlanketAgreementCommandHandler RenewHandler() => new(Agreements, Store, Registrar, Assembler, Sales.UnitOfWork.Object);

    public CallOffBlanketAgreementCommandHandler CallOffHandler() =>
        new(Agreements, Lines, Sales.Registrar, Sales.Assembler, Sales.Events.Object, Sales.Calendar.Object, Sales.UnitOfWork.Object);

    public GetBlanketAgreementQueryHandler GetHandler() => new(Agreements, Assembler);

    public ListBlanketAgreementsQueryHandler ListHandler() =>
        new(Agreements, Sales.Contacts, Sales.Calendar.Object, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

    private static void MoveTo(BlanketAgreement agreement, string status)
    {
        switch (status)
        {
            case BlanketAgreementStatuses.Draft:
                break;
            case BlanketAgreementStatuses.Active:
                agreement.MoveTo(BlanketAgreementStatuses.Active, SalesFixtures.Now);
                break;
            case BlanketAgreementStatuses.Suspended:
                agreement.MoveTo(BlanketAgreementStatuses.Active, SalesFixtures.Now);
                agreement.MoveTo(BlanketAgreementStatuses.Suspended, SalesFixtures.Now);
                break;
            case BlanketAgreementStatuses.Exhausted:
                agreement.MoveTo(BlanketAgreementStatuses.Active, SalesFixtures.Now);
                agreement.MarkExhausted();
                break;
            case BlanketAgreementStatuses.Expired:
                agreement.MoveTo(BlanketAgreementStatuses.Active, SalesFixtures.Now);
                _ = agreement.Expire();
                break;
            case BlanketAgreementStatuses.Closed:
                agreement.MoveTo(BlanketAgreementStatuses.Closed, SalesFixtures.Now);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown blanket agreement status.");
        }
    }
}
