// <copyright file="RmaEngineErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.RmaEngine;

public sealed class RmaEngineErrorsTests
{
    [Fact]
    public void Errors_CarryTheirCodeAndField()
    {
        Assert.Equal(RmaEngineErrors.NotFound, RmaEngineErrors.Rma().Code);
        Assert.IsType<EntityNotFoundException>(RmaEngineErrors.Rma());

        var cases = new (FieldRuleViolationException Error, string Code, string Field)[]
        {
            (RmaEngineErrors.UnknownCustomer(), RmaEngineErrors.CustomerUnknown, "customer_id"),
            (RmaEngineErrors.UnknownSource(), RmaEngineErrors.SourceNotFound, "source_id"),
            (RmaEngineErrors.MismatchedCustomer(), RmaEngineErrors.CustomerMismatch, "customer_id"),
            (RmaEngineErrors.ForeignLine(2), RmaEngineErrors.LineNotOfSource, "lines.2.source_line_id"),
            (RmaEngineErrors.TooMuchReturned(1, 3.5m, "Router"), RmaEngineErrors.QuantityExceeds, "lines.1.requested_qty"),
            (RmaEngineErrors.WindowPassed(30), RmaEngineErrors.WindowExpired, "override_window"),
            (RmaEngineErrors.OverrideRefused(), RmaEngineErrors.OverrideNotAllowed, "override_window"),
            (RmaEngineErrors.WarrantyOver(0, 24), RmaEngineErrors.WarrantyExpired, "lines.0.return_reason_code"),
            (RmaEngineErrors.UnknownLot("L-1"), RmaEngineErrors.LotUnknown, "lines"),
            (RmaEngineErrors.UnknownSerial("SN-1"), RmaEngineErrors.SerialUnknown, "lines"),
            (RmaEngineErrors.SerialSoldElsewhere("SN-1"), RmaEngineErrors.SerialNotSold, "lines"),
            (RmaEngineErrors.SerialOpen(3, "SN-1"), RmaEngineErrors.SerialAlreadyReturned, "lines.3.serial_number"),
            (RmaEngineErrors.BadTransition("requested", "settled"), RmaEngineErrors.Transition, "status"),
            (RmaEngineErrors.ForeignApprovalLine(), RmaEngineErrors.ApproveLineNotOfRma, "lines"),
            (RmaEngineErrors.ApprovedTooMuch("Router"), RmaEngineErrors.ApproveQuantityExceeds, "lines"),
            (RmaEngineErrors.NothingToApprove(), RmaEngineErrors.NothingApproved, "lines"),
            (RmaEngineErrors.NotApproved(), RmaEngineErrors.LabelNotApproved, "status"),
            (RmaEngineErrors.UnsupportedCarrier("ups"), RmaEngineErrors.CarrierUnsupported, "carrier_code"),
            (RmaEngineErrors.NoLabel(), RmaEngineErrors.LabelNotGenerated, "carrier_code"),
            (RmaEngineErrors.UnknownWarehouse(), RmaEngineErrors.WarehouseUnknown, "warehouse_id"),
        };

        Assert.All(cases, c => Assert.Equal((c.Code, c.Field), (c.Error.Code, c.Error.Field)));
        Assert.Equal("3.5", RmaEngineErrors.TooMuchReturned(0, 3.5m, "Router").Parameters["available"]);
        Assert.Equal("Router", RmaEngineErrors.TooMuchReturned(0, 3.5m, "Router").Parameters["line"]);
        Assert.Equal("requested", RmaEngineErrors.BadTransition("requested", "settled").Parameters["from"]);
    }
}
