// <copyright file="ChangeOrderVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Plm.ChangeOrders;
using FatturaFacile.Domain.Plm;

namespace FatturaFacile.UnitTests.Domain;

/// <summary>The workflow of engineering change orders.</summary>
public sealed class ChangeOrderVocabularyTests
{
    [Theory]
    [InlineData("Draft", "draft")]
    [InlineData("EcrSubmitted", "in_review")]
    [InlineData("UnderEvaluation", "in_review")]
    [InlineData("EcoApproved", "approved")]
    [InlineData("EcnReleased", "implemented")]
    [InlineData("Closed", "implemented")]
    [InlineData("Rejected", "rejected")]
    [InlineData("Cancelled", "cancelled")]
    public void StatusOf_FollowsTheStage(string stage, string status) => Assert.Equal(status, ChangeOrderVocabulary.StatusOf(stage));

    [Theory]
    [InlineData("Draft", "Draft", true)]
    [InlineData("Draft", "EcrSubmitted", true)]
    [InlineData("Draft", "EcoApproved", false)]
    [InlineData("EcrSubmitted", "UnderEvaluation", true)]
    [InlineData("UnderEvaluation", "Rejected", true)]
    [InlineData("EcoApproved", "EcnReleased", true)]
    [InlineData("EcnReleased", "Closed", true)]
    [InlineData("Closed", "Draft", false)]
    public void CanAdvance_OnlyAlongTheWorkflow(string from, string to, bool allowed) => Assert.Equal(allowed, ChangeOrderVocabulary.CanAdvance(from, to));

    [Fact]
    public void DepartmentSignoffs_NeedEveryDepartmentApproved()
    {
        List<ChangeApproval> rows = [.. PlmVocabulary.ApprovalDepartments.Select(d => new ChangeApproval { Department = d, Status = ChangeOrderVocabulary.StepApproved })];

        Assert.True(DepartmentSignoffs.Complete(rows));
        rows[0].Status = ChangeOrderVocabulary.StepRejected;
        Assert.False(DepartmentSignoffs.Complete(rows));
        Assert.False(DepartmentSignoffs.Complete([]));
    }

    [Fact]
    public void SignOffHash_ChangesWithTheDecision()
    {
        var order = new ChangeOrder { Code = "ECO-1" };
        var user = Guid.NewGuid();
        var at = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var approve = SignOffHash.Compute(order, "Quality", user, "approve", at);

        Assert.Equal(64, approve.Length);
        Assert.NotEqual(approve, SignOffHash.Compute(order, "Quality", user, "reject", at));
    }
}
