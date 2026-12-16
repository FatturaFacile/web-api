// <copyright file="CreditCollectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.CreditManagement;
using FatturaFacile.Application.CreditManagement.Cases;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Disputes;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.CreditManagement.Promises;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.CreditManagement;

/// <summary>The collection cases, promises to pay and disputes: entities, form rules, errors, mapping and the strategy usage reader.</summary>
public sealed class CreditCollectionTests
{
    [Fact]
    public void Entities_StartWithTheirDefaults()
    {
        var tenant = Guid.NewGuid();
        var collectionCase = new CreditCollectionCase();
        var invoice = new CreditCaseInvoice();
        var action = new CreditCollectionAction();
        var promise = new CreditPromiseToPay();
        var dispute = new CreditDispute();
        collectionCase.AssignTenant(tenant);
        invoice.AssignTenant(tenant);
        action.AssignTenant(tenant);
        promise.AssignTenant(tenant);
        dispute.AssignTenant(tenant);

        Assert.Equal((CreditCaseStatuses.Open, CreditCasePriorities.Normal, 0, "EUR", tenant), (collectionCase.Status, collectionCase.Priority, collectionCase.CurrentStepOrder, collectionCase.Currency, collectionCase.TenantId));
        Assert.False(collectionCase.IsClosed);
        Assert.Equal((string.Empty, 0m, tenant), (invoice.InvoiceNumber, invoice.OutstandingAmount, invoice.TenantId));
        Assert.Equal((CreditActionTypes.Note, 0m, tenant), (action.ActionType, action.FeeAmount, action.TenantId));
        Assert.Equal((CreditPromiseStatuses.Pending, tenant), (promise.Status, promise.TenantId));
        Assert.Equal((CreditDisputeStatuses.Open, "other", tenant), (dispute.Status, dispute.ReasonCode, dispute.TenantId));
    }

    [Fact]
    public void Statuses_AreTheOnesOfTheLaravelModule()
    {
        Assert.Equal(["open", "in_dunning", "promised", "disputed", "escalated", "resolved", "written_off"], CreditCaseStatuses.All);
        Assert.Equal(["resolved", "written_off"], CreditCaseStatuses.Closed);
        Assert.True(CreditCaseStatuses.IsClosed("resolved"));
        Assert.True(CreditCaseStatuses.IsClosed("written_off"));
        Assert.False(CreditCaseStatuses.IsClosed("escalated"));
        Assert.Equal(["low", "normal", "high"], CreditCasePriorities.All);
        Assert.Equal([2, 1, 0, 1], new[] { "low", "normal", "high", "unknown" }.Select(CreditCasePriorities.Rank));
        Assert.Equal(["call", "email", "letter", "visit", "legal", "note"], CreditActionTypes.Manual);
        Assert.Contains(CreditActionTypes.DunningStep, CreditActionTypes.All);
        Assert.Equal(["kept", "broken", "cancelled"], CreditPromiseStatuses.Outcomes);
        Assert.Equal(["pending", "kept", "broken", "cancelled"], CreditPromiseStatuses.All);
        Assert.Equal(["open", "under_review"], CreditDisputeStatuses.Undecided);
        Assert.Equal(["upheld", "rejected"], CreditDisputeStatuses.Outcomes);
        Assert.Equal(["pricing", "quality", "delivery", "duplicate", "other"], CreditDisputeStatuses.ReasonCodes);
    }

    [Fact]
    public void OpenCase_ChecksTheCustomerTheInvoicesAndTheTexts()
    {
        var validator = new CreateCaseCommandValidator();
        var id = Guid.NewGuid().ToString();

        Assert.Equal(["customer_id"], Fields(validator.Validate(new CreateCaseCommand())));
        Assert.Empty(Fields(validator.Validate(Valid())));
        Assert.Empty(Fields(validator.Validate(Valid() with { InvoiceIds = new(null) })));
        Assert.Equal(["invoice_ids"], Fields(validator.Validate(Valid() with { InvoiceIds = new([.. Enumerable.Range(0, 501).Select(_ => Guid.NewGuid().ToString())]) })));
        Assert.Equal(["invoice_ids.1", "invoice_ids.2"], Fields(validator.Validate(Valid() with { InvoiceIds = new([id, id, "x"]) })));
        Assert.Equal(["notes", "priority"], Fields(validator.Validate(Valid() with { Priority = new("urgent"), Notes = new(new string('n', 2001)) })));
        Assert.Empty(Fields(validator.Validate(Valid() with { Priority = new("high"), Notes = new("ok") })));
    }

