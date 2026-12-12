// <copyright file="RmaEngineSettlementErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Settlement;

namespace FatturaFacile.UnitTests.Application.RmaEngine;

public sealed class RmaEngineSettlementErrorsTests
{
    [Fact]
    public void InspectionAndSettlementErrors_CarryTheirCodeAndField()
    {
        var cases = new[]
        {
            (RmaEngineErrors.ForeignInspectionLine(), RmaEngineErrors.InspectLineNotOfRma, "lines"),
            (RmaEngineErrors.ReceivedTooMuch("Router"), RmaEngineErrors.InspectReceivedExceeds, "lines"),
            (RmaEngineErrors.NothingReceived(), RmaEngineErrors.InspectNothingReceived, "lines"),
            (RmaEngineErrors.DispositionMissing("Router"), RmaEngineErrors.InspectDispositionRequired, "lines"),
            (RmaEngineErrors.CannotReceive("requested"), RmaEngineErrors.InspectNotReceivable, "status"),
            (RmaEngineErrors.SupplierMissing("Router"), RmaEngineErrors.InspectSupplierRequired, "lines"),
            (RmaEngineErrors.NotInspected(), RmaEngineErrors.SettleNotInspected, "status"),
            (RmaEngineErrors.ForeignSettlementLine(), RmaEngineErrors.SettleLineNotOfRma, "resolutions"),
            (RmaEngineErrors.ResolutionMissing("Router"), RmaEngineErrors.SettleResolutionRequired, "resolutions"),
            (RmaEngineErrors.FeeOutOfRange("Router"), RmaEngineErrors.SettleFeeInvalid, "resolutions"),
            (RmaEngineErrors.InvoiceRequired(), RmaEngineErrors.SettleInvoiceRequired, "resolutions"),
            (RmaEngineErrors.IbanRequired(), RmaEngineErrors.SettleIbanRequired, "refund_iban"),
            (RmaEngineErrors.ReplacementUnknown("Router"), RmaEngineErrors.SettleReplacementUnknown, "resolutions"),
            (RmaEngineErrors.PhotoNotFound(), RmaEngineErrors.PhotoMissing, "path"),
            (RmaEngineErrors.NotAnImage(2), RmaEngineErrors.PhotoNotImage, "photos.2"),
        };

        Assert.All(cases, c => Assert.Equal((c.Item2, c.Item3), (c.Item1.Code, c.Item1.Field)));
        Assert.Equal("Router", RmaEngineErrors.ReceivedTooMuch("Router").Parameters["line"]);
        Assert.Equal("requested", RmaEngineErrors.CannotReceive("requested").Parameters["status"]);
    }

    [Fact]
    public void FiscalAdvice_NamesTheDocumentsItProposes()
    {
        Assert.Equal(["TD04", "gutschrift", "none"], [RmaFiscalAdvice.DocumentTd04, RmaFiscalAdvice.DocumentGutschrift, RmaFiscalAdvice.DocumentNone]);
        Assert.Equal("CH_MWST_TRACEABILITY", RmaFiscalAdviceResolver.SwissWarning);
    }
}
