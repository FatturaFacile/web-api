// <copyright file="PrivacyRetentionAndRegistersHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Privacy.Compliance.AccessLogs;
using FatturaFacile.Application.Privacy.Compliance.Activities;
using FatturaFacile.Application.Privacy.Compliance.DataMap;
using FatturaFacile.Application.Privacy.Compliance.Retention;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Application.Privacy.Compliance.Subprocessors;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

public sealed class PrivacyRetentionAndRegistersHandlersTests
{
    private static readonly DateTime Now = CrmFixtures.Now;
    private static readonly string[] Categories = ["email"];

    private readonly Mock<IDateTimeProvider> clock = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<ICurrentUserService> currentUser = new();
    private readonly IMapper mapper;
    private readonly InMemoryRepository<PrivacyRetentionPolicy> policies = new();
    private readonly InMemoryRepository<PrivacyRetentionRun> runs = new();
    private readonly InMemoryRepository<ContactPerson> persons = new();
    private readonly PersonalDataTables tables;
    private readonly PrivacyRetentionPolicyWriter writer;
    private readonly PrivacyRetentionRunner runner;

    public PrivacyRetentionAndRegistersHandlersTests()
    {
        clock.SetupGet(c => c.UtcNow).Returns(Now);
        currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        mapper = new MapperConfiguration(cfg => cfg.AddProfile<PrivacyComplianceMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        tables = new PersonalDataTables(new InMemoryRepository<Contact>(), new InMemoryRepository<ContactAddress>(), persons);
        writer = new PrivacyRetentionPolicyWriter(policies);
        runner = new PrivacyRetentionRunner(runs, policies, tables, clock.Object, currentUser.Object);
    }

    [Fact]
    public async Task Save_CreatesThenUpdatesAPolicy()
    {
        var handler = new SavePrivacyRetentionPolicyCommandHandler(writer, unitOfWork.Object, mapper);

        var created = await handler.Handle(new SavePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons, 365, null, "basis"), CancellationToken.None);
        var updated = await handler.Handle(new SavePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons, 400, false, null), CancellationToken.None);

