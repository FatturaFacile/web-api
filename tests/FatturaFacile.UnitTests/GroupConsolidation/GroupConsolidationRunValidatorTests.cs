// <copyright file="GroupConsolidationRunValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.GroupConsolidation;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the validators and maps of the runs.</summary>
public sealed class GroupConsolidationRunValidatorTests
{
    /// <summary>Uploads are bounded and typed.</summary>
    /// <param name="name">The file name.</param>
    /// <param name="length">The size.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("a.csv", 10, true)]
    [InlineData("a.exe", 10, false)]
    [InlineData("a.csv", 0, false)]
    [InlineData("a.csv", ImportPackageCommandValidator.MaxBytes + 1, false)]
    public void Import_IsBounded(string name, int length, bool valid) =>
        Assert.Equal(valid, new ImportPackageCommandValidator().Validate(new ImportPackageCommand(Guid.NewGuid(), name, new byte[length])).IsValid);

    /// <summary>Mappings and journals need their fields.</summary>
    [Fact]
    public void Inputs_AreChecked()
    {
        var mappings = new SaveAccountMappingsCommandValidator();
        var journal = new CreateJournalCommandValidator();

        Assert.False(mappings.Validate(new SaveAccountMappingsCommand(Guid.NewGuid(), Mappings: null)).IsValid);
        Assert.False(mappings.Validate(new SaveAccountMappingsCommand(Guid.NewGuid(), [new AccountMappingInput(null, null, "1", "x", null)])).IsValid);
        Assert.True(mappings.Validate(new SaveAccountMappingsCommand(Guid.NewGuid(), [])).IsValid);
        Assert.False(journal.Validate(new CreateJournalCommand(Guid.NewGuid(), null, null, null)).IsValid);
        Assert.False(journal.Validate(new CreateJournalCommand(Guid.NewGuid(), "d", null, [new JournalLineInput(null, null, -1m, null)])).IsValid);
    }

    /// <summary>The package rows are written as decimal strings.</summary>
    [Fact]
    public void Map_PackageLine_WritesDecimalStrings()
    {
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<GroupConsolidationMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

        var dto = mapper.Map<PackageLineDto>(new ReportingPackageLine { Debit = 1m });

        Assert.Equal("1.0000", dto.Debit);
        Assert.Null(dto.OpeningBalance);
    }
}
