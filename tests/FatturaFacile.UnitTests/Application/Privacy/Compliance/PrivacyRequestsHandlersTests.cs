// <copyright file="PrivacyRequestsHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Privacy.Compliance.Requests;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

public sealed class PrivacyRequestsHandlersTests
{
    private static readonly DateTime Now = CrmFixtures.Now;

    private readonly Mock<IDateTimeProvider> clock = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<ICurrentUserService> currentUser = new();
    private readonly Mock<ITenantProvider> tenantProvider = new();
    private readonly Tenant tenant = new("Acme", "Acme SA", "CH");
    private readonly InMemoryRepository<Contact> contacts = new();
    private readonly InMemoryRepository<ContactAddress> addresses = new();
    private readonly InMemoryRepository<ContactPerson> persons = new();
    private readonly InMemoryRepository<Invoice> invoices = new();
    private readonly InMemoryRepository<PrivacyDataSubjectRequest> requests = new();
    private readonly InMemoryRepository<PrivacyDsrEvent> events = new();
    private readonly InMemoryRepository<PrivacySensitiveAccessLog> logs = new();
    private readonly PrivacyRequestOperator requestOperator;
    private readonly PrivacyRequestEvents requestEvents;
    private readonly PrivacyRequestAssembler assembler;
    private readonly PrivacyErasureService erasure;
    private readonly PrivacyDossierBuilder dossiers;
    private readonly SensitiveAccessLogger logger;

    public PrivacyRequestsHandlersTests()
    {
        clock.SetupGet(c => c.UtcNow).Returns(Now);
        currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        tenantProvider.SetupGet(t => t.TenantId).Returns(tenant.Id);
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<PrivacyComplianceMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        requestEvents = new PrivacyRequestEvents(events);
        assembler = new PrivacyRequestAssembler(mapper, clock.Object, events);
        requestOperator = new PrivacyRequestOperator(requests, requestEvents, unitOfWork.Object, assembler, clock.Object, currentUser.Object);
        var linked = new ContactLinkedRecordCounter(new InMemoryRepository<Quote>(), new InMemoryRepository<SalesOrder>(), new InMemoryRepository<DeliveryNote>(), invoices, new InMemoryRepository<SalesReturn>());
        erasure = new PrivacyErasureService(contacts, addresses, persons, invoices, linked, new SurveyPrivacyEraser(new InMemoryRepository<SurveyResponse>(), Mock.Of<ISurveyVoiceStore>()));
        dossiers = new PrivacyDossierBuilder(contacts, addresses, invoices, clock.Object);
        logger = new SensitiveAccessLogger(logs, clock.Object, currentUser.Object);
    }

