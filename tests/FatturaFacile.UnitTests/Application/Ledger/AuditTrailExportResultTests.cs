// <copyright file="AuditTrailExportResultTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.AuditTrail;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AuditTrailExportResultTests
{
    [Fact]
    public void IsFile_IsTrueOnlyWithAFile()
    {
        Assert.True(new AuditTrailExportResult([], new LedgerExportFile(new byte[] { 1 }, "text/csv", "a.csv")).IsFile);
        Assert.False(new AuditTrailExportResult([], File: null).IsFile);
    }
}
