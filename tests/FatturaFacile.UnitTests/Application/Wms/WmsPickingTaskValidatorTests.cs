// <copyright file="WmsPickingTaskValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.PickingTasks;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// The floor rules and the validators of the picking task routes.
/// </summary>
public sealed class WmsPickingTaskValidatorTests
{
    [Fact]
    public void Rules_ListTheWavesTheFloorCanWorkOn()
    {
        Assert.Contains(WmsPickingWaveStatuses.Released, PickingTaskRules.PickableWaves);
        Assert.DoesNotContain(WmsPickingWaveStatuses.Completed, PickingTaskRules.PickableWaves);
        Assert.Contains(WmsPickingWaveStatuses.Completed, PickingTaskRules.FloorWaves);
        Assert.Equal(["location", "item", "slot"], PickingTaskRules.ScanSteps);
        Assert.Contains(WmsPickingItemStatuses.Skipped, PickingTaskRules.OpenLines);
    }

    [Fact]
    public async Task ShortValidator_RequiresAQuantityAndAKnownReason()
    {
        var validator = new ShortPickingTaskLineCommandValidator();
        var empty = await validator.ValidateAsync(new ShortPickingTaskLineCommand(Guid.NewGuid()), default);
        var wrongReason = await validator.ValidateAsync(
            new ShortPickingTaskLineCommand(Guid.NewGuid()) { Quantity = new Optional<decimal?>(1m), Reason = new Optional<string?>("bored") },
            default);
        var tooMany = await validator.ValidateAsync(
            new ShortPickingTaskLineCommand(Guid.NewGuid()) { Quantity = new Optional<decimal?>(PickingTaskRules.MaxQuantity + 1m), Reason = new Optional<string?>(WmsShortReasons.Damaged) },
            default);
        var valid = await validator.ValidateAsync(
            new ShortPickingTaskLineCommand(Guid.NewGuid()) { Quantity = new Optional<decimal?>(0m), Reason = new Optional<string?>(WmsShortReasons.OutOfStock) },
            default);

        Assert.False(empty.IsValid);
        Assert.False(wrongReason.IsValid);
        Assert.False(tooMany.IsValid);
        Assert.True(valid.IsValid);
    }

    [Fact]
    public async Task ListValidator_ChecksTheFilters()
    {
        var validator = new ListPickingTasksQueryValidator();
        var bad = await validator.ValidateAsync(
            new ListPickingTasksQuery(new GridRequest(page: 1, perPage: 10)) { WaveId = "nope", AssignedUserId = "nope", Mine = "maybe", Status = new string('x', 31) },
            default);
        var good = await validator.ValidateAsync(
            new ListPickingTasksQuery(new GridRequest(page: 1, perPage: 10)) { WaveId = Guid.NewGuid().ToString(), Mine = "true", Status = "pending" },
            default);

        Assert.Equal(4, bad.Errors.Count);
        Assert.True(good.IsValid);
    }
}
