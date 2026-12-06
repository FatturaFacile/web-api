// <copyright file="SupplierEvaluationRecorderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierEvaluationRecorderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RecordAsync_AddsTheEvaluationAndAppliesItsOutcomeToTheSupplier()
    {
        var supplier = _harness.AddSupplier();
        var draft = Draft(SupplierRatings.D, isApprovedVendor: true);

        var evaluation = await _harness.Service<SupplierEvaluationRecorder>().RecordAsync(supplier, draft, CancellationToken.None);

        Assert.Same(evaluation, Assert.Single(_harness.Repository<SupplierEvaluation>().Items));
        Assert.Equal((supplier.Id, _harness.ActingUser), (evaluation.SupplierId, evaluation.EvaluatorUserId));
        Assert.Equal(_harness.Tenant, evaluation.TenantId);
        Assert.Equal(supplier.CompanyId, evaluation.CompanyId);
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)), (evaluation.EvaluationPeriodStart, evaluation.EvaluationPeriodEnd));
        Assert.Equal((90m, 80m, 70m), (evaluation.OnTimeDeliveryRate, evaluation.QualityAcceptanceRate, evaluation.PriceCompetitivenessScore));
        Assert.Equal("Reviewed", evaluation.Comments);
        Assert.Equal(SupplierRatings.D, supplier.Rating);
        Assert.True(supplier.IsApprovedVendor);
    }

    [Fact]
    public async Task RecordAsync_TakesTheSupplierOffTheApprovedListWhenTheEvaluationSaysSo()
    {
        var supplier = _harness.AddSupplier(configure: s => s.Approve());

        _ = await _harness.Service<SupplierEvaluationRecorder>().RecordAsync(supplier, Draft(SupplierRatings.C, isApprovedVendor: false), CancellationToken.None);

        Assert.False(supplier.IsApprovedVendor);
        Assert.Equal(SupplierRatings.C, supplier.Rating);
    }

    [Fact]
    public async Task RecordAsync_RefusesARequestWithoutASignedInUser()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Service<SupplierEvaluationRecorder>().RecordAsync(supplier, Draft(SupplierRatings.A, isApprovedVendor: true), CancellationToken.None));

        Assert.Empty(_harness.Repository<SupplierEvaluation>().Items);
    }

    [Fact]
    public async Task RecordAsync_RejectsMissingArguments()
    {
        var supplier = _harness.AddSupplier();
        var recorder = _harness.Service<SupplierEvaluationRecorder>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(null!, Draft(SupplierRatings.A, isApprovedVendor: true), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(supplier, null!, CancellationToken.None));
    }

    private static SupplierEvaluationDraft Draft(string rating, bool isApprovedVendor) =>
        new(new ProcurementPeriod(new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31)), 90m, 80m, 70m, rating, isApprovedVendor, "Reviewed");
}