    [Fact]
    public void ChangeCase_AssignCase_AdvanceCase_CheckOnlyWhatIsSent()
    {
        var change = new UpdateCaseCommandValidator();
        var assign = new AssignCaseCommandValidator();
        var advance = new AdvanceCaseCommandValidator();

        Assert.Empty(Fields(change.Validate(new UpdateCaseCommand())));
        Assert.Equal(["notes", "priority"], Fields(change.Validate(new UpdateCaseCommand { Priority = new("urgent"), Notes = new(new string('n', 2001)) })));
        Assert.Equal(["collector_id"], Fields(assign.Validate(new AssignCaseCommand())));
        Assert.Empty(Fields(assign.Validate(new AssignCaseCommand { CollectorId = new(null) })));
        Assert.Empty(Fields(assign.Validate(new AssignCaseCommand { CollectorId = new(Guid.NewGuid()) })));
        Assert.Empty(Fields(advance.Validate(new AdvanceCaseCommand())));
        Assert.Equal(["outcome"], Fields(advance.Validate(new AdvanceCaseCommand { Outcome = new(new string('o', 2001)) })));
    }

    [Fact]
    public void CaseAction_AndClosing_CheckTheirFields()
    {
        var action = new AddCaseActionCommandValidator();
        var close = new CloseCaseCommandValidator();

        Assert.Equal(["action_type"], Fields(action.Validate(new AddCaseActionCommand())));
        Assert.Equal(["action_type"], Fields(action.Validate(new AddCaseActionCommand { ActionType = new("dunning_step") })));
        Assert.Equal(["channel", "outcome"], Fields(action.Validate(new AddCaseActionCommand { ActionType = new("call"), Channel = new(new string('c', 31)), Outcome = new(new string('o', 2001)) })));
        Assert.Empty(Fields(action.Validate(new AddCaseActionCommand { ActionType = new("note") })));
        Assert.Equal(["outcome"], Fields(close.Validate(new CloseCaseCommand())));
        Assert.Equal(["note", "outcome"], Fields(close.Validate(new CloseCaseCommand { Outcome = new("paid"), Note = new(new string('n', 2001)) })));
        Assert.Empty(Fields(close.Validate(new CloseCaseCommand { Outcome = new("written_off"), Note = new("Gone") })));
    }

    [Fact]
    public void Promise_ChecksItsAmountDayAndOutcome()
    {
        var create = new CreatePromiseCommandValidator();
        var resolve = new ResolvePromiseCommandValidator();
        var day = new DateOnly(2027, 1, 1);

        Assert.Equal(["case_id", "promised_amount", "promised_on"], Fields(create.Validate(new CreatePromiseCommand())));
        Assert.Equal(["notes", "promised_amount"], Fields(create.Validate(new CreatePromiseCommand { CaseId = new(Guid.NewGuid()), PromisedAmount = new(0m), PromisedOn = new(day), Notes = new(new string('n', 2001)) })));
        Assert.Equal(["promised_amount"], Fields(create.Validate(new CreatePromiseCommand { CaseId = new(Guid.NewGuid()), PromisedAmount = new(1_000_000_000_000m), PromisedOn = new(day) })));
        Assert.Empty(Fields(create.Validate(new CreatePromiseCommand { CaseId = new(Guid.NewGuid()), PromisedAmount = new(10m), PromisedOn = new(day) })));
        Assert.Equal(["outcome"], Fields(resolve.Validate(new ResolvePromiseCommand())));
        Assert.Equal(["outcome", "paid_amount"], Fields(resolve.Validate(new ResolvePromiseCommand { Outcome = new("pending"), PaidAmount = new(-1m) })));
        Assert.Empty(Fields(resolve.Validate(new ResolvePromiseCommand { Outcome = new("kept"), PaidAmount = new(0m), ResolvedOn = new(day) })));
    }

