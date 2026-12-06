// <copyright file="SupplierWorkflowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Settings;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierWorkflowTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Documents_AreAddedAndListed()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierDocumentInput
        {
            DocumentType = new Optional<string?>("DURC"),
            ExpiresAt = new Optional<string?>("2020-01-01"),
            IsMandatory = new Optional<bool?>(true),
        };

        var created = await _harness.Send(new AddSupplierDocumentCommand(supplier.Id, input));
        var listed = await _harness.Send(new ListSupplierDocumentsQuery(supplier.Id));

        Assert.Equal(("DURC", true, true), (created.DocumentType, created.IsMandatory, created.IsExpired));
        Assert.Single(listed);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ListSupplierDocumentsQuery(Guid.NewGuid())));
    }

    [Fact]
    public async Task DocumentValidator_RequiresATypeAndValidDays()
    {
        var errors = await _harness.ValidateAsync(new AddSupplierDocumentCommand(Guid.NewGuid(), new SupplierDocumentInput { IssuedAt = new Optional<string?>("nope") }));

        Assert.Contains("document_type", errors.Keys);
        Assert.Contains("issued_at", errors.Keys);
    }

    [Fact]
    public async Task Qualification_StampsTheStatusAndTolerances()
    {
        var supplier = _harness.AddSupplier();

        var dto = await _harness.Send(new UpdateSupplierQualificationCommand(supplier.Id, new SupplierQualificationInput
        {
            QualificationStatus = new Optional<string?>("preferred"),
            ReviewDate = new Optional<string?>("2027-01-01"),
            OverReceiptTolerancePercent = new Optional<decimal?>(3m),
        }));

        Assert.Equal(("preferred", ProcurementHarness.DefaultToday, "3.00"), (dto.QualificationStatus, dto.QualifiedAt, dto.OverReceiptTolerancePercent));
    }

    [Fact]
    public async Task Qualification_IsRefusedWhileAMandatoryDocumentIsExpired()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddDocument(supplier.Id, expires: "2020-01-01", mandatory: true);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new UpdateSupplierQualificationCommand(supplier.Id, new SupplierQualificationInput { QualificationStatus = new Optional<string?>("qualified") })));
    }

    [Fact]
    public async Task QualificationValidator_RejectsAnUnknownStatus()
    {
        var errors = await _harness.ValidateAsync(new UpdateSupplierQualificationCommand(Guid.NewGuid(), new SupplierQualificationInput { QualificationStatus = new Optional<string?>("x") }));

        Assert.Contains("qualification_status", errors.Keys);
    }

    [Fact]
    public async Task Evaluation_IsRecordedAndUpdatesTheSupplier()
    {
        var supplier = _harness.AddSupplier();
        var input = new SupplierEvaluationInput
        {
            EvaluationPeriodStart = new Optional<string?>("2026-01-01"),
            EvaluationPeriodEnd = new Optional<string?>("2026-03-31"),
            OnTimeDeliveryRate = new Optional<decimal?>(90m),
            QualityAcceptanceRate = new Optional<decimal?>(80m),
            PriceCompetitivenessScore = new Optional<decimal?>(70m),
            OverallRating = new Optional<string?>("A"),
            IsApprovedVendor = new Optional<bool?>(true),
        };

        var dto = await _harness.Send(new RecordSupplierEvaluationCommand(supplier.Id, input));

        Assert.Equal(("A", true), (dto.OverallRating, dto.IsApprovedVendor));
        Assert.Equal("A", supplier.Rating);
    }

    [Fact]
    public async Task EvaluationValidator_RejectsAPeriodThatEndsBeforeItStarts()
    {
        var errors = await _harness.ValidateAsync(new RecordSupplierEvaluationCommand(Guid.NewGuid(), new SupplierEvaluationInput
        {
            EvaluationPeriodStart = new Optional<string?>("2026-03-01"),
            EvaluationPeriodEnd = new Optional<string?>("2026-01-01"),
        }));

        Assert.NotEmpty(errors);
    }

    [Fact]
    public async Task ComputeEvaluation_ScoresTheReceiptsOfThePeriod()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);

        var dto = await _harness.Send(new ComputeSupplierEvaluationCommand(supplier.Id, new ProcurementPeriodInput { From = new Optional<string?>("2026-01-01"), To = new Optional<string?>("2026-12-31") }));

        Assert.Equal(supplier.Id, dto.SupplierId);
        Assert.True(SupplierRatings.IsValid(dto.OverallRating));
    }

    [Fact]
    public async Task Performance_AndSrmScorecard_ReadTheSameData()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);
        var period = new ProcurementPeriodInput { From = new Optional<string?>("2026-01-01"), To = new Optional<string?>("2026-12-31") };

        var performance = await _harness.Send(new GetSupplierPerformanceQuery(supplier.Id, period));
        var srm = await _harness.Send(new GetSupplierSrmScorecardQuery(supplier.Id, period));

        Assert.Equal(1, performance.ReceiptLines);
        Assert.NotNull(srm);
    }

    [Fact]
    public async Task Scorecard_IsCreatedOnceAndFallsBackToTheCurrentPeriod()
    {
        var supplier = _harness.AddSupplier();

        var first = await _harness.Send(new GetSupplierScorecardQuery(supplier.Id, "2026", "2"));
        var again = await _harness.Send(new GetSupplierScorecardQuery(supplier.Id, "2026", "2"));
        var current = await _harness.Send(new GetSupplierScorecardQuery(supplier.Id));

        Assert.Equal(first.Id, again.Id);
        Assert.Equal((2026, 4), (current.Year, current.Quarter));
    }

    [Fact]
    public async Task Settings_AreCreatedLazilyUpdatedAndExposeTheTolerances()
    {
        var initial = await _harness.Send(new GetProcurementSettingsQuery());

        var updated = await _harness.Send(new UpdateProcurementSettingsCommand(new ProcurementSettingsInput
        {
            PriceTolerancePercent = new Optional<decimal?>(4m),
            BudgetEnforcementPolicy = new Optional<string?>("hard_block"),
        }));
        var service = _harness.Service<ProcurementSettingsService>();
        var price = await service.PriceToleranceAsync(null, CancellationToken.None);
        var over = await service.OverReceiptToleranceAsync(null, CancellationToken.None);

        Assert.Equal(("warning", "0.00"), (initial.BudgetEnforcementPolicy, initial.PriceTolerancePercent));
        Assert.Equal(("hard_block", "4.00"), (updated.BudgetEnforcementPolicy, updated.PriceTolerancePercent));
        Assert.Equal(4m, price.Percent);
        Assert.Equal(0m, over);
    }

    [Fact]
    public async Task SettingsValidator_RejectsBadValues()
    {
        var errors = await _harness.ValidateAsync(new UpdateProcurementSettingsCommand(new ProcurementSettingsInput
        {
            PriceTolerancePercent = new Optional<decimal?>(101m),
            BudgetEnforcementPolicy = new Optional<string?>("x"),
            NcrPenaltyMinor = new Optional<int?>(-1),
        }));

        Assert.Contains("price_tolerance_percent", errors.Keys);
        Assert.Contains("budget_enforcement_policy", errors.Keys);
        Assert.Contains("ncr_penalty_minor", errors.Keys);
    }

    [Fact]
    public void CommonHelpers_BehaveLikeTheLaravelOnes()
    {
        Assert.Equal(2.35m, ProcurementDecimal.Round(2.345m));
        Assert.Equal(50m, ProcurementDecimal.PercentOf(1m, 2m));
        Assert.Equal(0m, ProcurementDecimal.PercentOf(1m, 0m));
        Assert.Equal("1.50", ProcurementDecimal.Text(1.5m));
        Assert.Null(ProcurementDecimal.Text(null));
        Assert.Null(ProcurementInputs.Text("  "));
        Assert.Equal("a", ProcurementInputs.Text(" a "));
        Assert.Equal(new DateOnly(2026, 1, 2), ProcurementInputs.StrictDay("2026-01-02"));
        Assert.Null(ProcurementInputs.StrictDay("2026-1-2"));
        Assert.True(ProcurementInputs.HasAtMostTwoDecimals(1.25m));
        Assert.False(ProcurementInputs.HasAtMostTwoDecimals(1.255m));
        Assert.Equal(12, ProcurementInputs.WholeNumber("12"));
        Assert.Null(ProcurementInputs.WholeNumber("1.5"));
    }

    [Fact]
    public void Period_DefaultsToTheYearToDate()
    {
        var period = ProcurementPeriod.Resolve(new ProcurementPeriodInput(), new DateOnly(2026, 12, 1));

        Assert.Equal(("2026-01-01", "2026-12-01"), (period.FromText(), period.ToText()));
    }

    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("supplier_not_found", ProcurementErrors.SupplierMissing().Code);
        Assert.Equal("supplier_locked", ProcurementErrors.SupplierIsLocked().Code);
        Assert.Contains("qualification_status", ProcurementErrors.MandatoryDocumentExpired().Errors.Keys);
    }

    [Fact]
    public async Task NullSources_ReportNothing()
    {
        var ncr = await new NoSupplierNcrSource().CountAsync(Guid.NewGuid(), new ProcurementPeriod(new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 1)), CancellationToken.None);
        var match = await new NoSupplierInvoiceMatchSource().SummarizeAsync(Guid.NewGuid(), new ProcurementPeriod(new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 1)), CancellationToken.None);

        Assert.NotNull(ncr);
        Assert.NotNull(match);
    }
}
