// <copyright file="InventoryPeriodAndPickErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryPeriodAndPickErrorsTests
{
    [Fact]
    public void PeriodErrors_CarryTheirCodesMessagesAndParameters()
    {
        var running = InventoryErrors.PeriodStillRunning("2099-01");
        var closed = InventoryErrors.PeriodIsClosed("2026-11", "Main");
        var notClosed = InventoryErrors.PeriodIsNotClosed("2026-11");
        var later = InventoryErrors.LaterPeriodIsClosed("2026-12", "2026-11");
        var locked = InventoryErrors.LedgerPeriodIsLocked(new DateOnly(2026, 11, 30));

        Assert.Equal(InventoryErrors.PeriodNotEnded, running.Code);
        Assert.Equal("Period 2099-01 has not ended yet and cannot be closed.", running.Message);
        Assert.Equal(InventoryErrors.PeriodAlreadyClosed, closed.Code);
        Assert.Equal("Main", closed.Parameters["warehouse"]);
        Assert.Equal(InventoryErrors.PeriodClosingNotClosed, notClosed.Code);
        Assert.Equal(InventoryErrors.PeriodLaterClosed, later.Code);
        Assert.Equal("2026-12", later.Parameters["later"]);
        Assert.Equal(InventoryErrors.PeriodLedgerLocked, locked.Code);
        Assert.Equal("2026-11-30", locked.Parameters["date"]);
    }

    [Fact]
    public void PermissionErrors_AreForbiddenWithTheirOwnCodes()
    {
        Assert.Equal(InventoryErrors.PeriodCloseDenied, InventoryErrors.PeriodCloseNotAllowed().Code);
        Assert.Equal(InventoryErrors.PeriodReopenDenied, InventoryErrors.PeriodReopenNotAllowed().Code);
    }

    [Fact]
    public void PickErrors_CarryTheirCodesFieldsAndParameters()
    {
        var nothing = InventoryErrors.NothingToPick("Main");
        var closedLine = InventoryErrors.PickLineIsClosed();
        var tooMuch = InventoryErrors.PickedTooMuch();
        var gone = InventoryErrors.PickStockGone();
        var cancel = InventoryErrors.PickListNotCancellable("completed");
        var lot = InventoryErrors.PickLotNotUsable("LOT-1", "blocked");

        Assert.Equal(InventoryErrors.PickNothing, nothing.Code);
        Assert.Equal("Nothing can be picked from warehouse [Main].", nothing.Message);
        Assert.Equal(InventoryErrors.PickLineClosed, closedLine.Code);
        Assert.Equal(InventoryErrors.PickQuantityExceeded, tooMuch.Code);
        Assert.Equal("quantity", tooMuch.Field);
        Assert.Equal(InventoryErrors.PickStockMissing, gone.Code);
        Assert.Equal(InventoryErrors.PickListClosed, cancel.Code);
        Assert.Equal("completed", cancel.Parameters["status"]);
        Assert.Equal(InventoryErrors.PickLotRestricted, lot.Code);
        Assert.Equal("Lot LOT-1 is blocked and cannot be used for pick.", lot.Message);
    }
}
