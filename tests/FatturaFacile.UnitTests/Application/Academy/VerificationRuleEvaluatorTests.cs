// <copyright file="VerificationRuleEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Domain.Academy;

namespace FatturaFacile.UnitTests.Application.Academy;

public sealed class VerificationRuleEvaluatorTests
{
    private const string Payload =
        """{"total":150,"text":"150.5","status":"paid","flag":true,"off":false,"none":null,"a.b":1, """ +
        """ "tags":["x","y"],"map":{"k":"v"},"lines":[{"quantity":3}]}""";

    [Theory]
    [InlineData("", true)]
    [InlineData("total == 150", true)]
    [InlineData("total != 150", false)]
    [InlineData("total > 149", true)]
    [InlineData("total >= 150", true)]
    [InlineData("total < 150", false)]
    [InlineData("total <= 150", true)]
    [InlineData("text > 150", true)]
    [InlineData("status > 1", false)]
    [InlineData("total > \"1\"", false)]
    [InlineData("flag > 0", false)]
    [InlineData("total == \"150\"", true)]
    [InlineData("status == \"paid\"", true)]
    [InlineData("flag == true", true)]
    [InlineData("off == false", true)]
    [InlineData("flag == \"1\"", false)]
    [InlineData("none == null", true)]
    [InlineData("missing == null", true)]
    [InlineData("tags == [\"x\",\"y\"]", true)]
    [InlineData("status in [\"draft\",\"paid\"]", true)]
    [InlineData("status not_in [\"draft\",\"paid\"]", false)]
    [InlineData("status in {\"a\":\"paid\"}", true)]
    [InlineData("status in \"paid\"", false)]
    [InlineData("status not_in 5", false)]
    [InlineData("tags contains \"x\"", true)]
    [InlineData("map contains \"v\"", true)]
    [InlineData("status contains \"ai\"", true)]
    [InlineData("status contains \"\"", false)]
    [InlineData("total contains \"1\"", false)]
    [InlineData("status exists", true)]
    [InlineData("none exists", false)]
    [InlineData("missing exists", false)]
    [InlineData("a.b == 1", true)]
    [InlineData("map.k == \"v\"", true)]
    [InlineData("lines.0.quantity == 3", true)]
    [InlineData("lines.5.quantity exists", false)]
    [InlineData("lines.x exists", false)]
    [InlineData("total == 150 AND status == \"paid\"", true)]
    [InlineData("total == 1 AND status == \"paid\"", false)]
    [InlineData("total == 1 OR status == \"paid\"", true)]
    [InlineData("this is not a clause", false)]
    [InlineData("status == unquoted", false)]
    public void Evaluate_FollowsTheGrammar(string predicate, bool expected)
    {
        using var document = JsonDocument.Parse(Payload);

        Assert.Equal(expected, VerificationRuleEvaluator.Evaluate(predicate, document.RootElement));
    }

    [Fact]
    public void Matches_NeedsTheEventNameToo()
    {
        var payload = JsonSerializer.SerializeToElement(new { total = 1 });
        var rule = new VerificationRule("sales.order.created", "total == 1");

        Assert.True(VerificationRuleEvaluator.Matches(rule, "sales.order.created", payload));
        Assert.False(VerificationRuleEvaluator.Matches(rule, "sales.order.approved", payload));
    }
}
