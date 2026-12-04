<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Testing\PendingCommand;
use Modules\AssetManagement\Contracts\MaintenanceManagementServiceInterface;
use Modules\AssetManagement\Models\MaintenanceWorkOrder;

require_once __DIR__.'/QualityMaintenanceSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    qmcSetUp($this);
    $this->asset = qmcAsset($this, ['name' => 'Press']);
    $this->assetId = (string) $this->asset->id;
});

/**
 * Runs the command for the company of the test and restores the tenant context the command moved.
 *
 * @param  array<string, mixed>  $options
 */
function qmcProcess(object $test, array $options = []): PendingCommand
{
    return $test->artisan('qmc:process-schedules', ['--tenant' => (string) $test->tenant->id] + $options);
}

function qmcRestoreContext(object $test): void
{
    app(TenantContext::class)->setTenant($test->tenant);
}

/**
 * A plan due by date, a plan due by meter, a plan that is not due yet and an inactive plan that is due.
 *
 * @return array<string, array<string, mixed>>
 */
function qmcSchedulePlans(object $test): array
{
    $test->postJson(QMC_API.'/assets/'.$test->assetId.'/meter', ['operating_hours' => 100])->assertOk();

    $plans = [
        'time' => qmcMaintenancePlan($test, $test->assetId, ['name' => 'Due by date', 'next_due_date' => now()->subDay()->toDateString()]),
        'meter' => qmcMaintenancePlan($test, $test->assetId, ['name' => 'Due by meter', 'trigger_type' => 'meter', 'meter_code' => 'hours', 'meter_interval_units' => 500]),
        'later' => qmcMaintenancePlan($test, $test->assetId, ['name' => 'Not due', 'next_due_date' => now()->addDays(30)->toDateString()]),
        'inactive' => qmcMaintenancePlan($test, $test->assetId, ['name' => 'Inactive', 'next_due_date' => now()->subDay()->toDateString()]),
    ];

    $test->putJson(QMC_API.'/plans/'.$plans['inactive']['id'], ['is_active' => false])->assertOk();
    $test->postJson(QMC_API.'/assets/'.$test->assetId.'/meter', ['operating_hours' => 650])->assertOk();

    return $plans;
}

test('a dry run reports what it would open and creates nothing', function (): void {
    qmcSchedulePlans($this);

    qmcProcess($this, ['--dry-run' => true])->expectsOutputToContain('2 plans due (1 by meter), 2 work orders to create')->assertExitCode(0);
    qmcRestoreContext($this);

    expect(MaintenanceWorkOrder::query()->count())->toBe(0);
});

test('the due plans get their work order once and running the command again opens nothing', function (): void {
    $plans = qmcSchedulePlans($this);

    qmcProcess($this)->expectsOutputToContain('2 plans due (1 by meter), 2 work orders created, 0 skipped (already open), 0 failed')->assertExitCode(0);
    qmcRestoreContext($this);

    $workOrders = MaintenanceWorkOrder::query()->get();
    expect($workOrders)->toHaveCount(2)
        ->and($workOrders->pluck('plan_id')->sort()->values()->all())->toBe(collect([$plans['time']['id'], $plans['meter']['id']])->sort()->values()->all())
        ->and($workOrders->pluck('status')->unique()->all())->toBe(['scheduled']);

    // Their tasks come from the checklist of the plan and they are listed as preventive work orders.
    $this->getJson(QMC_API.'/work-orders?kind=preventive')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(QMC_API.'/plans/'.$plans['time']['id'])->assertOk()->assertJsonPath('data.has_open_work_order', true);

    qmcProcess($this)->expectsOutputToContain('2 plans due (0 by meter), 0 work orders created, 2 skipped (already open), 0 failed')->assertExitCode(0);
    qmcRestoreContext($this);

    expect(MaintenanceWorkOrder::query()->count())->toBe(2);
});

test('a plan that is completed is opened again only when it is due again', function (): void {
    $plan = qmcMaintenancePlan($this, $this->assetId, ['next_due_date' => now()->subDay()->toDateString()]);

    qmcProcess($this)->assertExitCode(0);
    qmcRestoreContext($this);
    $workOrder = MaintenanceWorkOrder::query()->where('plan_id', $plan['id'])->firstOrFail();

    qmcDoTasks($this, (string) $workOrder->id);
    $this->postJson(QMC_API.'/work-orders/'.$workOrder->id.'/start', ['stops_asset' => false])->assertOk();
    $this->postJson(QMC_API.'/work-orders/'.$workOrder->id.'/complete', ['downtime_hours' => 0])->assertOk();

    qmcProcess($this)->assertExitCode(0);
    qmcRestoreContext($this);

    expect(MaintenanceWorkOrder::query()->where('plan_id', $plan['id'])->count())->toBe(1);
});

test('a plan of an asset that cannot be maintained is counted as failed and does not stop the others', function (): void {
    $broken = qmcAsset($this, ['name' => 'Scrapped']);
    qmcMaintenancePlan($this, (string) $broken->id, ['name' => 'Plan of the scrapped asset', 'next_due_date' => now()->subDay()->toDateString()]);
    qmcMaintenancePlan($this, $this->assetId, ['name' => 'Plan of the press', 'next_due_date' => now()->subDay()->toDateString()]);
    $broken->update(['status' => 'disposed']);

    qmcProcess($this)->expectsOutputToContain('2 plans due (0 by meter), 1 work orders created, 0 skipped (already open), 1 failed')->assertExitCode(0);
    qmcRestoreContext($this);

    expect(MaintenanceWorkOrder::query()->count())->toBe(1);
});

test('the overdue calibrations are reported even when no plan is due', function (): void {
    qmcInstrument($this, 'overdue', ['code' => 'GAUGE-OLD']);
    qmcInstrument($this, 'valid');

    qmcProcess($this)->expectsOutputToContain('0 plans due (0 by meter), 0 work orders created, 0 skipped (already open), 0 failed, 1 calibrations overdue')->assertExitCode(0);
    qmcRestoreContext($this);
});

test('a company with nothing to process stays silent', function (): void {
    qmcMaintenancePlan($this, $this->assetId, ['next_due_date' => now()->addDays(30)->toDateString()]);

    qmcProcess($this)->doesntExpectOutputToContain('plans due')->assertExitCode(0);
    qmcRestoreContext($this);

    expect(MaintenanceWorkOrder::query()->count())->toBe(0);
});

test('every company is processed without the tenant option and only its own plans are opened', function (): void {
    qmcMaintenancePlan($this, $this->assetId, ['name' => 'Own due plan', 'next_due_date' => now()->subDay()->toDateString()]);

    $other = qmcOtherCompany($this);
    qmcInCompany($other['tenant'], function () use ($other): void {
        app(MaintenanceManagementServiceInterface::class)->createMaintenancePlan([
            'tenant_id' => (string) $other['tenant']->id, 'asset_id' => (string) $other['asset']->id, 'name' => 'Foreign due plan', 'frequency_days' => 30, 'next_due_date' => now()->subDay()->toDateString(),
        ]);
    });

    $this->artisan('qmc:process-schedules')->assertExitCode(0);
    qmcRestoreContext($this);

    expect(MaintenanceWorkOrder::query()->count())->toBe(1);
    expect(qmcInCompany($other['tenant'], fn () => MaintenanceWorkOrder::query()->count()))->toBe(1);
    qmcRestoreContext($this);

    // The option limits the run to one company: a second run for the first company does nothing new anywhere.
    qmcProcess($this)->assertExitCode(0);
    qmcRestoreContext($this);
    expect(MaintenanceWorkOrder::query()->count())->toBe(1);
});
