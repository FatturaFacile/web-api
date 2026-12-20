// <copyright file="DigitalPreservationInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DigitalPreservation;
using FatturaFacile.Infrastructure.DigitalPreservation;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The conservator used until a provider is configured.</summary>
public sealed class DigitalPreservationInfrastructureTests
{
    private static readonly DateTime Now = new(2025, 3, 4, 5, 6, 7, DateTimeKind.Utc);

    /// <summary>The same batch always gets the same reference and receipt, and another batch another one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Conservator_AnswersDeterministically()
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.SetupGet(c => c.UtcNow).Returns(Now);
        var conservator = new DeterministicPreservationConservator(clock.Object);
        var submission = new ConservatorSubmission("PB-2025-00001", "ch", new string('a', 64), new string('b', 64), 3, 1200);

        var first = await conservator.DeliverAsync(submission, CancellationToken.None);
        var again = await conservator.DeliverAsync(submission, CancellationToken.None);
        var other = await conservator.DeliverAsync(submission with { BatchNumber = "PB-2025-00002" }, CancellationToken.None);

        Assert.Equal(first, again);
        Assert.NotEqual(first.ConservatorId, other.ConservatorId);
        Assert.StartsWith(DeterministicPreservationConservator.ReferencePrefix, first.ConservatorId, StringComparison.Ordinal);
        Assert.Equal(Now, first.ReceivedAt);
        Assert.Contains(first.ConservatorId, first.Receipt, StringComparison.Ordinal);
        Assert.Contains(submission.PdaSha256, first.Receipt, StringComparison.Ordinal);
        await Assert.ThrowsAsync<ArgumentNullException>(() => conservator.DeliverAsync(null!, CancellationToken.None));
    }

    /// <summary>Only the local conservator answers a connection test: the real providers are not supported yet.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Conservator_TestsTheConnection()
    {
        var conservator = new DeterministicPreservationConservator(Mock.Of<IDateTimeProvider>());

        Assert.True(await conservator.TestConnectionAsync("local", CancellationToken.None));
        Assert.False(await conservator.TestConnectionAsync("aruba", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => conservator.TestConnectionAsync(null!, CancellationToken.None));
    }

    /// <summary>The registration adds the conservator once and keeps one that is registered already.</summary>
    [Fact]
    public void Registration_AddsTheConservator()
    {
        var services = new ServiceCollection();
        _ = services.AddSingleton(Mock.Of<IDateTimeProvider>());

        _ = services.AddDigitalPreservationInfrastructure().AddDigitalPreservationInfrastructure();
        using var provider = services.BuildServiceProvider();

        Assert.IsType<DeterministicPreservationConservator>(provider.GetRequiredService<IPreservationConservator>());
        Assert.Single(services, d => d.ServiceType == typeof(IPreservationConservator));
        Assert.Throws<ArgumentNullException>(() => DigitalPreservationInfrastructureRegistration.AddDigitalPreservationInfrastructure(null!));
    }
}