    [Fact]
    public void Dispute_ChecksItsAmountReasonAndOutcome()
    {
        var create = new CreateDisputeCommandValidator();
        var resolve = new ResolveDisputeCommandValidator();

        Assert.Equal(["customer_id", "disputed_amount", "reason_code"], Fields(create.Validate(new CreateDisputeCommand())));
        Assert.Equal(["description", "disputed_amount", "reason_code"], Fields(create.Validate(new CreateDisputeCommand { CustomerId = new(Guid.NewGuid()), DisputedAmount = new(0m), ReasonCode = new("rude"), Description = new(new string('d', 2001)) })));
        Assert.Empty(Fields(create.Validate(new CreateDisputeCommand { CustomerId = new(Guid.NewGuid()), DisputedAmount = new(5m), ReasonCode = new("pricing") })));
        Assert.Equal(["outcome"], Fields(resolve.Validate(new ResolveDisputeCommand())));
        Assert.Equal(["credited_amount", "outcome", "resolution_note"], Fields(resolve.Validate(new ResolveDisputeCommand { Outcome = new("open"), CreditedAmount = new(-1m), ResolutionNote = new(new string('n', 2001)) })));
        Assert.Empty(Fields(resolve.Validate(new ResolveDisputeCommand { Outcome = new("rejected") })));
    }

    [Fact]
    public void Lists_CheckTheirFilters()
    {
        var grid = new GridRequest(page: 1, perPage: 10);
        var id = Guid.NewGuid().ToString();

        Assert.Equal(["collector_id", "customer_id", "priority", "status"], Fields(new ListCasesQueryValidator().Validate(new ListCasesQuery(grid, "done", "x", "y", "urgent"))));
        Assert.Empty(Fields(new ListCasesQueryValidator().Validate(new ListCasesQuery(grid, "open", id, id, "high"))));
        Assert.Empty(Fields(new ListCasesQueryValidator().Validate(new ListCasesQuery(grid, null, null, null, null))));
        Assert.Equal(["case_id", "status"], Fields(new ListPromisesQueryValidator().Validate(new ListPromisesQuery(grid, "x", "done"))));
        Assert.Empty(Fields(new ListPromisesQueryValidator().Validate(new ListPromisesQuery(grid, id, "kept"))));
        Assert.Equal(["case_id", "customer_id", "status"], Fields(new ListDisputesQueryValidator().Validate(new ListDisputesQuery(grid, "done", "x", "y"))));
        Assert.Empty(Fields(new ListDisputesQueryValidator().Validate(new ListDisputesQuery(grid, "open", id, id))));
    }

    [Fact]
    public void Errors_CarryTheirCodeFieldAndParameters()
    {
        var stepNotDue = CreditManagementErrors.CaseStepNotDue(30, 12);
        var stillOutstanding = CreditManagementErrors.CaseStillOutstanding("10.00");
        var closed = CreditManagementErrors.CaseClosed("case_id");

        Assert.Equal(("credit_management_case_step_not_due", "status"), (stepNotDue.Code, stepNotDue.Field));
        Assert.Equal("30", stepNotDue.Parameters["days"]);
        Assert.Equal("12", stepNotDue.Parameters["overdue"]);
        Assert.Equal(("credit_management_case_still_outstanding", "outcome"), (stillOutstanding.Code, stillOutstanding.Field));
        Assert.Equal("10.00", stillOutstanding.Parameters["amount"]);
        Assert.Equal(("credit_management_case_closed", "case_id"), (closed.Code, closed.Field));
        Assert.Equal("status", CreditManagementErrors.CaseClosed().Field);
        Assert.Equal("strategy_id", CreditManagementErrors.CaseNoStrategy().Field);
        Assert.Equal("10.00", CreditManagementErrors.PromiseAmountExceeds("10.00").Parameters["outstanding"]);
        Assert.Equal("5.00", CreditManagementErrors.PromisePaidBelow("5.00").Parameters["promised"]);
        Assert.Equal("7.00", CreditManagementErrors.DisputeAmountExceeds("7.00").Parameters["outstanding"]);
        Assert.Equal("3.00", CreditManagementErrors.DisputeCreditExceeds("3.00").Parameters["disputed"]);
        Assert.Equal("collector_id", CreditManagementErrors.CollectorUnknown("collector_id").Field);
        Assert.All(
            [CreditManagementErrors.CaseNotFound(), CreditManagementErrors.PromiseNotFound(), CreditManagementErrors.DisputeNotFound()],
            error => Assert.IsType<EntityNotFoundException>(error));
    }

    [Fact]
    public void EnsureOpen_RefusesAClosedCase()
    {
        var closed = new CreditCollectionCase { Status = CreditCaseStatuses.WrittenOff };

        CollectionCaseEngine.EnsureOpen(new CreditCollectionCase());
        var error = Assert.Throws<FieldRuleViolationException>(() => CollectionCaseEngine.EnsureOpen(closed, "case_id"));

        Assert.Equal(("credit_management_case_closed", "case_id"), (error.Code, error.Field));
        Assert.Throws<ArgumentNullException>(() => CollectionCaseEngine.EnsureOpen(null!));
    }

