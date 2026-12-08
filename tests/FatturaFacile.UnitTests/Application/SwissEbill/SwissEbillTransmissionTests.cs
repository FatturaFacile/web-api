// <copyright file="SwissEbillTransmissionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissEbill;

/// <summary>
/// Sending, retrying, revising, recalling, downloading and reading transmissions.
/// </summary>
public sealed class SwissEbillTransmissionTests
{
    [Fact]
    public async Task Send_StoresDeliversAndRecordsTheTrail()
    {
        var flow = new SwissEbillFlow();

        var result = await SendAsync(flow);

        Assert.Equal(EbillTransmissionStatuses.Transmitted, result.Status);
        var stored = Assert.Single(flow.Transmissions.Items);
        Assert.StartsWith($"inv-{flow.Invoice.Id:D}-", stored.IdempotencyKey, StringComparison.Ordinal);
        Assert.Equal(1, stored.AttemptCount);
        Assert.Equal(["prepared", "queued", "transmitted"], flow.Events.Items.Select(e => e.EventType));
        Assert.Equal(EbillTransmissionStatuses.Transmitted, flow.Invoice.EbillStatus);
        Assert.Equal(stored.Id.ToString("D"), flow.Invoice.EbillTransmissionId);
    }

    [Fact]
    public async Task Send_RefusesADisabledIssuerAnUnknownIssuerAndASecondActiveDelivery()
    {
        var flow = new SwissEbillFlow();
        var unknown = await Assert.ThrowsAsync<RequestValidationException>(() => SendAsync(flow, Guid.CreateVersion7()));
        _ = await SendAsync(flow, flow.Setting.Id);
        var active = await Assert.ThrowsAsync<ConflictException>(() => SendAsync(flow));
        flow.Setting.SetDelivery(enabled: false, autoSend: false, attachCourtesyPdf: false, flow.Setting.DefaultEbinterfaceVersion);
        var disabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SendAsync(flow));

