// <copyright file="BillingErrorsAndDtosTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The rule violations and the descriptions of the project billing engine.</summary>
public sealed class BillingErrorsAndDtosTests
{
    /// <summary>Every violation carries a code of the billing engine and a message.</summary>
    [Fact]
    public void EveryViolation_CarriesABillingCode()
    {
        var factories = typeof(BillingErrors).GetMethods(BindingFlags.Public | BindingFlags.Static).ToList();

        Assert.True(factories.Count > 20);
        foreach (var factory in factories)
        {
            var arguments = factory.GetParameters().Select(p => p.ParameterType == typeof(decimal) ? (object)12.5m : "x").ToArray();
            var error = Assert.IsType<DomainException>(factory.Invoke(null, arguments), exactMatch: false);

            // The guard of the project deletion is the one refusal that speaks of the project, not of the billing
            Assert.StartsWith(string.Equals(factory.Name, nameof(BillingErrors.ProjectHasBilling), StringComparison.Ordinal) ? "prj_project_" : "prj_billing_", error.Code, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(error.Message));
        }
    }

    /// <summary>The release amount error carries the retention held with two decimals.</summary>
    [Fact]
    public void RetentionAmountInvalid_CarriesTheBalance()
    {
        var error = BillingErrors.RetentionAmountInvalid(1234.5m);

        Assert.Equal("amount", error.Field);
        Assert.Contains("1234.50", error.Message, StringComparison.Ordinal);
    }

    /// <summary>A contract is described with all its terms.</summary>
    [Fact]
    public void ContractDto_CopiesTheContract()
    {
        var contract = new PrjBillingContract
        {
            ProjectId = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            BillingModel = PrjBillingVocabulary.SalProgress,
            FiscalJurisdiction = "CH",
            CurrencyCode = "CHF",
            ContractTotalValue = 1000m,
            CapAmount = 500m,
            RetentionReleaseDate = new DateOnly(2027, 1, 31),
            Cig = "ABCDE12345",
            Version = 4,
            BillingStatus = PrjBillingVocabulary.ContractActive,
        };

        var dto = BillingContractDto.From(contract);

        Assert.Equal(contract.Id, dto.Id);
        Assert.Equal(contract.ProjectId, dto.ProjectId);
        Assert.Equal("CHF", dto.CurrencyCode);
        Assert.Equal(500m, dto.CapAmount);
        Assert.Equal(new DateOnly(2027, 1, 31), dto.RetentionReleaseDate);
        Assert.Equal("ABCDE12345", dto.Cig);
        Assert.Equal(4, dto.Version);
        Assert.Equal("active", dto.BillingStatus);
    }

    /// <summary>A certificate, an event, a retention movement and an invoice are described.</summary>
    [Fact]
    public void Dtos_CopyTheirSources()
    {
        var sal = new PrjSalCertificate { SalNumber = 3, InvoiceAmount = 90m, IsFinal = true, Status = PrjBillingVocabulary.SalInvoiced, SalesInvoiceId = Guid.NewGuid(), CustomerApprovedBy = "Mr Rossi" };
        var billing = new PrjBillingEvent { EventType = PrjBillingVocabulary.EventSal, BillingAmount = 90m, InvoiceId = sal.SalesInvoiceId, Status = PrjBillingVocabulary.EventInvoiced };
        var entry = new PrjRetentionLedgerEntry { EntryType = PrjBillingVocabulary.RetentionReleased, Amount = 10m, EntryDate = new DateOnly(2026, 5, 1), Reason = "manual", BillingEventId = billing.Id };
        var invoice = new Invoice(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, new DateOnly(2026, 5, 1), "EUR");
        var project = Guid.NewGuid();

        var salDto = SalCertificateDto.From(sal);
        var eventDto = BillingEventDto.From(billing);
        var entryDto = RetentionEntryDto.From(entry);
        var invoiceDto = InvoiceDraftDto.From(invoice, project);

        Assert.Equal(3, salDto.SalNumber);
        Assert.True(salDto.IsFinal);
        Assert.Equal("Mr Rossi", salDto.CustomerApprovedBy);
        Assert.Equal("sal", eventDto.EventType);
        Assert.Equal(sal.SalesInvoiceId, eventDto.InvoiceId);
        Assert.Equal("released", entryDto.EntryType);
        Assert.Equal(billing.Id, entryDto.BillingEventId);
        Assert.Equal("INV-1", invoiceDto.InvoiceNumber);
        Assert.Equal(project, invoiceDto.ProjectId);
        Assert.Equal(invoice.ContactId, invoiceDto.ContactId);
    }

    /// <summary>The preview of a plan carries the lines and the totals.</summary>
    [Fact]
    public void Plan_DescribesThePreview()
    {
        var line = new TimeAndMaterialsLineDto { Kind = "hours", Description = "x", Amount = 100m };
        var plan = new TimeAndMaterialsPlan([new PlanLine(line, [Guid.NewGuid()], [])], 2m, 100m, 0m, 0m, 100m, 5m);

        var preview = plan.ToPreview();

        Assert.Single(preview.Lines);
        Assert.Equal(100m, preview.BillableTotal);
        Assert.Equal(5m, preview.CappedOut);
        Assert.Equal(0m, preview.RetainerCoveredHours);
    }

    /// <summary>A closed or cancelled project is refused, an open one is not.</summary>
    [Fact]
    public void EnsureOpen_RefusesFinalProjects()
    {
        BillingBook.EnsureOpen(new PrjProject { Status = PrjVocabulary.Active });

        Assert.Throws<ConflictException>(() => BillingBook.EnsureOpen(new PrjProject { Status = PrjVocabulary.Closed }));
        Assert.Throws<ConflictException>(() => BillingBook.EnsureOpen(new PrjProject { Status = PrjVocabulary.Cancelled }));
    }

    /// <summary>A contract that is not active or whose model does not allow the billing is refused.</summary>
    [Fact]
    public void EnsureBillable_ChecksTheContract()
    {
        var project = new PrjProject { Status = PrjVocabulary.Active };
        var active = new PrjBillingContract { BillingStatus = PrjBillingVocabulary.ContractActive, BillingModel = PrjBillingVocabulary.SalProgress };

        BillingBook.EnsureBillable(project, active, PrjBillingVocabulary.BillsProgress);

        Assert.Equal("prj_billing_contract_not_billable", Assert.Throws<ConflictException>(() => BillingBook.EnsureBillable(project, new PrjBillingContract(), PrjBillingVocabulary.BillsProgress)).Code);
        Assert.Equal("prj_billing_model_not_allowed", Assert.Throws<ConflictException>(() => BillingBook.EnsureBillable(project, active, PrjBillingVocabulary.BillsMilestones)).Code);
    }
}
