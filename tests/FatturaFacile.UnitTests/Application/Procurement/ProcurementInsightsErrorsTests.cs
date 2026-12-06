// <copyright file="ProcurementInsightsErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementInsightsErrorsTests
{
    [Fact]
    public void TheNotFoundErrors_CarryTheirCodesAndAre404()
    {
        Assert.Equal(ProcurementErrors.SupplierDocumentNotFound, ProcurementErrors.SupplierDocumentMissing().Code);
        Assert.Equal(ProcurementErrors.PurchaseSuggestionNotFound, ProcurementErrors.PurchaseSuggestionMissing().Code);
        Assert.Equal(ProcurementErrors.DocumentFlowNotFound, ProcurementErrors.DocumentFlowMissing().Code);
        Assert.IsType<EntityNotFoundException>(ProcurementErrors.SupplierDocumentMissing());
        Assert.IsType<EntityNotFoundException>(ProcurementErrors.PurchaseSuggestionMissing());
        Assert.IsType<EntityNotFoundException>(ProcurementErrors.DocumentFlowMissing());
    }

    [Fact]
    public void TheGeneralFieldIsProcurement() =>
        Assert.Equal("procurement", ProcurementErrors.GeneralField);

    [Fact]
    public void TheRegistrationResolvesEveryInsightsService()
    {
        using var harness = new ProcurementHarness();

        Assert.NotNull(harness.Service<PurchaseSuggestionGenerator>());
        Assert.NotNull(harness.Service<PurchaseSuggestionConverter>());
        Assert.NotNull(harness.Service<FatturaFacile.Application.Procurement.Analytics.ProcurementAnalyticsReader>());
        Assert.NotNull(harness.Service<FatturaFacile.Application.Procurement.DocumentFlow.DocumentFlowResolver>());
        Assert.NotNull(harness.Service<FatturaFacile.Application.Procurement.PriceChecks.PurchasePriceChecker>());
        Assert.NotNull(harness.Service<FatturaFacile.Application.Procurement.Srm.SrmDashboardBuilder>());
    }
}
