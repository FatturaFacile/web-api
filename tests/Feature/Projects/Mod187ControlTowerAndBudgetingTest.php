<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\LazilyRefreshDatabase;
use Illuminate\Support\Str;
use Modules\Projects\Commands\CalculateProjectEacAndYearEndWipValuationCommand;
use Modules\Projects\Commands\CheckProjectBudgetAvailabilityOnPurchaseOrderCommand;
use Modules\Projects\Enums\PoDerogationStatus;
use Modules\Projects\Enums\ProjectCostCategory;
use Modules\Projects\Enums\ProjectWipMethod;
use Modules\Projects\Models\ProjectBaselineBudgetAndRevision;
use Modules\Projects\Models\ProjectBaselineWbsCostLine;
use Modules\Projects\Models\ProjectPoBudgetDerogation;
use Modules\Projects\Queries\GetProjectControlTowerQuery;
use Modules\Projects\Queries\GetProjectEarnedValueSCurveQuery;
use Modules\Projects\Services\RealtimeCostReclassificationService;

uses(LazilyRefreshDatabase::class);

it('reclassifies PO -> DDT -> Supplier Invoice -> Timesheet with zero double counting', function (): void {
    $tenantId = (string) Str::uuid();
    $projectId = (string) Str::uuid();
    $wbsNodeId = (string) Str::uuid();

    $service = app(RealtimeCostReclassificationService::class);

    // 1. PO issuance: +10,000 Committed
    $record = $service->recordPurchaseOrderCommitment($tenantId, $projectId, $wbsNodeId, ProjectCostCategory::Materials, 10000.0);
    expect($record->totalExposure())->toBe(10000.0);

    // 2. Goods Receipt (DDT): 6,000 shifts from Committed to Accrued
    $record = $service->reclassifyGoodsReceiptToAccrual($tenantId, $projectId, $wbsNodeId, ProjectCostCategory::Materials, 6000.0);
    expect((float) $record->committed_uninvoiced_amount)->toBe(4000.0)
        ->and((float) $record->received_uninvoiced_accrual_amount)->toBe(6000.0)
        ->and($record->totalExposure())->toBe(10000.0);

    // 3. Supplier Invoice: 6,000 shifts from Accrued to Actual
    $record = $service->reclassifySupplierInvoiceToActual($tenantId, $projectId, $wbsNodeId, ProjectCostCategory::Materials, 6000.0);
    expect((float) $record->received_uninvoiced_accrual_amount)->toBe(0.0)
        ->and((float) $record->actual_invoiced_or_labor_amount)->toBe(6000.0)
        ->and($record->totalExposure())->toBe(10000.0);

    // 4. Approved Timesheet: +2,500 Actual InternalLabor
    $labor = $service->recordApprovedTimesheetLabor($tenantId, $projectId, $wbsNodeId, 2500.0);
    expect((float) $labor->actual_invoiced_or_labor_amount)->toBe(2500.0);
});

it('blocks out-of-budget POs in status blocked_budget_overrun and creates derogation', function (): void {
    $tenantId = (string) Str::uuid();
    $projectId = (string) Str::uuid();
    $wbsNodeId = (string) Str::uuid();
    $poId = (string) Str::uuid();

    $budget = ProjectBaselineBudgetAndRevision::query()->create([
        'id' => (string) Str::uuid(),
        'tenant_id' => $tenantId,
        'project_id' => $projectId,
        'version_number' => 0,
        'contracted_revenue_amount' => '150000.0000',
        'target_gross_margin_pct' => '25.0000',
        'tolerance_pct' => '5.0000',
        'wip_method' => ProjectWipMethod::PocCostToCost->value,
        'status' => 'locked',
        'locked_at' => now(),
    ]);

    ProjectBaselineWbsCostLine::query()->create([
        'id' => (string) Str::uuid(),
        'tenant_id' => $tenantId,
        'baseline_budget_id' => $budget->id,
        'wbs_node_id' => $wbsNodeId,
        'cost_category' => ProjectCostCategory::Materials->value,
        'budgeted_qty' => '10.0000',
        'budgeted_unit_cost' => '1000.0000',
        'total_baseline_cost' => '10000.0000',
        'approved_variations' => '0.0000',
        'revised_budget' => '10000.0000',
    ]);

    $check = app(CheckProjectBudgetAvailabilityOnPurchaseOrderCommand::class);
    $result = $check->execute($tenantId, $projectId, $wbsNodeId, $poId, ProjectCostCategory::Materials, 12000.0);

    expect($result['allowed'])->toBeFalse()
        ->and($result['status'])->toBe('blocked_budget_overrun')
        ->and($result['overrun_amount'])->toBe(1500.0)
        ->and($result['derogation_id'])->not->toBeNull();

    $derogation = ProjectPoBudgetDerogation::query()->find($result['derogation_id']);
    expect($derogation?->status)->toBe(PoDerogationStatus::Pending);
});

it('computes EAC, triggers CFO red alert on onerous contracts, and returns control tower & S-curve', function (): void {
    $tenantId = (string) Str::uuid();
    $projectId = (string) Str::uuid();
    $wbsNodeId = (string) Str::uuid();

    $budget = ProjectBaselineBudgetAndRevision::query()->create([
        'id' => (string) Str::uuid(),
        'tenant_id' => $tenantId,
        'project_id' => $projectId,
        'version_number' => 0,
        'contracted_revenue_amount' => '100000.0000',
        'target_gross_margin_pct' => '20.0000',
        'tolerance_pct' => '0.0000',
        'wip_method' => ProjectWipMethod::PocCostToCost->value,
        'status' => 'locked',
        'locked_at' => now(),
    ]);

    ProjectBaselineWbsCostLine::query()->create([
        'id' => (string) Str::uuid(),
        'tenant_id' => $tenantId,
        'baseline_budget_id' => $budget->id,
        'wbs_node_id' => $wbsNodeId,
        'cost_category' => ProjectCostCategory::ExternalServices->value,
        'budgeted_qty' => '1.0000',
        'budgeted_unit_cost' => '80000.0000',
        'total_baseline_cost' => '80000.0000',
        'approved_variations' => '0.0000',
        'revised_budget' => '80000.0000',
        'manual_etc_override' => '60000.0000',
    ]);

    app(RealtimeCostReclassificationService::class)
        ->reclassifySupplierInvoiceToActual($tenantId, $projectId, $wbsNodeId, ProjectCostCategory::ExternalServices, 50000.0);

    $valuation = app(CalculateProjectEacAndYearEndWipValuationCommand::class)->execute(
        tenantId: $tenantId,
        projectId: $projectId,
        countryCode: 'CH',
        asOfDate: '2026-12-31',
        pvBcws: 45000.0,
        evBcwp: 40000.0,
        billedToDate: 30000.0,
    );

    expect((float) $valuation->eac)->toBe(110000.0)
        ->and($valuation->cfo_red_alert_triggered)->toBeTrue()
        ->and((float) $valuation->onerous_contract_loss_provision_amount)->toBe(10000.0);

    $tower = app(GetProjectControlTowerQuery::class)->execute($tenantId, $projectId);
    expect($tower['kpis']['cfo_red_alert'])->toBeTrue();

    $curve = app(GetProjectEarnedValueSCurveQuery::class)->execute($tenantId, $projectId);
    expect($curve)->toHaveCount(1);
});