        Assert.True(created.IsActive);
        Assert.Equal(400, updated.RetentionDays);
        Assert.False(updated.IsActive);
        Assert.Single(policies.Items);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Save_RejectsUnknownAndIneligibleEntriesAndBadDays()
    {
        var handler = new SavePrivacyRetentionPolicyCommandHandler(writer, unitOfWork.Object, mapper);

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new SavePrivacyRetentionPolicyCommand("nope", 30, true, null), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new SavePrivacyRetentionPolicyCommand(PersonalDataRegistry.Contacts, 30, true, null), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new SavePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons, 99999, true, null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.SaveAsync(null!, 1, true, null, CancellationToken.None));
    }

    [Fact]
    public async Task Adopt_CreatesFromTheSuggestionOnce()
    {
        var handler = new AdoptPrivacyRetentionSuggestionCommandHandler(writer, policies, unitOfWork.Object, mapper);

        var adopted = await handler.Handle(new AdoptPrivacyRetentionSuggestionCommand(PersonalDataRegistry.ContactPersons, true, null, null), CancellationToken.None);

        Assert.Equal(1095, adopted.RetentionDays);
        Assert.False(adopted.IsActive);
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new AdoptPrivacyRetentionSuggestionCommand(PersonalDataRegistry.ContactPersons, true, null, null), CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new AdoptPrivacyRetentionSuggestionCommand("nope", true, null, null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Adopt_HonoursExplicitDaysAndActivation()
    {
        var handler = new AdoptPrivacyRetentionSuggestionCommandHandler(writer, policies, unitOfWork.Object, mapper);

        var adopted = await handler.Handle(new AdoptPrivacyRetentionSuggestionCommand(PersonalDataRegistry.ContactPersons, true, 30, true), CancellationToken.None);

        Assert.Equal(30, adopted.RetentionDays);
        Assert.True(adopted.IsActive);
    }

    [Fact]
    public async Task Delete_RemovesAPolicyOrFailsWith404()
    {
        _ = await writer.SaveAsync(PersonalDataRegistry.ContactPersons, 30, true, null, CancellationToken.None);
        var handler = new DeletePrivacyRetentionPolicyCommandHandler(policies, unitOfWork.Object);

        _ = await handler.Handle(new DeletePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons), CancellationToken.None);

        Assert.Empty(policies.Items);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeletePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Run_DryRunSamplesWithoutChangingData()
    {
        var old = CrmFixtures.Person(Guid.NewGuid(), "Old", ageDays: 2000);
        var fresh = CrmFixtures.Person(Guid.NewGuid(), "Fresh", ageDays: 10);
        persons.Items.Add(old);
        persons.Items.Add(fresh);
        _ = await writer.SaveAsync(PersonalDataRegistry.ContactPersons, 1095, true, null, CancellationToken.None);
        var handler = new RunPrivacyRetentionCommandHandler(policies, runner, unitOfWork.Object, mapper);

        var result = await handler.Handle(new RunPrivacyRetentionCommand(null, null), CancellationToken.None);

        Assert.Single(result);
        Assert.True(result[0].DryRun);
        Assert.Equal(1, result[0].MatchedCount);
        Assert.Equal(0, result[0].ProcessedCount);
        Assert.Equal("Old", old.LastName);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Run_RealRunAnonymisesPendingPersonsAndStampsThePolicy()
    {
        var old = CrmFixtures.Person(Guid.NewGuid(), "Old", ageDays: 2000);
        persons.Items.Add(old);
        var policy = await writer.SaveAsync(PersonalDataRegistry.ContactPersons, 1095, true, null, CancellationToken.None);
        var handler = new RunPrivacyRetentionCommandHandler(policies, runner, unitOfWork.Object, mapper);

        var result = await handler.Handle(new RunPrivacyRetentionCommand(false, PersonalDataRegistry.ContactPersons), CancellationToken.None);
        var again = await handler.Handle(new RunPrivacyRetentionCommand(false, null), CancellationToken.None);

        Assert.Equal(1, result[0].ProcessedCount);
        Assert.Equal(PersonalDataAnonymizer.Redacted, old.LastName);
        Assert.Equal(Now, policy.LastRunAt);
        Assert.Equal(0, again[0].MatchedCount);
    }

    [Fact]
    public async Task Run_SkipsPoliciesWhoseTableIsNoLongerEligible()
    {
        var stale = new PrivacyRetentionPolicy("legacy_table");
        stale.Configure(30, true, null);
        policies.Items.Add(stale);
        var other = new PrivacyRetentionPolicy("another");
        other.Configure(30, false, null);
        policies.Items.Add(other);
        var handler = new RunPrivacyRetentionCommandHandler(policies, runner, unitOfWork.Object, mapper);

        var result = await handler.Handle(new RunPrivacyRetentionCommand(false, string.Empty), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal(PrivacyRetentionRunStatuses.Skipped, result[0].Status);
        await Assert.ThrowsAsync<ArgumentNullException>(() => runner.RunAsync(null!, true, CancellationToken.None));
    }

    [Fact]
    public async Task Queries_ListPoliciesSuggestionsAndRuns()
    {
        _ = await writer.SaveAsync(PersonalDataRegistry.ContactPersons, 30, true, null, CancellationToken.None);
        var old = new PrivacyRetentionRun("a", true, Now.AddDays(-1));
        var recent = new PrivacyRetentionRun("b", true, Now);
        runs.Items.Add(old);
        runs.Items.Add(recent);

        var list = await new ListPrivacyRetentionPoliciesQueryHandler(policies, mapper).Handle(new ListPrivacyRetentionPoliciesQuery(), CancellationToken.None);
        var withPolicy = await new ListPrivacyRetentionSuggestionsQueryHandler(policies).Handle(new ListPrivacyRetentionSuggestionsQuery(), CancellationToken.None);
        var withoutPolicy = await new ListPrivacyRetentionSuggestionsQueryHandler(new InMemoryRepository<PrivacyRetentionPolicy>()).Handle(new ListPrivacyRetentionSuggestionsQuery(), CancellationToken.None);
        var history = await new ListPrivacyRetentionRunsQueryHandler(runs, mapper).Handle(new ListPrivacyRetentionRunsQuery(), CancellationToken.None);

        Assert.Single(list.Policies);
        Assert.NotEmpty(list.AvailableTables);
        Assert.NotNull(withPolicy[0].CurrentPolicy);
        Assert.Null(withoutPolicy[0].CurrentPolicy);
        Assert.Equal("b", history[0].EntryKey);
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListPrivacyRetentionPoliciesQueryHandler(policies, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListPrivacyRetentionSuggestionsQueryHandler(policies).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListPrivacyRetentionRunsQueryHandler(runs, mapper).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task DataMap_CountsRowsAndOptionallyScans()
    {
        var contacts = new InMemoryRepository<Contact>(CrmFixtures.Contact("A"));
        var addresses = new InMemoryRepository<ContactAddress>();
        var mapTables = new PersonalDataTables(contacts, addresses, persons);
        persons.Items.Add(CrmFixtures.Person(Guid.NewGuid(), "P"));
        var handler = new GetPrivacyDataMapQueryHandler(mapTables, clock.Object);

        var plain = await handler.Handle(new GetPrivacyDataMapQuery(Scan: false), CancellationToken.None);
        var scanned = await handler.Handle(new GetPrivacyDataMapQuery(Scan: true), CancellationToken.None);

        Assert.Equal(1, plain.Tables.First(t => string.Equals(t.Table, PersonalDataRegistry.Contacts, StringComparison.Ordinal)).Rows);
        Assert.Equal(0, plain.Tables.First(t => string.Equals(t.Table, PersonalDataRegistry.ContactAddresses, StringComparison.Ordinal)).Rows);
        Assert.Null(plain.UnregisteredTables);
        Assert.NotNull(scanned.UnregisteredTables);
        Assert.NotEmpty(plain.LinkedRecords);
        Assert.Equal(Now, plain.GeneratedAt);
        Assert.Equal(0, await mapTables.CountRowsAsync("unknown", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ActivitiesAndSubprocessors_CreateAndList()
    {
        var activities = new InMemoryRepository<PrivacyProcessingActivity>();
        var subprocessors = new InMemoryRepository<PrivacySubprocessor>();
        var logs = new InMemoryRepository<PrivacySensitiveAccessLog>();
        var oldLog = new PrivacySensitiveAccessLog("contact", "1", "personal", "export", Now.AddDays(-1));
        var newLog = new PrivacySensitiveAccessLog("contact", "2", "personal", "export", Now);
        logs.Items.Add(oldLog);
        logs.Items.Add(newLog);

        var activity = await new CreatePrivacyProcessingActivityCommandHandler(activities, unitOfWork.Object, mapper)
            .Handle(new CreatePrivacyProcessingActivityCommand("Billing", "Invoice", "contract", Categories, Categories, null, null, null, "10y", null, null), CancellationToken.None);
        var subprocessor = await new CreatePrivacySubprocessorCommandHandler(subprocessors, unitOfWork.Object, mapper)
            .Handle(new CreatePrivacySubprocessorCommand("Cloud", "Hosting", "us", null, Now, null), CancellationToken.None);
        var listedActivities = await new ListPrivacyProcessingActivitiesQueryHandler(activities, mapper).Handle(new ListPrivacyProcessingActivitiesQuery(), CancellationToken.None);
        var listedSubprocessors = await new ListPrivacySubprocessorsQueryHandler(subprocessors, mapper).Handle(new ListPrivacySubprocessorsQuery(), CancellationToken.None);
        var listedLogs = await new ListPrivacySensitiveAccessLogsQueryHandler(logs, mapper).Handle(new ListPrivacySensitiveAccessLogsQuery(), CancellationToken.None);

        Assert.Equal("Billing", activity.Title);
        Assert.Equal("US", subprocessor.CountryCode);
        Assert.False(subprocessor.IsAdequateCountryNlpd);
        Assert.Single(listedActivities);
        Assert.Single(listedSubprocessors);
        Assert.Equal("2", listedLogs[0].SubjectId);
        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreatePrivacyProcessingActivityCommandHandler(activities, unitOfWork.Object, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreatePrivacySubprocessorCommandHandler(subprocessors, unitOfWork.Object, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListPrivacyProcessingActivitiesQueryHandler(activities, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListPrivacySubprocessorsQueryHandler(subprocessors, mapper).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListPrivacySensitiveAccessLogsQueryHandler(logs, mapper).Handle(null!, CancellationToken.None));
    }
}
