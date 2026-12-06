// <copyright file="PrivacyRetentionHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Privacy.Compliance.Retention;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

/// <summary>Unit tests for the retention policy handlers, writer and runner.</summary>
public sealed class PrivacyRetentionHandlersTests
{
    private static readonly DateTime Now = CrmFixtures.Now;

    private readonly Mock<IDateTimeProvider> clock = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<ICurrentUserService> currentUser = new();
    private readonly InMemoryRepository<PrivacyRetentionPolicy> policies = new();
    private readonly InMemoryRepository<PrivacyRetentionRun> runs = new();
    private readonly InMemoryRepository<ContactPerson> persons = new();
    private readonly IMapper mapper;
    private readonly PrivacyRetentionPolicyWriter writer;
    private readonly PrivacyRetentionRunner runner;

    /// <summary>Initializes a new instance of the <see cref="PrivacyRetentionHandlersTests"/> class.</summary>
    public PrivacyRetentionHandlersTests()
    {
        clock.SetupGet(c => c.UtcNow).Returns(Now);
        currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        mapper = new MapperConfiguration(cfg => cfg.AddProfile<PrivacyComplianceMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
        writer = new PrivacyRetentionPolicyWriter(policies);
        var tables = new PersonalDataTables(new InMemoryRepository<Contact>(), new InMemoryRepository<ContactAddress>(), persons);
        runner = new PrivacyRetentionRunner(runs, policies, tables, clock.Object, currentUser.Object);
    }

    [Fact]
    public async Task Writer_CreatesThenUpdatesAPolicy()
    {
        var created = await writer.SaveAsync(PersonalDataRegistry.ContactPersons, 30, true, "note", CancellationToken.None);
        var updated = await writer.SaveAsync(PersonalDataRegistry.ContactPersons, 60, false, null, CancellationToken.None);

        Assert.Same(created, updated);
        Assert.Single(policies.Items);
        Assert.Equal(60, updated.RetentionDays);
        Assert.False(updated.IsActive);
        await Assert.ThrowsAsync<ArgumentNullException>(() => writer.SaveAsync(null!, 1, true, null, CancellationToken.None));
    }

    [Fact]
    public async Task Writer_RejectsUnknownIneligibleAndInvalidInput()
    {
        await Assert.ThrowsAsync<RequestValidationException>(() => writer.SaveAsync("nope", 30, true, null, CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => writer.SaveAsync(PersonalDataRegistry.Contacts, 30, true, null, CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => writer.SaveAsync(PersonalDataRegistry.ContactPersons, 0, true, null, CancellationToken.None));
        Assert.Empty(policies.Items);
    }

    [Fact]
    public async Task Save_PersistsThePolicyAndDefaultsToActive()
    {
        var handler = new SavePrivacyRetentionPolicyCommandHandler(writer, unitOfWork.Object, mapper);

        var dto = await handler.Handle(new SavePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons, 90, null, "why"), CancellationToken.None);
        var inactive = await handler.Handle(new SavePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons, 90, false, null), CancellationToken.None);

        Assert.True(dto.IsActive);
        Assert.Equal(90, dto.RetentionDays);
        Assert.False(inactive.IsActive);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Adopt_UsesTheSuggestionDefaultsAndAllowsOverrides()
    {
        var handler = new AdoptPrivacyRetentionSuggestionCommandHandler(writer, policies, unitOfWork.Object, mapper);

        var defaults = await handler.Handle(new AdoptPrivacyRetentionSuggestionCommand(PersonalDataRegistry.ContactPersons, true, null, null), CancellationToken.None);
        policies.Items.Clear();
        var custom = await handler.Handle(new AdoptPrivacyRetentionSuggestionCommand(PersonalDataRegistry.ContactPersons, true, 400, true), CancellationToken.None);

        Assert.Equal(1095, defaults.RetentionDays);
        Assert.False(defaults.IsActive);
        Assert.Contains("Adopted from the suggestion", defaults.LegalBasisNote, StringComparison.Ordinal);
        Assert.Equal(400, custom.RetentionDays);
        Assert.True(custom.IsActive);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Adopt_RejectsUnknownSuggestionsAndExistingPolicies()
    {
        var handler = new AdoptPrivacyRetentionSuggestionCommandHandler(writer, policies, unitOfWork.Object, mapper);

        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new AdoptPrivacyRetentionSuggestionCommand("nope", true, null, null), CancellationToken.None));

        policies.Items.Add(new PrivacyRetentionPolicy(PersonalDataRegistry.ContactPersons));
        await Assert.ThrowsAsync<RequestValidationException>(() => handler.Handle(new AdoptPrivacyRetentionSuggestionCommand(PersonalDataRegistry.ContactPersons, true, null, null), CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesThePolicyOrFailsWhenMissing()
    {
        policies.Items.Add(new PrivacyRetentionPolicy(PersonalDataRegistry.ContactPersons));
        var handler = new DeletePrivacyRetentionPolicyCommandHandler(policies, unitOfWork.Object);

        _ = await handler.Handle(new DeletePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons), CancellationToken.None);

        Assert.Empty(policies.Items);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeletePrivacyRetentionPolicyCommand(PersonalDataRegistry.ContactPersons), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListPolicies_ReturnsOrderedPoliciesAndEligibleTables()
    {
        policies.Items.Add(new PrivacyRetentionPolicy("b"));
        policies.Items.Add(new PrivacyRetentionPolicy("a"));
        var handler = new ListPrivacyRetentionPoliciesQueryHandler(policies, mapper);

        var result = await handler.Handle(new ListPrivacyRetentionPoliciesQuery(), CancellationToken.None);

        Assert.Equal(["a", "b"], [.. result.Policies.Select(p => p.EntryKey)]);
        Assert.Equal(PersonalDataRegistry.ContactPersons, Assert.Single(result.AvailableTables).EntryKey);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListRuns_ReturnsNewestFirstAndCapsTheResult()
    {
        for (var i = 0; i < ListPrivacyRetentionRunsQueryHandler.Limit + 5; i++)
        {
            runs.Items.Add(new PrivacyRetentionRun("e", dryRun: true, Now.AddMinutes(i)));
        }

        var handler = new ListPrivacyRetentionRunsQueryHandler(runs, mapper);

        var result = await handler.Handle(new ListPrivacyRetentionRunsQuery(), CancellationToken.None);

        Assert.Equal(ListPrivacyRetentionRunsQueryHandler.Limit, result.Count);
        Assert.Equal(Now.AddMinutes(ListPrivacyRetentionRunsQueryHandler.Limit + 4), result[0].StartedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListSuggestions_ReportsTheCurrentPolicyWhenPresent()
    {
        var handler = new ListPrivacyRetentionSuggestionsQueryHandler(policies);

        var without = await handler.Handle(new ListPrivacyRetentionSuggestionsQuery(), CancellationToken.None);
        var policy = new PrivacyRetentionPolicy(PersonalDataRegistry.ContactPersons);
        policy.Configure(200, false, null);
        policies.Items.Add(policy);
        var with = await handler.Handle(new ListPrivacyRetentionSuggestionsQuery(), CancellationToken.None);

        Assert.Null(Assert.Single(without).CurrentPolicy);
        var current = Assert.Single(with).CurrentPolicy;
        Assert.Equal(200, current!.RetentionDays);
        Assert.False(current.IsActive);
        Assert.True(Assert.Single(with).RequiresConfirmation);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Runner_SkipsPoliciesThatAreNoLongerEligible()
    {
        var run = await runner.RunAsync(new PrivacyRetentionPolicy(PersonalDataRegistry.Contacts), dryRun: false, CancellationToken.None);

        Assert.Equal(PrivacyRetentionRunStatuses.Skipped, run.Status);
        Assert.Equal(0, run.MatchedCount);
        Assert.Single(runs.Items);
        await Assert.ThrowsAsync<ArgumentNullException>(() => runner.RunAsync(null!, dryRun: true, CancellationToken.None));
    }

    [Fact]
    public async Task Runner_DryRunSamplesWithoutChangingData()
    {
        var old = CrmFixtures.Person(Guid.NewGuid(), "Doe", ageDays: 100);
        persons.Items.Add(old);
        persons.Items.Add(CrmFixtures.Person(Guid.NewGuid(), "Fresh", ageDays: 1));
        var policy = Policy(30);

        var run = await runner.RunAsync(policy, dryRun: true, CancellationToken.None);

        Assert.Equal(1, run.MatchedCount);
        Assert.Equal(0, run.ProcessedCount);
        Assert.Equal("Doe", old.LastName);
        Assert.Null(policy.LastRunAt);
    }

    [Fact]
    public async Task Runner_AnonymisesStalePersonsAndStampsThePolicy()
    {
        var old = CrmFixtures.Person(Guid.NewGuid(), "Doe", ageDays: 100);
        var already = CrmFixtures.Person(Guid.NewGuid(), "Gone", ageDays: 100);
        PersonalDataAnonymizer.Anonymise(already);
        persons.Items.Add(old);
        persons.Items.Add(already);
        var policy = Policy(30);

        var run = await runner.RunAsync(policy, dryRun: false, CancellationToken.None);

        Assert.Equal(1, run.MatchedCount);
        Assert.Equal(1, run.ProcessedCount);
        Assert.Equal(PersonalDataAnonymizer.Redacted, old.LastName);
        Assert.Equal(Now, policy.LastRunAt);
        Assert.Equal(currentUser.Object.UserId, run.TriggeredBy);
    }

    [Fact]
    public async Task Run_DefaultsToDryRunAndOnlyConsidersActivePolicies()
    {
        var person = CrmFixtures.Person(Guid.NewGuid(), "Doe", ageDays: 100);
        persons.Items.Add(person);
        policies.Items.Add(Policy(30));
        var inactive = new PrivacyRetentionPolicy("other");
        inactive.Configure(30, false, null);
        policies.Items.Add(inactive);
        var handler = new RunPrivacyRetentionCommandHandler(policies, runner, unitOfWork.Object, mapper);

        var dry = await handler.Handle(new RunPrivacyRetentionCommand(null, string.Empty), CancellationToken.None);

        Assert.True(Assert.Single(dry).DryRun);
        Assert.Equal("Doe", person.LastName);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Run_FiltersByEntryKeyAndExecutesWhenNotDry()
    {
        var person = CrmFixtures.Person(Guid.NewGuid(), "Doe", ageDays: 100);
        persons.Items.Add(person);
        policies.Items.Add(Policy(30));
        var extra = new PrivacyRetentionPolicy("zzz");
        extra.Configure(30, true, null);
        policies.Items.Add(extra);
        var handler = new RunPrivacyRetentionCommandHandler(policies, runner, unitOfWork.Object, mapper);

        var none = await handler.Handle(new RunPrivacyRetentionCommand(false, "missing"), CancellationToken.None);
        var executed = await handler.Handle(new RunPrivacyRetentionCommand(false, PersonalDataRegistry.ContactPersons), CancellationToken.None);
        var all = await handler.Handle(new RunPrivacyRetentionCommand(true, null), CancellationToken.None);

        Assert.Empty(none);
        Assert.Equal(1, Assert.Single(executed).ProcessedCount);
        Assert.Equal(PersonalDataAnonymizer.Redacted, person.LastName);
        Assert.Equal([PersonalDataRegistry.ContactPersons, "zzz"], [.. all.Select(r => r.EntryKey)]);
    }

    private static PrivacyRetentionPolicy Policy(int days)
    {
        var policy = new PrivacyRetentionPolicy(PersonalDataRegistry.ContactPersons);
        policy.Configure(days, true, null);
        return policy;
    }
}
