// <copyright file="ProjectLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.ProjectManagement;

/// <summary>The status lifecycle of a project.</summary>
public sealed class ProjectLifecycleTests
{
    private readonly Mock<IRepository<PrjStatusHistory>> _history = new();
    private readonly ProjectLifecycle _lifecycle;

    /// <summary>Initializes a new instance of the <see cref="ProjectLifecycleTests"/> class.</summary>
    public ProjectLifecycleTests()
    {
        var journal = new PrjJournal(Mock.Of<IRepository<PrjAuditEntry>>(), Mock.Of<IAuditLedger>(), Mock.Of<ICurrentUserService>());
        _lifecycle = new ProjectLifecycle(_history.Object, journal, TimeProvider.System);
    }

    /// <summary>A target reached from an allowed status is applied and recorded.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="target">The target.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("draft", "planned")]
    [InlineData("approved", "active")]
    [InlineData("on_hold", "active")]
    [InlineData("active", "on_hold")]
    [InlineData("on_hold", "completed")]
    [InlineData("active", "cancelled")]
    public async Task ChangeAsync_AllowedMove_IsApplied(string from, string target)
    {
        var project = new PrjProject { Status = from };

        await _lifecycle.ChangeAsync(project, target, "why", CancellationToken.None);

        Assert.Equal(target, project.Status);
        _history.Verify(h => h.AddAsync(It.Is<PrjStatusHistory>(r => r.FromStatus == from && r.ToStatus == target), It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>A target that is not reachable is refused.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="target">The target.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("active", "planned")]
    [InlineData("completed", "cancelled")]
    [InlineData("closed", "active")]
    [InlineData("draft", "completed")]
    public async Task ChangeAsync_ForbiddenMove_IsRefused(string from, string target)
    {
        var project = new PrjProject { Status = from };

        _ = await Assert.ThrowsAsync<ConflictException>(() => _lifecycle.ChangeAsync(project, target, reason: null, CancellationToken.None));

        Assert.Equal(from, project.Status);
    }

    /// <summary>Moving to the current status does nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ChangeAsync_SameStatus_RecordsNothing()
    {
        await _lifecycle.ChangeAsync(new PrjProject { Status = "active" }, "active", reason: null, CancellationToken.None);

        _history.Verify(h => h.AddAsync(It.IsAny<PrjStatusHistory>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
