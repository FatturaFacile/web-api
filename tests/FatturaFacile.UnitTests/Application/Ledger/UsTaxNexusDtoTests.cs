// <copyright file="UsTaxNexusDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsTaxNexusDtoTests
{
    [Fact]
    public void From_FormatsTheOptionalFieldsWhenTheyAreSet()
    {
        var nexus = new UsTaxNexus("tx", "economic", new DateOnly(2026, 1, 1));
        nexus.Revise("economic", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), "REG", 100_000m, 200);

        var dto = UsTaxNexusDto.From(nexus);

        Assert.Equal((nexus.Id, "TX", "economic", "2026-01-01", "2026-12-31", "REG", "100000.00", 200), (dto.Id, dto.State, dto.NexusType, dto.EstablishedOn, dto.EndedOn, dto.RegistrationNumber, dto.SalesThreshold, dto.TransactionsThreshold));
    }

    [Fact]
    public void From_LeavesTheUnsetFieldsNull()
    {
        var dto = UsTaxNexusDto.From(new UsTaxNexus("TX", "physical", new DateOnly(2026, 1, 1)));

        Assert.Equal((null, null, null, null), (dto.EndedOn, dto.RegistrationNumber, dto.SalesThreshold, dto.TransactionsThreshold));
    }

    [Fact]
    public void From_RejectsAMissingNexus() =>
        Assert.Throws<ArgumentNullException>(() => UsTaxNexusDto.From(null!));
}
