// <copyright file="ApproveInvoiceCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class ApproveInvoiceCommandHandlerTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Approve_MovesTheDraftToApprovedAndRecordsWhoApprovedIt()
    {
        var invoice = _invoices.AddInvoice();

        var dto = await _invoices.ApproveHandler().Handle(new ApproveInvoiceCommand(invoice.Id), CancellationToken.None);

        Assert.Equal((invoice.Id, InvoiceStatuses.Approved), (dto.Id, dto.Status));
        Assert.Equal(InvoiceStatuses.Approved, invoice.Status);
        _invoices.Sales.Events.Verify(
            e => e.RecordAsync(
                DocumentTypes.Invoice,
                invoice.Id,
                "approved",
                It.Is<IReadOnlyDictionary<string, object?>?>(p => Equals(p!["approved_by"], _invoices.UserId)),
                It.IsAny<CancellationToken>()),
            Times.Once);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(InvoiceStatuses.Approved)]
    [InlineData(InvoiceStatuses.Posted)]
    public async Task Approve_AnInvoiceThatIsNotADraftIsRefused(string status)
    {
        var invoice = _invoices.AddInvoice(posted: string.Equals(status, InvoiceStatuses.Posted, StringComparison.Ordinal));
        if (string.Equals(status, InvoiceStatuses.Approved, StringComparison.Ordinal))
        {
            invoice.Approve();
        }

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.ApproveHandler().Handle(new ApproveInvoiceCommand(invoice.Id), CancellationToken.None));

        Assert.Equal(ApproveInvoiceCommandHandler.CannotBeApprovedCode, error.Code);
        Assert.Equal(status, error.Parameters["status"]);
        _invoices.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Approve_UnknownInvoice_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _invoices.ApproveHandler().Handle(new ApproveInvoiceCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Approve_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.ApproveHandler().Handle(null!, CancellationToken.None));
}
