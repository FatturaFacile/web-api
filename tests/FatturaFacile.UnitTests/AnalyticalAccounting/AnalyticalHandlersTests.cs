// <copyright file="AnalyticalHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Rules;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.AnalyticalAccounting;

/// <summary>The handlers of the analytical accounting module: the guards and the refusals the HTTP tests cannot reach.</summary>
public sealed class AnalyticalHandlersTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(cfg => cfg.AddProfile<AnalyticalAccountingMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public async Task Delete_IsRefused_WhenTheCenterHasChildren()
    {
        var center = new AnalyticalCenter { Code = "A" };
        var centers = CentersWith(center, hasChildren: true);
        var handler = new DeleteCenterCommandHandler(centers.Object, new CenterUsage([]), Mock.Of<IUnitOfWork>());

        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new DeleteCenterCommand(center.Id), CancellationToken.None));

        Assert.Equal("analytical_center_has_children", error.Code);
        centers.Verify(r => r.Remove(It.IsAny<AnalyticalCenter>()), Times.Never);
    }

    [Fact]
    public async Task Delete_IsRefused_WhenAnySourceStillReferencesTheCenter()
    {
        var center = new AnalyticalCenter { Code = "A" };
        var centers = CentersWith(center, hasChildren: false);
        var handler = new DeleteCenterCommandHandler(centers.Object, new CenterUsage([new Used()]), Mock.Of<IUnitOfWork>());

        var error = await Assert.ThrowsAsync<FieldRuleViolationException>(() => handler.Handle(new DeleteCenterCommand(center.Id), CancellationToken.None));

        Assert.Equal("analytical_center_in_use", error.Code);
        centers.Verify(r => r.Remove(It.IsAny<AnalyticalCenter>()), Times.Never);
    }

    [Fact]
    public async Task Delete_RemovesAFreeCenter_AndRefusesAMissingOne()
    {
        var center = new AnalyticalCenter { Code = "A" };
        var centers = CentersWith(center, hasChildren: false);
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new DeleteCenterCommandHandler(centers.Object, new CenterUsage([]), unitOfWork.Object);

        var deleted = await handler.Handle(new DeleteCenterCommand(center.Id), CancellationToken.None);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteCenterCommand(Guid.CreateVersion7()), CancellationToken.None));

        Assert.True(deleted);
        centers.Verify(r => r.Remove(center), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handlers_RefuseANullRequest()
    {
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        var rules = new Mock<IRepository<AnalyticalDerivationRule>>();
        var unitOfWork = Mock.Of<IUnitOfWork>();
        var grid = Mock.Of<IGridQuery>();
        var token = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreateCenterCommandHandler(centers.Object, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateCenterCommandHandler(centers.Object, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeactivateCenterCommandHandler(centers.Object, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteCenterCommandHandler(centers.Object, new CenterUsage([]), unitOfWork).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetCenterQueryHandler(centers.Object, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetCenterTreeQueryHandler(centers.Object, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListCentersQueryHandler(centers.Object, grid, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListFlatCentersQueryHandler(centers.Object, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListRelatedCentersQueryHandler(centers.Object, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new CreateRuleCommandHandler(rules.Object, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new UpdateRuleCommandHandler(rules.Object, unitOfWork, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new DeleteRuleCommandHandler(rules.Object, unitOfWork).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetRuleQueryHandler(rules.Object, Mapper).Handle(null!, token));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListRulesQueryHandler(rules.Object, grid, Mapper).Handle(null!, token));
    }

    [Fact]
    public async Task Tree_IsEmpty_WhenTheRootIsNotAnIdentifier()
    {
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        var handler = new GetCenterTreeQueryHandler(centers.Object, Mapper);

        var tree = await handler.Handle(new GetCenterTreeQuery("not-a-guid", ActiveOnly: false), CancellationToken.None);

        Assert.Empty(tree);
        centers.Verify(r => r.ListAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    private static Mock<IRepository<AnalyticalCenter>> CentersWith(AnalyticalCenter center, bool hasChildren)
    {
        var centers = new Mock<IRepository<AnalyticalCenter>>();
        centers.Setup(r => r.GetByIdAsync(center.Id, It.IsAny<CancellationToken>())).ReturnsAsync(center);
        centers.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<AnalyticalCenter, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(hasChildren);
        return centers;
    }

    private sealed class Used : ICenterUsageSource
    {
        public Task<bool> IsUsedAsync(Guid centerId, CancellationToken cancellationToken) => Task.FromResult(true);
    }
}
