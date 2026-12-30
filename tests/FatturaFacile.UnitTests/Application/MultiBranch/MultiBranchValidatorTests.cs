// <copyright file="MultiBranchValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.MultiBranch;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Tests of the validators of the multi-branch commands.</summary>
public sealed class MultiBranchValidatorTests
{
    /// <summary>A new branch needs a code, a name and a type, and the code a plain format.</summary>
    [Fact]
    public void Branch_ValidatesTheRequiredFields()
    {
        var validator = new SaveBranchCommandValidator();

        var empty = validator.Validate(new SaveBranchCommand());
        var bad = validator.Validate(new SaveBranchCommand { Id = Guid.NewGuid(), BranchCode = new Optional<string?>("a b"), DefaultLanguage = new Optional<string?>("es") });

        Assert.Equal(["branch_code", "name", "branch_type"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["branch_code", "default_language"], bad.Errors.Select(e => e.PropertyName));
    }

    /// <summary>A new activity needs its mandatory fields and a percentage from 0 to 100.</summary>
    [Fact]
    public void Activity_ValidatesTheFields()
    {
        var result = new SaveVatActivityCommandValidator().Validate(new SaveVatActivityCommand { ProRataDeductionPct = new Optional<decimal?>(-1m) });

        Assert.Equal(["activity_code", "description", "regime_type", "pro_rata_deduction_pct"], result.Errors.Select(e => e.PropertyName));
    }

    /// <summary>The assignments must be sent and are limited.</summary>
    [Fact]
    public void Assignments_MustBePresent()
    {
        var validator = new SaveBranchAssignmentsCommandValidator();
        var many = Enumerable.Range(0, 501).Select(_ => new BranchAssignmentInput(BranchId: null, IsDefaultBranch: false, CanViewAllBranches: false)).ToList();

        Assert.False(validator.Validate(new SaveBranchAssignmentsCommand(Guid.NewGuid(), Assignments: null)).IsValid);
        Assert.False(validator.Validate(new SaveBranchAssignmentsCommand(Guid.NewGuid(), many)).IsValid);
        Assert.True(validator.Validate(new SaveBranchAssignmentsCommand(Guid.NewGuid(), [])).IsValid);
    }
}
