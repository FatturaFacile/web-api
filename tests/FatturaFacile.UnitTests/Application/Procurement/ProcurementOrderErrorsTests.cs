// <copyright file="ProcurementOrderErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementOrderErrorsTests
{
    [Fact]
    public void PurchaseOrderMissing_IsANotFoundError()
    {
        var error = ProcurementErrors.PurchaseOrderMissing();

        Assert.IsType<EntityNotFoundException>(error);
        Assert.Equal("purchase_order_not_found", error.Code);
        Assert.Equal(ProcurementErrors.PurchaseOrderNotFound, error.Code);
    }

    [Fact]
    public void TheOrderStateErrors_AreForbiddenErrorsWithTheirCodes()
    {
        ForbiddenAccessException[] errors =
        [
            ProcurementErrors.PurchaseOrderIsNotEditable(),
            ProcurementErrors.PurchaseOrderIsNotSubmittable(),
            ProcurementErrors.PurchaseOrderIsNotApprovable(),
            ProcurementErrors.PurchaseOrderFourEyesViolated(),
            ProcurementErrors.PurchaseOrderIsNotRejectable(),
            ProcurementErrors.PurchaseOrderIsNotCancellable(),
        ];

        Assert.Equal(
            [
                "purchase_order_not_editable",
                "purchase_order_not_submittable",
                "purchase_order_not_approvable",
                "purchase_order_four_eyes_violation",
                "purchase_order_not_rejectable",
                "purchase_order_not_cancellable",
            ],
            errors.Select(e => e.Code));
        Assert.All(errors, e => Assert.False(string.IsNullOrWhiteSpace(e.Message)));
    }

    [Fact]
    public void TheCodeConstants_MatchTheErrors()
    {
        Assert.Equal(ProcurementErrors.PurchaseOrderNotEditable, ProcurementErrors.PurchaseOrderIsNotEditable().Code);
        Assert.Equal(ProcurementErrors.PurchaseOrderNotSubmittable, ProcurementErrors.PurchaseOrderIsNotSubmittable().Code);
        Assert.Equal(ProcurementErrors.PurchaseOrderNotApprovable, ProcurementErrors.PurchaseOrderIsNotApprovable().Code);
        Assert.Equal(ProcurementErrors.PurchaseOrderFourEyes, ProcurementErrors.PurchaseOrderFourEyesViolated().Code);
        Assert.Equal(ProcurementErrors.PurchaseOrderNotRejectable, ProcurementErrors.PurchaseOrderIsNotRejectable().Code);
        Assert.Equal(ProcurementErrors.PurchaseOrderNotCancellable, ProcurementErrors.PurchaseOrderIsNotCancellable().Code);
    }
}
