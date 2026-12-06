// <copyright file="PrivacyRegistersHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.Privacy.Compliance.AccessLogs;
using FatturaFacile.Application.Privacy.Compliance.Activities;
using FatturaFacile.Application.Privacy.Compliance.DataMap;
using FatturaFacile.Application.Privacy.Compliance.Subjects;
using FatturaFacile.Application.Privacy.Compliance.Subprocessors;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Privacy.Compliance;

/// <summary>Unit tests for the activities, subprocessors, access log and data map handlers.</summary>
public sealed class PrivacyRegistersHandlersTests
{
    private static readonly DateTime Now = CrmFixtures.Now;
    private static readonly string[] Categories = ["email"];

    private readonly Mock<IDateTimeProvider> clock = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly Mock<ICurrentUserService> currentUser = new();
    private readonly IMapper mapper;

    /// <summary>Initializes a new instance of the <see cref="PrivacyRegistersHandlersTests"/> class.</summary>
    public PrivacyRegistersHandlersTests()
    {
        clock.SetupGet(c => c.UtcNow).Returns(Now);
        currentUser.SetupGet(c => c.UserId).Returns(Guid.NewGuid());
        mapper = new MapperConfiguration(cfg => cfg.AddProfile<PrivacyComplianceMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();
    }

    [Fact]
    public async Task CreateActivity_AppliesDefaultsAndExplicitValues()
    {
        var repository = new InMemoryRepository<PrivacyProcessingActivity>();
        var handler = new CreatePrivacyProcessingActivityCommandHandler(repository, unitOfWork.Object, mapper);

        var minimal = await handler.Handle(new CreatePrivacyProcessingActivityCommand("A", "P", "contract", null, null, null, null, null, "10y", null, null), CancellationToken.None);
        var full = await handler.Handle(new CreatePrivacyProcessingActivityCommand("B", "P", "contract", Categories, Categories, Categories, Categories, "scc", "10y", "tls", "archived"), CancellationToken.None);

        Assert.Equal(2, repository.Added.Count);
        Assert.Equal("A", minimal.Title);
        Assert.Equal("B", full.Title);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListActivities_OrdersByTitleIgnoringCase()
    {
        var repository = new InMemoryRepository<PrivacyProcessingActivity>(
            new PrivacyProcessingActivity("beta", "P", "contract", "10y"),
            new PrivacyProcessingActivity("Alpha", "P", "contract", "10y"));
        var handler = new ListPrivacyProcessingActivitiesQueryHandler(repository, mapper);

        var result = await handler.Handle(new ListPrivacyProcessingActivitiesQuery(), CancellationToken.None);

        Assert.Equal(["Alpha", "beta"], [.. result.Select(a => a.Title)]);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task CreateSubprocessor_HandlesOptionalDateAndActiveFlag()
    {
        var repository = new InMemoryRepository<PrivacySubprocessor>();
        var handler = new CreatePrivacySubprocessorCommandHandler(repository, unitOfWork.Object, mapper);

        var plain = await handler.Handle(new CreatePrivacySubprocessorCommand("Cloud", "Hosting", "CH", null, null, null), CancellationToken.None);
        var dated = await handler.Handle(new CreatePrivacySubprocessorCommand("Mail", "Email", "US", "scc", new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc), false), CancellationToken.None);

        Assert.True(plain.IsActive);
        Assert.Null(plain.DpaSignedAt);
        Assert.False(dated.IsActive);
        Assert.Equal(new DateOnly(2026, 1, 2), dated.DpaSignedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListSubprocessors_OrdersByNameIgnoringCase()
    {
        var repository = new InMemoryRepository<PrivacySubprocessor>(
            new PrivacySubprocessor("zeta", "Hosting", "CH"),
            new PrivacySubprocessor("Alpha", "Hosting", "CH"));
        var handler = new ListPrivacySubprocessorsQueryHandler(repository, mapper);

        var result = await handler.Handle(new ListPrivacySubprocessorsQuery(), CancellationToken.None);

        Assert.Equal(["Alpha", "zeta"], [.. result.Select(s => s.Name)]);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListAccessLogs_ReturnsNewestFirstAndCapsTheResult()
    {
        var repository = new InMemoryRepository<PrivacySensitiveAccessLog>();
        var logger = new SensitiveAccessLogger(repository, clock.Object, currentUser.Object);
        for (var i = 0; i < ListPrivacySensitiveAccessLogsQueryHandler.Limit + 3; i++)
        {
            await logger.RecordAsync("contact", i.ToString(System.Globalization.CultureInfo.InvariantCulture), SensitiveAccessLogger.ExportCategory, SensitiveAccessLogger.ExportAction, "10.0.0.1", CancellationToken.None);
        }

        var handler = new ListPrivacySensitiveAccessLogsQueryHandler(repository, mapper);

        var result = await handler.Handle(new ListPrivacySensitiveAccessLogsQuery(), CancellationToken.None);

        Assert.Equal(ListPrivacySensitiveAccessLogsQueryHandler.Limit, result.Count);
        Assert.Equal("10.0.0.1", result[0].IpAddress);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task DataMap_CountsRowsAndOptionallyScans()
    {
        var contacts = new InMemoryRepository<Contact>(CrmFixtures.Contact("Acme"));
        var addresses = new InMemoryRepository<ContactAddress>(CrmFixtures.Address(Guid.NewGuid()), CrmFixtures.Address(Guid.NewGuid()));
        var persons = new InMemoryRepository<ContactPerson>();
        var handler = new GetPrivacyDataMapQueryHandler(new PersonalDataTables(contacts, addresses, persons), clock.Object);

        var plain = await handler.Handle(new GetPrivacyDataMapQuery(Scan: false), CancellationToken.None);
        var scanned = await handler.Handle(new GetPrivacyDataMapQuery(Scan: true), CancellationToken.None);

        Assert.Equal(1, plain.Tables.Single(t => string.Equals(t.Table, PersonalDataRegistry.Contacts, StringComparison.Ordinal)).Rows);
        Assert.Equal(2, plain.Tables.Single(t => string.Equals(t.Table, PersonalDataRegistry.ContactAddresses, StringComparison.Ordinal)).Rows);
        Assert.Equal(0, plain.Tables.Single(t => string.Equals(t.Table, PersonalDataRegistry.ContactPersons, StringComparison.Ordinal)).Rows);
        Assert.True(plain.Tables.Single(t => string.Equals(t.Table, PersonalDataRegistry.ContactPersons, StringComparison.Ordinal)).RetentionPolicyAvailable);
        Assert.Equal(PersonalDataRegistry.LinkedRecords.Count, plain.LinkedRecords.Count);
        Assert.Null(plain.UnregisteredTables);
        Assert.NotNull(scanned.UnregisteredTables);
        Assert.Equal(Now, plain.GeneratedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task PersonalDataTables_CountsUnknownTablesAsZero()
    {
        var tables = new PersonalDataTables(new InMemoryRepository<Contact>(), new InMemoryRepository<ContactAddress>(), new InMemoryRepository<ContactPerson>());

        Assert.Equal(0, await tables.CountRowsAsync("unknown", CancellationToken.None));
    }
}
