// <copyright file="AuditTrailEventsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AuditTrail;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AuditTrailEventsTests
{
    [Fact]
    public void All_ListsTheEventsInTheOrderOfTheLifeOfAJournal() =>
        Assert.Equal(["created", "submitted", "approved", "rejected", "posted", "reversed"], AuditTrailEvents.All);
}