        Assert.True(unknown.Errors.ContainsKey("issuer_id"));
        Assert.Equal(EbillErrors.AlreadyTransmitted, active.Code);
        Assert.Equal(EbillErrors.EbillDisabled, disabled.Code);
    }

    [Fact]
    public async Task Send_LeavesNothingBehindForAnIncompleteInvoice()
    {
        var flow = new SwissEbillFlow();
        flow.Addresses.Items.Clear();

        _ = await Assert.ThrowsAsync<EbillPayloadInvalidException>(() => SendAsync(flow));

        Assert.Empty(flow.Transmissions.Items);
        Assert.Empty(flow.Events.Items);
    }

    [Fact]
    public async Task Send_RecordsAGatewayFailure_AndRetrySucceedsWithTheSameKey()
    {
        var flow = new SwissEbillFlow();
        _ = flow.Eb.Gateway
            .SetupSequence(g => g.SubmitAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<EbillSubmission>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EbillGatewayException("down", 503, gatewayCode: null))
            .ReturnsAsync(new EbillReceipt("TX-2", flow.Eb.Now));

        var failed = await SendAsync(flow);
        var stored = flow.Transmissions.Items.Single();
        var key = stored.IdempotencyKey;
        var failure = (stored.Status, stored.ErrorCode);
        var retried = await RetryAsync(flow, failed.Id);

        Assert.Equal((EbillTransmissionStatuses.FailedTechnical, EbillErrors.GatewayError), failure);
        Assert.Equal(EbillTransmissionStatuses.Transmitted, retried.Status);
        Assert.Equal(key, stored.IdempotencyKey);
        Assert.Null(stored.ErrorCode);
        Assert.Contains(flow.Events.Items, e => string.Equals(e.EventType, "retry_requested", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Delivery_FailsWhenTheSettingsAreGoneOrTheSandboxIsRefused()
    {
        var gone = new SwissEbillFlow();
        var orphan = gone.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        gone.Eb.Settings.Items.Clear();
        await gone.Delivery.DeliverAsync(orphan);

        var refused = new SwissEbillFlow();
        var queued = refused.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        _ = refused.Eb.Resolver.Setup(r => r.For(It.IsAny<string>()))
            .Throws(new BusinessRuleViolationException(EbillErrors.SandboxNotAllowed, "no"));
        await refused.Delivery.DeliverAsync(queued);

        Assert.Equal((EbillTransmissionStatuses.FailedTechnical, EbillErrors.NotConfigured), (orphan.Status, orphan.ErrorCode));
        Assert.Equal((EbillTransmissionStatuses.FailedTechnical, EbillErrors.SandboxNotAllowed), (queued.Status, queued.ErrorCode));
    }

    [Fact]
    public async Task Retry_NeedsATechnicalFailureAndNoOtherActiveDelivery()
    {
        var flow = new SwissEbillFlow();
        var cancelled = flow.AddTransmission(EbillTransmissionStatuses.Cancelled);
        var failed = flow.AddTransmission(EbillTransmissionStatuses.FailedTechnical);
        _ = flow.AddTransmission(EbillTransmissionStatuses.Transmitted);

        var wrong = await Assert.ThrowsAsync<ConflictException>(() => RetryAsync(flow, cancelled.Id));
        var busy = await Assert.ThrowsAsync<ConflictException>(() => RetryAsync(flow, failed.Id));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => RetryAsync(flow, Guid.CreateVersion7()));

        Assert.Equal((EbillErrors.CannotRetry, EbillErrors.AlreadyTransmitted), (wrong.Code, busy.Code));
    }

    [Fact]
    public async Task Revise_SendsANewVersionOfAFinishedDelivery()
    {
        var flow = new SwissEbillFlow();
        var rejected = flow.AddTransmission(EbillTransmissionStatuses.RejectedByDebtor);
        var handler = new ReviseEbillTransmissionCommandHandler(flow.Store, flow.Eb.Store, flow.Transmitter);

        var revised = await handler.Handle(new ReviseEbillTransmissionCommand(rejected.Id), default);

        Assert.Equal(rejected.Id, revised.SupersedesId);
        Assert.Equal(EbillTransmissionStatuses.Transmitted, revised.Status);
    }

    [Fact]
    public async Task Cancel_RecallsAtTheGatewayAndMapsItsRefusals()
    {
        var flow = new SwissEbillFlow();
        var sent = flow.AddTransmission(EbillTransmissionStatuses.Transmitted);
        var other = flow.AddTransmission(EbillTransmissionStatuses.Transmitted, "TX-9");
        _ = flow.Eb.Gateway
            .SetupSequence(g => g.RecallAsync(It.IsAny<EbillGatewayTarget>(), "TX-9", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EbillGatewayException("decided", 409, gatewayCode: null))
            .ThrowsAsync(new EbillGatewayException("broken", 500, gatewayCode: null));

        var cancelled = await CancelAsync(flow, sent.Id);
        var decided = await Assert.ThrowsAsync<ConflictException>(() => CancelAsync(flow, other.Id));
        var broken = await Assert.ThrowsAsync<UpstreamFailureException>(() => CancelAsync(flow, other.Id));
        var twice = await Assert.ThrowsAsync<ConflictException>(() => CancelAsync(flow, sent.Id));

        Assert.Equal(EbillTransmissionStatuses.Cancelled, cancelled.Status);
        flow.Eb.Gateway.Verify(g => g.RecallAsync(It.IsAny<EbillGatewayTarget>(), "TX-1", It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal((EbillErrors.CannotCancel, EbillErrors.GatewayError, EbillErrors.CannotCancel), (decided.Code, broken.Code, twice.Code));
        Assert.Equal(EbillTransmissionStatuses.Transmitted, other.Status);
    }

    [Fact]
    public async Task Cancel_NeedsNoRecallForANeverSubmittedDelivery_ButSettingsForASubmittedOne()
    {
        var flow = new SwissEbillFlow();
        var queued = flow.AddTransmission(EbillTransmissionStatuses.Queued, transaction: null);
        var sent = flow.AddTransmission(EbillTransmissionStatuses.Transmitted);
        flow.Eb.Settings.Items.Clear();

        var cancelled = await CancelAsync(flow, queued.Id);
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => CancelAsync(flow, sent.Id));

        Assert.Equal(EbillTransmissionStatuses.Cancelled, cancelled.Status);
        Assert.Equal(EbillErrors.NotConfigured, error.Code);
    }

    [Fact]
    public async Task Download_ReturnsTheXmlAndAudits()
    {
        var flow = new SwissEbillFlow();
        var sent = flow.AddTransmission(EbillTransmissionStatuses.Transmitted);
        var empty = new EbillTransmission(flow.Invoice.Id, flow.Setting.Id, "k", SwissEbillFlow.BillerId, SwissEbillFlow.Recipient, 1m, "CHF");
        flow.Transmissions.Items.Add(empty);
        var handler = new DownloadEbillPayloadCommandHandler(flow.Store, flow.Lifecycle, flow.Eb.Clock.Object, flow.Eb.UnitOfWork.Object);

        var file = await handler.Handle(new DownloadEbillPayloadCommand(sent.Id), default);
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadEbillPayloadCommand(empty.Id), default));

        Assert.Equal(($"ebill-{sent.Id:D}.xml", "<x/>", "hash"), (file.FileName, file.Xml, file.Sha256));
        Assert.Equal(EbillErrors.PayloadUnavailable, error.Code);
        var entry = Assert.Single(flow.Events.Items);
        Assert.Equal("payload_downloaded", entry.EventType);
        Assert.Equal(flow.UserId, entry.CreatedBy);
    }

    [Fact]
    public async Task Queries_ShowTheTransmissionAndTheInvoice()
    {
        var flow = new SwissEbillFlow();
        var sent = await SendAsync(flow);

        var one = await new GetEbillTransmissionQueryHandler(flow.Store, flow.Events, flow.Invoices, flow.Contacts)
            .Handle(new GetEbillTransmissionQuery(sent.Id), default);
        var invoice = await new GetInvoiceEbillQueryHandler(flow.Loader, flow.Eb.Store, flow.Transmissions, flow.Events)
            .Handle(new GetInvoiceEbillQuery(flow.Invoice.Id), default);

        Assert.Equal(("INV-2026-0001", "Debtor AG"), (one.InvoiceNumber, one.CustomerName));
        Assert.Equal(3, one.Events!.Count);
        Assert.Empty(invoice.Violations);
        Assert.False(invoice.CanSend);
        Assert.Equal(3, Assert.Single(invoice.Transmissions).Events!.Count);
    }

    [Fact]
    public async Task Dashboard_CountsAndAddsUpEveryStage()
    {
        var flow = new SwissEbillFlow();
        foreach (var status in new[]
        {
            EbillTransmissionStatuses.Transmitted,
            EbillTransmissionStatuses.ApprovedByDebtor,
            EbillTransmissionStatuses.RejectedByDebtor,
            EbillTransmissionStatuses.PaidReconciled,
            EbillTransmissionStatuses.FailedTechnical,
        })
        {
            _ = flow.AddTransmission(status);
        }

        var dashboard = await new GetEbillDashboardQueryHandler(flow.Transmissions, new FakeQueryExecutor())
            .Handle(new GetEbillDashboardQuery(new EbillTransmissionFilter()), default);

        Assert.Equal(4, dashboard.TotalTransmitted.Count);
        Assert.Equal(432.4m, dashboard.TotalTransmitted.Amounts["CHF"]);
        Assert.Equal(
            (1, 1, 1, 1, 1),
            (dashboard.AwaitingApproval.Count, dashboard.Approved.Count, dashboard.Rejected.Count, dashboard.Reconciled.Count, dashboard.Failed.Count));
    }

    [Theory]
    [InlineData("delivered", "delivered_to_ebanking", "applied")]
    [InlineData("approved", "approved_by_debtor", "applied")]
    [InlineData("rejected", "rejected_by_debtor", "applied")]
    [InlineData("failed", "failed_technical", "applied")]
    [InlineData("settled", "paid_reconciled", "applied")]
    [InlineData("cancelled", "cancelled", "applied")]
    public async Task Notifications_MoveTheDelivery(string type, string status, string outcome)
    {
        var flow = new SwissEbillFlow();
        var sent = flow.AddTransmission(EbillTransmissionStatuses.Transmitted);
        var notification = new EbillNotification("e1", type, "TX-1", flow.Eb.Now)
        {
            ScheduledPaymentDate = new DateOnly(2026, 4, 1),
            RejectionCode = "AMOUNT_MISMATCH",
            SettlementReference = "R-1",
        };

        var result = await flow.Lifecycle.ApplyAsync(sent, notification, default);
        var again = await flow.Lifecycle.ApplyAsync(sent, notification, default);

        Assert.Equal((outcome, status, EbillTransmissionLifecycle.DuplicateState), (result, sent.Status, again));
    }

    [Fact]
    public async Task Notifications_AreIgnoredOutOfOrderAndRefusedWhenImpossible()
    {
        var flow = new SwissEbillFlow();
        var approved = flow.AddTransmission(EbillTransmissionStatuses.ApprovedByDebtor);
        var draft = flow.AddTransmission(EbillTransmissionStatuses.Draft);

        var late = await flow.Lifecycle.ApplyAsync(approved, new EbillNotification("e", EbillNotificationTypes.Delivered, "TX-1", flow.Eb.Now), default);
        var impossible = await Assert.ThrowsAsync<ConflictException>(
            () => flow.Lifecycle.ApplyAsync(draft, new EbillNotification("f", EbillNotificationTypes.Approved, "TX-1", flow.Eb.Now), default));

        Assert.Equal(EbillTransmissionLifecycle.OutOfOrder, late);
        Assert.Equal(EbillTransmission.InvalidTransition, impossible.Code);
    }

    [Theory]
    [InlineData("ebill_status", "x", null, null, null, null, null)]
    [InlineData("channel_type", null, "x", null, null, null, null)]
    [InlineData("from", null, null, "01.02.2026", null, null, null)]
    [InlineData("customer_id", null, null, null, "x", null, null)]
    [InlineData("page", null, null, null, null, "0", null)]
    [InlineData("per_page", null, null, null, null, null, "101")]
    public void Filter_IsValidated(string field, string? status, string? channel, string? from, string? customer, string? page, string? perPage)
    {
        var filter = new EbillTransmissionFilter { Status = status, ChannelType = channel, From = from, CustomerId = customer, Page = page, PerPage = perPage };

        var result = new EbillTransmissionFilterValidator().Validate(filter);

        Assert.Equal(field, Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public void Filter_ChecksTheDateRangeTheInvoiceAndTheSearch()
    {
        var validator = new EbillTransmissionFilterValidator();

        var valid = validator.Validate(new EbillTransmissionFilter { From = "2026-01-01", To = "2026-01-01", Page = "1", PerPage = "100" });
        var invalid = validator.Validate(new EbillTransmissionFilter { From = "2026-02-01", To = "2026-01-01", InvoiceId = "x", Search = new string('a', 81) });

        Assert.True(valid.IsValid);
        Assert.Equal(["to", "invoice_id", "search"], invalid.Errors.Select(e => e.PropertyName));
    }

    private static Task<EbillTransmissionDto> SendAsync(SwissEbillFlow flow, Guid? issuer = null) =>
        new SendEbillInvoiceCommandHandler(flow.Eb.Settings, flow.Transmitter).Handle(new SendEbillInvoiceCommand(flow.Invoice.Id, issuer), default);

    private static Task<EbillTransmissionDto> RetryAsync(SwissEbillFlow flow, Guid id) =>
        new RetryEbillTransmissionCommandHandler(flow.Store, flow.Lifecycle, flow.Delivery, flow.Eb.UnitOfWork.Object)
            .Handle(new RetryEbillTransmissionCommand(id), default);

    private static Task<EbillTransmissionDto> CancelAsync(SwissEbillFlow flow, Guid id) =>
        new CancelEbillTransmissionCommandHandler(flow.Store, flow.Eb.Store, flow.Eb.Resolver.Object, flow.Eb.Secrets.Object, flow.Lifecycle, flow.Eb.UnitOfWork.Object)
            .Handle(new CancelEbillTransmissionCommand(id), default);
}
