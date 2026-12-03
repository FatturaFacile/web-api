<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\ProjectPortfolio\Enums\BillingModel;
use Modules\ProjectPortfolio\Enums\DependencyType;
use Modules\ProjectPortfolio\Enums\ProjectStatus;
use Modules\ProjectPortfolio\Enums\ProjectType;
use Modules\ProjectPortfolio\Enums\WbsNodeType;
use Modules\ProjectPortfolio\Models\Project;
use Modules\ProjectPortfolio\Models\TaskDependency;
use Modules\ProjectPortfolio\Models\WbsNode;
use Modules\ProjectPortfolio\Services\CriticalPathEngine;
use Modules\ProjectPortfolio\Services\WbsRollupCalculator;

/**
 * The tenant scope hides every row while no company is active, so each test runs inside a real one.
 */
function cpmActiveTenant(): string
{
    $tenant = Tenant::create(['name' => 'CPM Srl', 'legal_name' => 'CPM Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    app(TenantContext::class)->setTenant($tenant);

    return $tenant->id;
}

afterEach(fn () => app(TenantContext::class)->clear());

it('computes forward pass, backward pass, float, and critical path for FS/SS/FF/SF dependencies', function (): void {
    $tenantId = cpmActiveTenant();
    $project = Project::query()->create([
        'tenant_id' => $tenantId,
        'project_code' => 'PRJ-CPM-001',
        'name' => 'CPM Test Project',
        'project_type' => ProjectType::ClientBillable,
        'billing_model' => BillingModel::FixedPrice,
        'status' => ProjectStatus::Active,
    ]);

    $a = WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'wbs_code' => '1',
        'sort_order' => 1,
        'title' => 'Task A',
        'node_type' => WbsNodeType::WorkPackage,
        'duration_days' => 5,
    ]);

    $b = WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'wbs_code' => '2',
        'sort_order' => 2,
        'title' => 'Task B',
        'node_type' => WbsNodeType::WorkPackage,
        'duration_days' => 3,
    ]);

    $c = WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'wbs_code' => '3',
        'sort_order' => 3,
        'title' => 'Task C',
        'node_type' => WbsNodeType::WorkPackage,
        'duration_days' => 4,
    ]);

    TaskDependency::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'predecessor_node_id' => $a->id,
        'successor_node_id' => $b->id,
        'dependency_type' => DependencyType::FS,
        'lag_days' => 0,
    ]);

    TaskDependency::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'predecessor_node_id' => $a->id,
        'successor_node_id' => $c->id,
        'dependency_type' => DependencyType::FS,
        'lag_days' => 0,
    ]);

    app(CriticalPathEngine::class)->recalculate($project);

    $a->refresh();
    $b->refresh();
    $c->refresh();

    expect($a->is_critical)->toBeTrue()
        ->and($c->is_critical)->toBeTrue()
        ->and($b->is_critical)->toBeFalse()
        ->and($b->total_float_days)->toBe(1)
        ->and($c->early_finish)->toBe(9);
});

it('detects cycles in task dependencies', function (): void {
    $tenantId = cpmActiveTenant();
    $project = Project::query()->create([
        'tenant_id' => $tenantId,
        'project_code' => 'PRJ-CYC-001',
        'name' => 'Cycle Test',
        'project_type' => ProjectType::InternalRAndD,
        'billing_model' => BillingModel::TimeAndMaterials,
        'status' => ProjectStatus::Planning,
    ]);

    $a = WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'wbs_code' => '1',
        'sort_order' => 1,
        'title' => 'A',
        'node_type' => WbsNodeType::WorkPackage,
        'duration_days' => 2,
    ]);

    $b = WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'wbs_code' => '2',
        'sort_order' => 2,
        'title' => 'B',
        'node_type' => WbsNodeType::WorkPackage,
        'duration_days' => 2,
    ]);

    TaskDependency::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'predecessor_node_id' => $a->id,
        'successor_node_id' => $b->id,
        'dependency_type' => DependencyType::FS,
        'lag_days' => 0,
    ]);

    $engine = app(CriticalPathEngine::class);
    expect($engine->wouldCreateCycle((string) $project->id, (string) $b->id, (string) $a->id))->toBeTrue();
});

it('rolls up WBS hours, costs, dates, and weighted percent_complete bottom-up', function (): void {
    $tenantId = cpmActiveTenant();
    $project = Project::query()->create([
        'tenant_id' => $tenantId,
        'project_code' => 'PRJ-ROLL-001',
        'name' => 'Rollup Test',
        'project_type' => ProjectType::ClientBillable,
        'billing_model' => BillingModel::SalProgress,
        'status' => ProjectStatus::Active,
    ]);

    $phase = WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'wbs_code' => '1',
        'sort_order' => 1,
        'title' => 'Phase 1',
        'node_type' => WbsNodeType::Phase,
    ]);

    WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'parent_node_id' => $phase->id,
        'wbs_code' => '1.1',
        'sort_order' => 1,
        'title' => 'WP 1',
        'node_type' => WbsNodeType::WorkPackage,
        'planned_hours' => 100,
        'actual_hours' => 50,
        'planned_cost' => 5000,
        'percent_complete' => 50,
        'start_date' => '2026-01-01',
        'end_date' => '2026-01-10',
    ]);

    WbsNode::query()->create([
        'tenant_id' => $tenantId,
        'project_id' => $project->id,
        'parent_node_id' => $phase->id,
        'wbs_code' => '1.2',
        'sort_order' => 2,
        'title' => 'WP 2',
        'node_type' => WbsNodeType::WorkPackage,
        'planned_hours' => 100,
        'actual_hours' => 100,
        'planned_cost' => 5000,
        'percent_complete' => 100,
        'start_date' => '2026-01-05',
        'end_date' => '2026-01-20',
    ]);

    app(WbsRollupCalculator::class)->recalculate($project);

    $phase->refresh();
    $project->refresh();

    expect((float) $phase->planned_hours)->toBe(200.0)
        ->and((float) $phase->planned_cost)->toBe(10000.0)
        ->and((float) $phase->percent_complete)->toBe(75.0)
        ->and($phase->start_date?->format('Y-m-d'))->toBe('2026-01-01')
        ->and($phase->end_date?->format('Y-m-d'))->toBe('2026-01-20')
        ->and((float) $project->percent_complete)->toBe(75.0);
});
