// <copyright file="CalculateSwissVatPeriodCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class CalculateSwissVatPeriodCommandHandlerTests
{
    [Fact]
    public async Task Handle_CalculatesAndSaves()
    {
        var world = new SwissVatHarness();
        var handler = new CalculateSwissVatPeriodCommandHandler(world.Calculation, world.UnitOfWork.Object);

        var dto = await handler.Handle(new CalculateSwissVatPeriodCommand { FiscalYear = 2026, PeriodNumber = 4 }, CancellationToken.None);

        Assert.Equal(("2026-Q4", "2026-10-01", "2026-12-31", "050"), (dto.PeriodLabel, dto.PeriodFrom, dto.PeriodTo, dto.DeclarationForm));
        world.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
