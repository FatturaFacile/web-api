// <copyright file="SequenceRequestValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.MultiBranch;

namespace FatturaFacile.UnitTests.Application.MultiBranch;

/// <summary>Tests of the validators of the numbering requests.</summary>
public sealed class SequenceRequestValidatorTests
{
    /// <summary>A creation needs the branch, the type, the year and the pattern; a change needs nothing.</summary>
    [Fact]
    public void SaveSequence_RequiresTheFieldsOnCreation()
    {
        var validator = new SaveSequenceCommandValidator();

        var created = validator.Validate(new SaveSequenceCommand());
        var changed = validator.Validate(new SaveSequenceCommand { Id = Guid.NewGuid() });

        Assert.Equal(["branch_id", "document_type", "fiscal_year", "prefix_pattern"], created.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(changed.IsValid);
    }

    /// <summary>An allocation names the sequence, or the branch and the type.</summary>
    [Fact]
    public void Allocate_NamesTheSequence()
    {
        var validator = new AllocateNumberCommandValidator();
        var date = new DateOnly(2027, 1, 1);

        Assert.True(validator.Validate(new AllocateNumberCommand { SequenceId = Guid.NewGuid(), DocumentDate = date }).IsValid);
        Assert.Equal(4, validator.Validate(new AllocateNumberCommand()).Errors.Count);
        Assert.False(validator.Validate(new AllocateNumberCommand { SequenceId = Guid.NewGuid(), DocumentDate = date, FiscalYear = 1999 }).IsValid);
    }

    /// <summary>The settlement and the list filters are bounded.</summary>
    [Fact]
    public void Queries_AreBounded()
    {
        Assert.True(new GetArt36SettlementQueryValidator().Validate(new GetArt36SettlementQuery(2027, "monthly", 1, OpeningCredit: null)).IsValid);
        Assert.False(new GetArt36SettlementQueryValidator().Validate(new GetArt36SettlementQuery(2027, "yearly", 13, -1m)).IsValid);
        Assert.False(new ListSequencesQueryValidator().Validate(new ListSequencesQuery(new GridRequest(), BranchId: null, DocumentType: null, FiscalYear: 1999)).IsValid);
        Assert.False(new PreviewSequenceQueryValidator().Validate(new PreviewSequenceQuery()).IsValid);
        Assert.False(new IssueInternalTransferCommandValidator().Validate(new IssueInternalTransferCommand()).IsValid);
    }
}