    [Fact]
    public async Task Register_CreatesARequestWithTheTenantDeadline()
    {
        var contact = AddContact();
        var tenants = new InMemoryRepository<Tenant>(tenant);
        tenant.SetPrivacyDeadlineDays(20);
        var handler = new RegisterPrivacyRequestCommandHandler(requests, tenants, tenantProvider.Object, new PrivacySubjectResolver(contacts), requestEvents, unitOfWork.Object, assembler, clock.Object, currentUser.Object);

        var dto = await handler.Handle(new RegisterPrivacyRequestCommand("access", "GDPR", "contact", contact.Id, "ref", "note"), CancellationToken.None);

        Assert.Equal(Now.AddDays(20), dto.DeadlineAt);
        Assert.Single(events.Items);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Register_FailsForUnknownSubjectsAndMissingTenant()
    {
        var contact = AddContact();
        var resolver = new PrivacySubjectResolver(contacts);
        var handler = new RegisterPrivacyRequestCommandHandler(requests, new InMemoryRepository<Tenant>(), tenantProvider.Object, resolver, requestEvents, unitOfWork.Object, assembler, clock.Object, currentUser.Object);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RegisterPrivacyRequestCommand("access", null, "contact", Guid.NewGuid(), null, null), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RegisterPrivacyRequestCommand("access", null, "employee", contact.Id, null, null), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new RegisterPrivacyRequestCommand("access", null, "contact", contact.Id, null, null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => resolver.EnsureExistsAsync(null!, Guid.Empty, CancellationToken.None));
    }

    [Fact]
    public async Task Workflow_VerifyStartExtendRejectAndFailures()
    {
        var request = AddRequest(PrivacyRequestTypes.Access);

        var verified = await new VerifyPrivacyRequestIdentityCommandHandler(requestOperator).Handle(new VerifyPrivacyRequestIdentityCommand(request.Id, "passport", "ok"), CancellationToken.None);
        var started = await new StartPrivacyRequestCommandHandler(requestOperator).Handle(new StartPrivacyRequestCommand(request.Id), CancellationToken.None);
        var extended = await new ExtendPrivacyRequestCommandHandler(requestOperator).Handle(new ExtendPrivacyRequestCommand(request.Id, 10, "complex"), CancellationToken.None);
        var rejected = await new RejectPrivacyRequestCommandHandler(requestOperator).Handle(new RejectPrivacyRequestCommand(request.Id, "unfounded"), CancellationToken.None);

        Assert.Equal(PrivacyRequestStatuses.IdentityVerified, verified.Status);
        Assert.Equal(PrivacyRequestStatuses.InProgress, started.Status);
        Assert.NotNull(extended.ExtendedUntil);
        Assert.Equal(PrivacyRequestStatuses.Rejected, rejected.Status);
        Assert.True(rejected.Events!.Count >= 4);
        await Assert.ThrowsAsync<RequestValidationException>(() => new StartPrivacyRequestCommandHandler(requestOperator).Handle(new StartPrivacyRequestCommand(request.Id), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new StartPrivacyRequestCommandHandler(requestOperator).Handle(new StartPrivacyRequestCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => requestOperator.ApplyAsync(request.Id, "x", null, null!, CancellationToken.None));
    }

    [Fact]
    public async Task Complete_AccessRequiresTheExportFirst()
    {
        var request = AddRequest(PrivacyRequestTypes.Access, PrivacyRequestStatuses.InProgress);
        var handler = CompleteHandler();

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new CompletePrivacyRequestCommand(request.Id, null), CancellationToken.None));

        await requestEvents.RecordAsync(request, PrivacyRequestEvents.Exported, null, null, null, null, CancellationToken.None);
        var done = await handler.Handle(new CompletePrivacyRequestCommand(request.Id, "sent"), CancellationToken.None);

        Assert.Equal(PrivacyRequestStatuses.Completed, done.Status);
    }

    [Fact]
    public async Task Complete_CoversEveryRequestTypeRule()
    {
        var handler = CompleteHandler();
        var restriction = AddRequest(PrivacyRequestTypes.Restriction, PrivacyRequestStatuses.InProgress);
        var objection = AddRequest(PrivacyRequestTypes.Objection, PrivacyRequestStatuses.InProgress);
        var rectification = AddRequest(PrivacyRequestTypes.Rectification, PrivacyRequestStatuses.InProgress);
        var received = AddRequest(PrivacyRequestTypes.Rectification);

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new CompletePrivacyRequestCommand(restriction.Id, "x"), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new CompletePrivacyRequestCommand(objection.Id, " "), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new CompletePrivacyRequestCommand(rectification.Id, null), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new CompletePrivacyRequestCommand(received.Id, "x"), CancellationToken.None));
        Assert.Equal(PrivacyRequestStatuses.Completed, (await handler.Handle(new CompletePrivacyRequestCommand(objection.Id, "assessed"), CancellationToken.None)).Status);
        Assert.Equal(PrivacyRequestStatuses.Completed, (await handler.Handle(new CompletePrivacyRequestCommand(rectification.Id, "fixed"), CancellationToken.None)).Status);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Complete_ErasureRunsTheErasureService()
    {
        var contact = AddContact();
        var request = AddRequest(PrivacyRequestTypes.Erasure, PrivacyRequestStatuses.InProgress, contact.Id);

        var done = await CompleteHandler().Handle(new CompletePrivacyRequestCommand(request.Id, "erased"), CancellationToken.None);

        Assert.Equal(PrivacyRequestStatuses.Completed, done.Status);
        Assert.Contains("redacted.invalid", contact.Email, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExecuteErasure_WipesAnUnlinkedContactCompletely()
    {
        var contact = AddContact();
        var address = CrmFixtures.Address(contact.Id);
        addresses.Items.Add(address);
        var person = CrmFixtures.Person(contact.Id, "Doe");
        persons.Items.Add(person);
        var request = AddRequest(PrivacyRequestTypes.Erasure, PrivacyRequestStatuses.Received, contact.Id);
        var handler = ErasureHandler();

        var dto = await handler.Handle(new ExecutePrivacyErasureCommand(request.Id, "10.0.0.1"), CancellationToken.None);

        Assert.Equal(PrivacyRequestStatuses.Completed, dto.Status);
        Assert.Equal(PersonalDataAnonymizer.Redacted, address.Street);
        Assert.Equal(PersonalDataAnonymizer.Redacted, person.LastName);
        Assert.Equal(PersonalDataAnonymizer.RedactedContact, contact.CompanyName);
        Assert.Single(logs.Items);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ExecuteErasure_KeepsTheIdentityUnderTheStatutoryHold()
    {
        var contact = AddContact();
        invoices.Items.Add(new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, DateOnly.FromDateTime(Now.AddYears(-1)), "CHF"));
        var request = AddRequest(PrivacyRequestTypes.Erasure, PrivacyRequestStatuses.Received, contact.Id);

        var dto = await ErasureHandler().Handle(new ExecutePrivacyErasureCommand(request.Id, null), CancellationToken.None);

        Assert.Equal(PrivacyRequestStatuses.PartiallyCompletedLegalHold, dto.Status);
        Assert.Equal("Acme Test", contact.CompanyName);
        Assert.Null(contact.Iban);
    }

    [Fact]
    public async Task ExecuteErasure_RejectsOtherTypesAndMissingSubjects()
    {
        var access = AddRequest(PrivacyRequestTypes.Access);
        var orphan = AddRequest(PrivacyRequestTypes.Erasure, PrivacyRequestStatuses.Received, Guid.NewGuid());
        var handler = ErasureHandler();

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ExecutePrivacyErasureCommand(access.Id, null), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ExecutePrivacyErasureCommand(orphan.Id, null), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ExecutePrivacyErasureCommand(Guid.NewGuid(), null), CancellationToken.None));
    }

