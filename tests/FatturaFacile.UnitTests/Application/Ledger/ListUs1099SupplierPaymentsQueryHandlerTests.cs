// <copyright file="ListUs1099SupplierPaymentsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListUs1099SupplierPaymentsQueryHandlerTests
{
    private readonly Us1099Harness _harness = new();

    [Fact]
    public async Task Handle_ListsThePaymentsNotReportedYetLatestFirstWithTheInvoiceNumber()
    {
        _harness.GrantAccounting();
        var older = _harness.AddSupplierPayment(_harness.AddInvoice("FT-1"), "2026-01-01");
        var newer = _harness.AddSupplierPayment(_harness.AddInvoice("FT-2"), "2026-05-01");
        var reported = _harness.AddSupplierPayment(paidAt: "2026-03-01");
        _ = _harness.AddPayment(_harness.AddRecipient(), supplierPaymentId: reported.Id);
        _ = _harness.AddSupplierPayment(paidAt: "2026-04-01", type: SupplierPayment.BankFeeType);

        var rows = await Handler().Handle(new ListUs1099SupplierPaymentsQuery(), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], rows.Select(r => r.Id));
        Assert.Equal(["FT-2", "FT-1"], rows.Select(r => r.InvoiceNumber));
        Assert.Equal(("2026-05-01", "250.00", "USD", "REF-1"), (rows[0].PaidAt, rows[0].Amount, rows[0].Currency, rows[0].Reference));
    }

    [Fact]
    public async Task Handle_FiltersByTheYear()
    {
        _harness.GrantAccounting();
        _ = _harness.AddSupplierPayment(paidAt: "2025-12-31");
        var inside = _harness.AddSupplierPayment(paidAt: "2026-12-31");
        _ = _harness.AddSupplierPayment(paidAt: "2027-01-01");

        var rows = await Handler().Handle(new ListUs1099SupplierPaymentsQuery(2026), CancellationToken.None);

        Assert.Equal(inside.Id, Assert.Single(rows).Id);
    }

    [Fact]
    public async Task Handle_LeavesTheInvoiceNumberNullWhenTheInvoiceIsGone()
    {
        _harness.GrantAccounting();
        var invoice = _harness.AddInvoice();
        _ = _harness.AddSupplierPayment(invoice);
        _ = _harness.Invoices.Items.Remove(invoice);

        var rows = await Handler().Handle(new ListUs1099SupplierPaymentsQuery(), CancellationToken.None);

        Assert.Null(Assert.Single(rows).InvoiceNumber);
    }

    [Fact]
    public async Task Handle_ReturnsAtMost500Payments()
    {
        _harness.GrantAccounting();
        var invoice = _harness.AddInvoice();
        for (var i = 0; i < ListUs1099SupplierPaymentsQueryHandler.Limit + 5; i++)
        {
            _ = _harness.AddSupplierPayment(invoice);
        }

        var rows = await Handler().Handle(new ListUs1099SupplierPaymentsQuery(), CancellationToken.None);

        Assert.Equal(ListUs1099SupplierPaymentsQueryHandler.Limit, rows.Count);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _harness.GrantReadOnly();

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ListUs1099SupplierPaymentsQuery(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ListUs1099SupplierPaymentsQueryHandler Handler() => new(_harness.Access, _harness.SupplierPayments, _harness.Payments, _harness.Invoices);
}
