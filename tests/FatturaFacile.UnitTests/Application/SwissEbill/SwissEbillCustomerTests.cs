// <copyright file="SwissEbillCustomerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Customers;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissEbill;

/// <summary>
/// Verifying and linking customers against the participant directory.
/// </summary>
public sealed class SwissEbillCustomerTests
{
    private static readonly ParticipantRecord Record = new("41370434311038803", EbillParticipantStatuses.Enrolled, EbillChannelTypes.B2bEnterprise, "Debtor");

    [Fact]
    public async Task Sync_RecordsTheAnswerOrTheMiss()
    {
        var flow = new SwissEbillFlow();
        Answers(flow, Record);
        var handler = new SyncEbillCustomerCommandHandler(flow.Customers);

        var found = await handler.Handle(new SyncEbillCustomerCommand(flow.Contact.Id, ForceRefresh: true), default);
        Answers(flow, record: null);
        var missed = await handler.Handle(new SyncEbillCustomerCommand(flow.Contact.Id, ForceRefresh: true), default);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new SyncEbillCustomerCommand(Guid.CreateVersion7(), ForceRefresh: false), default));

        Assert.Equal((Record, EbillParticipantStatuses.Enrolled), (found.Participant, found.Customer.EbillStatus));
        Assert.Null(missed.Participant);
        Assert.Equal(EbillParticipantStatuses.NotEnrolled, missed.Customer.EbillStatus);
        Assert.Null(missed.Customer.EbillRecipientId);
    }

    [Fact]
    public async Task SyncAndLink_MapAGatewayFailureAndAnUnknownParticipant()
    {
        var flow = new SwissEbillFlow();
        var link = new LinkEbillCustomerCommandHandler(flow.Customers, flow.Eb.Directory);
        Answers(flow, record: null);
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(
            () => link.Handle(new LinkEbillCustomerCommand(flow.Contact.Id, SwissEbillFlow.Recipient), default));
        Fails(flow);
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(
            () => link.Handle(new LinkEbillCustomerCommand(flow.Contact.Id, SwissEbillFlow.Recipient), default));
        _ = await Assert.ThrowsAsync<UpstreamFailureException>(
            () => new SyncEbillCustomerCommandHandler(flow.Customers).Handle(new SyncEbillCustomerCommand(flow.Contact.Id, ForceRefresh: true), default));
        Answers(flow, Record);
        var linked = await link.Handle(new LinkEbillCustomerCommand(flow.Contact.Id, Record.ParticipantId), default);

        Assert.Equal(EbillErrors.ParticipantNotFound, unknown.Code);
        Assert.Equal(Record.ParticipantId, linked.Customer.EbillRecipientId);
    }

    [Fact]
    public async Task BulkVerify_ChecksTheNamedOrAllCustomersAndSkipsSuppliers()
    {
        var flow = new SwissEbillFlow();
        var supplier = new Contact(ContactTypes.Supplier, "CH");
        supplier.SetChannels("s.ebill@x.ch", phone: null);
        flow.Contacts.Items.Add(supplier);
        Answers(flow, Record);
        var handler = Bulk(flow);

        var all = await handler.Handle(new BulkVerifyEbillCustomersCommand([], ForceRefresh: true), default);
        var named = await handler.Handle(new BulkVerifyEbillCustomersCommand([flow.Contact.Id], ForceRefresh: false), default);
        Fails(flow);
        var failing = await handler.Handle(new BulkVerifyEbillCustomersCommand([flow.Contact.Id], ForceRefresh: true), default);

        Assert.Equal((0, true), (all.QueuedCustomers, all.AllCustomers));
        Assert.Equal((1, false), (named.QueuedCustomers, named.AllCustomers));
        Assert.Equal(1, failing.QueuedCustomers);
        Assert.Null(supplier.EbillRecipientId);
    }

    [Fact]
    public async Task BulkVerify_RefusesUnknownCustomersAndADisabledCompany()
    {
        var flow = new SwissEbillFlow();
        var handler = Bulk(flow);

        var unknown = await Assert.ThrowsAsync<RequestValidationException>(
            () => handler.Handle(new BulkVerifyEbillCustomersCommand([flow.Contact.Id, Guid.Empty], ForceRefresh: false), default));
        flow.Eb.Settings.Items.Clear();
        var disabled = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => handler.Handle(new BulkVerifyEbillCustomersCommand([], ForceRefresh: false), default));

        Assert.Equal("customer_ids.1", Assert.Single(unknown.Errors).Key);
        Assert.Equal(EbillErrors.EbillDisabled, disabled.Code);
    }

    [Fact]
    public void Commands_AreValidated()
    {
        var link = new LinkEbillCustomerCommandValidator();
        var bulk = new BulkVerifyEbillCustomersCommandValidator();

        Assert.False(link.Validate(new LinkEbillCustomerCommand(Guid.Empty, ParticipantId: null)).IsValid);
        Assert.False(link.Validate(new LinkEbillCustomerCommand(Guid.Empty, new string('1', 65))).IsValid);
        Assert.True(link.Validate(new LinkEbillCustomerCommand(Guid.Empty, "1")).IsValid);
        Assert.False(bulk.Validate(new BulkVerifyEbillCustomersCommand(new Guid[5001], ForceRefresh: false)).IsValid);
    }

    private static BulkVerifyEbillCustomersCommandHandler Bulk(SwissEbillFlow flow) => new(flow.Eb.Store, flow.Contacts, flow.Customers);

    private static void Answers(SwissEbillFlow flow, ParticipantRecord? record) =>
        _ = flow.Eb.Gateway
            .Setup(g => g.LookupParticipantAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<ParticipantLookupCriteria>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(record);

    private static void Fails(SwissEbillFlow flow) =>
        _ = flow.Eb.Gateway
            .Setup(g => g.LookupParticipantAsync(It.IsAny<EbillGatewayTarget>(), It.IsAny<ParticipantLookupCriteria>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new EbillGatewayException("down", 500, gatewayCode: null));
}