    [Fact]
    public async Task Export_ProducesAZipOnlyForInProgressAccessRequests()
    {
        var contact = AddContact();
        invoices.Items.Add(new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, DateOnly.FromDateTime(Now), "CHF"));
        var request = AddRequest(PrivacyRequestTypes.Portability, PrivacyRequestStatuses.InProgress, contact.Id);
        var erasureRequest = AddRequest(PrivacyRequestTypes.Erasure, PrivacyRequestStatuses.InProgress, contact.Id);
        var early = AddRequest(PrivacyRequestTypes.Access, PrivacyRequestStatuses.Received, contact.Id);
        var handler = new ExportPrivacyRequestCommandHandler(requestOperator, dossiers, requestEvents, logger, unitOfWork.Object, currentUser.Object);

        var file = await handler.Handle(new ExportPrivacyRequestCommand(request.Id, "10.0.0.1"), CancellationToken.None);

        Assert.Equal("application/zip", file.ContentType);
        Assert.True(file.Content.Length > 0);
        Assert.Equal(2, logs.Items.Count);
        Assert.True(await requestEvents.WasExportedAsync(request.Id, CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ExportPrivacyRequestCommand(erasureRequest.Id, null), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new ExportPrivacyRequestCommand(early.Id, null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Dossier_IsBuiltForContactsOnly()
    {
        var contact = AddContact();
        addresses.Items.Add(CrmFixtures.Address(contact.Id));
        invoices.Items.Add(new Invoice(contact.Id, "INV-1", InvoiceTypes.Standard, DateOnly.FromDateTime(Now), "CHF"));
        var handler = new ExportSubjectDossierCommandHandler(dossiers, logger, unitOfWork.Object);

        var dossier = await handler.Handle(new ExportSubjectDossierCommand("contact", contact.Id, "10.0.0.1"), CancellationToken.None);

        Assert.Equal(contact.Id, dossier.SubjectId);
        Assert.Single(dossier.PersonalData.Addresses);
        Assert.Single(dossier.CommercialRecords.Invoices);
        Assert.Equal(2, logs.Items.Count);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ExportSubjectDossierCommand("employee", contact.Id, null), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ExportSubjectDossierCommand("contact", Guid.NewGuid(), null), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => dossiers.BuildAsync("lead", contact.Id, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => dossiers.BuildAsync(null!, contact.Id, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListAndGet_FilterByStatusAndOverdue()
    {
        var open = AddRequest(PrivacyRequestTypes.Access);
        var late = new PrivacyDataSubjectRequest(PrivacyRequestTypes.Access, PrivacySubjectTypes.Contact, Guid.NewGuid(), Now.AddDays(-1));
        late.Register(null, 30, null, null, null);
        requests.Items.Add(late);
        var list = new ListPrivacyRequestsQueryHandler(requests, assembler, clock.Object);
        var get = new GetPrivacyRequestQueryHandler(requestOperator, assembler);

        var all = await list.Handle(new ListPrivacyRequestsQuery(null, Overdue: false), CancellationToken.None);
        var overdue = await list.Handle(new ListPrivacyRequestsQuery(string.Empty, Overdue: true), CancellationToken.None);
        var received = await list.Handle(new ListPrivacyRequestsQuery(PrivacyRequestStatuses.Received, Overdue: false), CancellationToken.None);
        var none = await list.Handle(new ListPrivacyRequestsQuery(PrivacyRequestStatuses.Completed, Overdue: false), CancellationToken.None);
        var single = await get.Handle(new GetPrivacyRequestQuery(open.Id), CancellationToken.None);

        Assert.Equal(2, all.Count);
        Assert.Single(overdue);
        Assert.Equal(2, received.Count);
        Assert.Empty(none);
        Assert.Equal(open.Id, single.Id);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => get.Handle(new GetPrivacyRequestQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => list.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => get.Handle(null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => assembler.ToDto(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => assembler.ToDetailAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => requestEvents.RecordAsync(null!, "x", null, null, null, null, CancellationToken.None));
    }

    private CompletePrivacyRequestCommandHandler CompleteHandler() =>
        new(requestOperator, requests, requestEvents, erasure, unitOfWork.Object, assembler, clock.Object, currentUser.Object);

    private ExecutePrivacyErasureCommandHandler ErasureHandler() =>
        new(requestOperator, requests, erasure, requestEvents, logger, unitOfWork.Object, assembler, clock.Object, currentUser.Object);

    private Contact AddContact()
    {
        var contact = CrmFixtures.Contact("Acme Test");
        contact.SetBanking("CH9300762011623852957", null);
        contacts.Items.Add(contact);
        return contact;
    }

    private PrivacyDataSubjectRequest AddRequest(string type, string status = PrivacyRequestStatuses.Received, Guid? subject = null)
    {
        var request = new PrivacyDataSubjectRequest(type, PrivacySubjectTypes.Contact, subject ?? Guid.NewGuid(), Now.AddDays(30));
        request.Register(null, 30, null, null, null);
        if (string.Equals(status, PrivacyRequestStatuses.IdentityVerified, StringComparison.Ordinal) || string.Equals(status, PrivacyRequestStatuses.InProgress, StringComparison.Ordinal))
        {
            request.VerifyIdentity("passport", null, Now);
        }

        if (string.Equals(status, PrivacyRequestStatuses.InProgress, StringComparison.Ordinal))
        {
            request.Start(Now);
        }

        requests.Items.Add(request);
        return request;
    }
}