    [Fact]
    public void MappingProfile_MapsTheCollectionEntities()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreditManagementMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var collectionCase = new CreditCollectionCase { CaseNumber = "CC-2027-0001", CustomerId = Guid.NewGuid(), OutstandingAmount = 12.5m, OpenedOn = new DateOnly(2027, 1, 2) };

        var dto = mapper.Map<CollectionCaseDto>(collectionCase);
        var invoice = mapper.Map<CaseInvoiceDto>(new CreditCaseInvoice { InvoiceNumber = "INV-1", OutstandingAmount = 3m });
        var action = mapper.Map<CaseActionDto>(new CreditCollectionAction { ActionType = "call", FeeAmount = 1m });
        var promise = mapper.Map<PromiseToPayDto>(new CreditPromiseToPay { PromisedAmount = 4m, Status = "kept" });
        var dispute = mapper.Map<DisputeDto>(new CreditDispute { DisputedAmount = 5m, ReasonCode = "pricing" });

        Assert.Equal(("CC-2027-0001", 12.5m, new DateOnly(2027, 1, 2), "open", "normal"), (dto.CaseNumber, dto.OutstandingAmount, dto.OpenedOn, dto.Status, dto.Priority));
        Assert.Null(dto.Invoices);
        Assert.Null(dto.Strategy);
        Assert.Null(dto.Actions);
        Assert.Null(dto.Promises);
        Assert.Null(dto.Disputes);
        Assert.Null(dto.CustomerName);
        Assert.Equal(("INV-1", 3m), (invoice.InvoiceNumber, invoice.OutstandingAmount));
        Assert.Equal(("call", 1m), (action.ActionType, action.FeeAmount));
        Assert.Equal((4m, "kept"), (promise.PromisedAmount, promise.Status));
        Assert.Equal((5m, "pricing", "open", null), (dispute.DisputedAmount, dispute.ReasonCode, dispute.Status, dispute.CustomerName));
    }

    [Fact]
    public void Registration_AddsTheCollectionServices_AndTheReadersReplaceTheStandIns()
    {
        var services = new ServiceCollection();

        var returned = services.AddCreditCollection();
        _ = services.AddCreditDunning();
        _ = services.AddCreditMonitoring();

        Assert.Same(services, returned);
        foreach (var type in new[] { typeof(CollectionReceivables), typeof(CollectionCaseEngine), typeof(CollectorDirectory), typeof(CollectionCasePresenter), typeof(PromiseResolver), typeof(DisputePresenter) })
        {
            Assert.Contains(services, d => d.ServiceType == type);
        }

        Assert.Contains(services, d => d.ServiceType == typeof(IDunningStrategyUsage) && d.ImplementationType == typeof(DunningStrategyUsageReader));
        Assert.Throws<ArgumentNullException>(() => CreditCollectionRegistration.AddCreditCollection(null!));
    }

    [Theory]
    [InlineData(true, CreditCaseStatuses.Open, 0, false)]
    [InlineData(true, CreditCaseStatuses.InDunning, 2, true)]
    [InlineData(false, CreditCaseStatuses.Open, 0, true)]
    [InlineData(false, CreditCaseStatuses.Resolved, 3, false)]
    [InlineData(false, CreditCaseStatuses.WrittenOff, 3, false)]
    public async Task StrategyUsage_CountsOnlyTheOpenCasesOfTheStrategy(bool startedOnly, string status, int step, bool expected)
    {
        var strategy = Guid.NewGuid();
        var rows = new List<CreditCollectionCase>
        {
            new() { StrategyId = strategy, Status = status, CurrentStepOrder = step },
            new() { StrategyId = Guid.NewGuid(), Status = CreditCaseStatuses.InDunning, CurrentStepOrder = 5 },
        };
        var cases = new Mock<IRepository<CreditCollectionCase>>();
        _ = cases
            .Setup(r => r.AnyAsync(It.IsAny<Expression<Func<CreditCollectionCase, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<CreditCollectionCase, bool>> predicate, CancellationToken _) => rows.Any(predicate.Compile()));

        var inUse = await new DunningStrategyUsageReader(cases.Object).HasOpenCasesAsync(strategy, startedOnly, CancellationToken.None);

        Assert.Equal(expected, inUse);
    }

    private static CreateCaseCommand Valid() => new() { CustomerId = new(Guid.NewGuid()) };

    private static List<string> Fields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
