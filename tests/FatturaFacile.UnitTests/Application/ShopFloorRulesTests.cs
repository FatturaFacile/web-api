// <copyright file="ShopFloorRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ShopFloor.JobCards;
using FatturaFacile.Application.ShopFloor.Mes;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The field rules of the MES commands and the job cards.</summary>
public sealed class ShopFloorRulesTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("short", false)]
    [InlineData("has spaces in it", false)]
    [InlineData("01890a5d-ac96-774b-bcce-b302099a8057", true)]
    public void IdempotencyKey_IsRequiredAndWellFormed(string? key, bool valid)
    {
        var command = new ResumePhaseCommand { IdempotencyKey = new Optional<string?>(key) };

        var result = new ResumePhaseCommandValidator().Validate(command);

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void Declaration_WithScrap_NeedsAReasonAndSomePieces()
    {
        var validator = new DeclareProductionCommandValidator();
        var key = new Optional<string?>("declare-0001");

        var withoutReason = validator.Validate(new DeclareProductionCommand { IdempotencyKey = key, GoodQuantity = new Optional<decimal?>(1m), ScrapQuantity = new Optional<decimal?>(1m) });
        var empty = validator.Validate(new DeclareProductionCommand { IdempotencyKey = key, GoodQuantity = new Optional<decimal?>(0m) });
        var complete = validator.Validate(new DeclareProductionCommand { IdempotencyKey = key, GoodQuantity = new Optional<decimal?>(0m), ScrapQuantity = new Optional<decimal?>(1m), DefectReason = new Optional<string?>("surface") });

        Assert.Equal("defect_reason", Assert.Single(withoutReason.Errors).PropertyName);
        Assert.Equal("good_quantity", Assert.Single(empty.Errors).PropertyName);
        Assert.True(complete.IsValid);
    }

    [Fact]
    public void JobCardRules_RequireGoodUnitsAndPositiveDowntime()
    {
        var completion = new CompleteJobCardCommandValidator().Validate(new CompleteJobCardCommand());
        var downtime = new RecordDowntimeCommandValidator().Validate(new RecordDowntimeCommand { DowntimeMinutes = new Optional<decimal?>(0m) });

        Assert.Equal("good_units", Assert.Single(completion.Errors).PropertyName);
        Assert.Equal(2, downtime.Errors.Count);
    }
}
