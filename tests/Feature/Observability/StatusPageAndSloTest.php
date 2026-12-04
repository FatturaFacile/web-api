<?php

declare(strict_types=1);

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Observability\Domain\Enums\StatusComponent;
use Modules\Observability\Slo\SloCalculator;
use Modules\Observability\Status\StatusDailyRollup;
use Modules\Observability\Status\StatusPageService;

require_once __DIR__.'/OpsSupport.php';

const OPS_STATUS_URL = '/api/v1/public/status';

beforeEach(function (): void {
    config(['observability.status_page.cache_seconds' => 0]);
    Cache::flush();
});

it('is public: no login, no tenant header', function (): void {
    $this->getJson(OPS_STATUS_URL)
        ->assertOk()
        ->assertJsonPath('success', true)
        ->assertJsonPath('data.overall_status', 'operational')
        ->assertJsonCount(5, 'data.components')
        ->assertJsonPath('data.components.0.key', 'core_api');
});

it('lists the five core components with a 90 day history', function (): void {
    $data = $this->getJson(OPS_STATUS_URL)->assertOk()->json('data');

    expect(array_column($data['components'], 'key'))->toBe(StatusComponent::values());
    foreach ($data['components'] as $component) {
        expect($component['history'])->toHaveCount(90)->and($component['status'])->toBe('operational');
    }
});

it('shows the stored uptime of the days that have data and grey (null) for the others', function (): void {
    DB::table('observability_status_daily')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => null, 'component' => 'core_api', 'day' => now()->subDays(3)->toDateString(), 'availability' => 99.5, 'created_at' => now(), 'updated_at' => now(),
    ]);

    $history = $this->getJson(OPS_STATUS_URL)->json('data.components.0.history');

    expect($history[86]['availability_percent'])->toBe(99.5)->and($history[0]['availability_percent'])->toBeNull();
});

it('degrades a component with a warning incident and takes it down with a critical one', function (): void {
    opsIncident(['component' => 'database', 'severity' => 'warning']);
    opsIncident(['component' => 'authentication', 'severity' => 'critical']);
    opsIncident(['component' => 'core_api', 'severity' => 'info']);

    $components = collect($this->getJson(OPS_STATUS_URL)->json('data.components'))->pluck('status', 'key');

    expect($components['database'])->toBe('degraded')
        ->and($components['authentication'])->toBe('outage')
        ->and($components['core_api'])->toBe('operational');
    $this->getJson(OPS_STATUS_URL)->assertJsonPath('data.overall_status', 'outage');
});

it('ignores resolved incidents and incidents that belong to one tenant', function (): void {
    opsIncident(['component' => 'database', 'status' => 'resolved', 'resolved_at' => now()]);
    opsIncident(['component' => 'database', 'tenant_id' => (string) Str::uuid()]);

    $this->getJson(OPS_STATUS_URL)->assertJsonPath('data.overall_status', 'operational');
});

it('reflects an outage of the SDI connector on electronic invoicing', function (): void {
    DB::table('observability_connector_statuses')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => null, 'connector_key' => 'sdi', 'status' => 'outage', 'maintenance' => false, 'uptime_24h' => 0, 'uptime_7d' => 50, 'created_at' => now(), 'updated_at' => now(),
    ]);

    $components = collect($this->getJson(OPS_STATUS_URL)->json('data.components'))->pluck('status', 'key');

    expect($components['electronic_invoicing'])->toBe('outage')->and($components['core_api'])->toBe('operational');
});

it('only exposes the incidents an administrator published, with the public wording', function (): void {
    opsIncident(['title' => 'Internal: pgbouncer saturated', 'is_public' => false]);
    opsIncident(['title' => 'Internal: pgbouncer saturated', 'is_public' => true, 'public_title' => 'Slow invoice creation', 'public_message' => 'We are working on it.', 'observed_value' => 91.5]);
    opsIncident(['is_public' => true, 'public_title' => 'Earlier outage', 'status' => 'resolved', 'resolved_at' => now()->subDays(2), 'opened_at' => now()->subDays(2)->subHour()]);
    opsIncident(['is_public' => true, 'public_title' => 'Ancient outage', 'status' => 'resolved', 'resolved_at' => now()->subDays(200), 'opened_at' => now()->subDays(200)->subHour()]);

    $response = $this->getJson(OPS_STATUS_URL)->assertOk();
    $incidents = $response->json('data.incidents');

    expect($incidents['active'])->toHaveCount(1)
        ->and($incidents['active'][0]['title'])->toBe('Slow invoice creation')
        ->and($incidents['active'][0]['message'])->toBe('We are working on it.')
        ->and($incidents['recent'])->toHaveCount(1)
        ->and($incidents['recent'][0]['title'])->toBe('Earlier outage');

    // No internal detail leaks: neither metric names, values, thresholds nor tenant ids.
    $body = $response->getContent();
    expect($body)->not->toContain('pgbouncer')->not->toContain('observed_value')->not->toContain('http_error_rate')->not->toContain('tenant_id');
});

it('announces active and upcoming maintenance and marks the affected component', function (): void {
    DB::table('observability_maintenance_windows')->insert([
        ['id' => (string) Str::uuid7(), 'tenant_id' => null, 'title' => 'DB upgrade', 'message' => 'Short break', 'components' => json_encode(['database']), 'starts_at' => now()->subMinutes(10), 'ends_at' => now()->addMinutes(20), 'created_at' => now(), 'updated_at' => now()],
        ['id' => (string) Str::uuid7(), 'tenant_id' => null, 'title' => 'Next week', 'message' => null, 'components' => json_encode([]), 'starts_at' => now()->addDays(7), 'ends_at' => now()->addDays(7)->addHour(), 'created_at' => now(), 'updated_at' => now()],
        ['id' => (string) Str::uuid7(), 'tenant_id' => null, 'title' => 'Past', 'message' => null, 'components' => json_encode([]), 'starts_at' => now()->subDays(2), 'ends_at' => now()->subDays(2)->addHour(), 'created_at' => now(), 'updated_at' => now()],
    ]);

    $data = $this->getJson(OPS_STATUS_URL)->json('data');
    $components = collect($data['components'])->pluck('status', 'key');

    expect($data['maintenance']['active'])->toHaveCount(1)
        ->and($data['maintenance']['active'][0]['title'])->toBe('DB upgrade')
        ->and($data['maintenance']['upcoming'])->toHaveCount(1)
        ->and($components['database'])->toBe('maintenance')
        ->and($components['core_api'])->toBe('operational')
        ->and($data['overall_status'])->toBe('maintenance');
});

it('caches the page and drops the cache when an incident is published', function (): void {
    config(['observability.status_page.cache_seconds' => 300]);
    obsPlatformAdmin();
    $incident = opsIncident();

    $this->getJson(OPS_STATUS_URL)->assertJsonCount(0, 'data.incidents.active');
    expect(Cache::has(StatusPageService::CACHE_KEY))->toBeTrue();

    $this->putJson(OBS_ADMIN_API.'/incidents/'.$incident.'/publication', ['public' => true, 'title' => 'Visible now'])->assertOk();

    expect(Cache::has(StatusPageService::CACHE_KEY))->toBeFalse();
    $this->getJson(OPS_STATUS_URL)->assertJsonCount(1, 'data.incidents.active');
});

it('rate limits the public endpoint', function (): void {
    foreach (range(1, 60) as $i) {
        $this->getJson(OPS_STATUS_URL)->assertOk();
    }

    $this->getJson(OPS_STATUS_URL)->assertStatus(429);
});

it('rolls up the availability of today for every component with data', function (): void {
    opsTrafficWindow(errors: 10);

    $written = app(StatusDailyRollup::class)->record();

    expect($written)->toBeGreaterThan(0);
    $row = DB::table('observability_status_daily')->where('component', 'core_api')->first();
    expect((float) $row->availability)->toBe(99.0);

    // Recomputed in place, not duplicated.
    app(StatusDailyRollup::class)->record();
    expect(DB::table('observability_status_daily')->where('component', 'core_api')->count())->toBe(1);
});

it('computes availability, latency compliance and the error budget of the API', function (): void {
    opsTrafficWindow(errors: 1);

    $report = app(SloCalculator::class)->forComponent(StatusComponent::CoreApi);

    expect($report['availability_percent'])->toBe(99.9)
        ->and($report['objective']['availability_target'])->toBe(99.9)
        ->and($report['latency_compliance_percent'])->toBeGreaterThan(90.0)
        ->and($report['error_budget']['remaining_percent'])->toBeGreaterThanOrEqual(0.0)
        ->and($report['status'])->toBeIn(['meeting', 'at_risk']);
});

it('marks an objective as breached and exhausts the budget when availability falls below target', function (): void {
    opsTrafficWindow(errors: 100);

    $report = app(SloCalculator::class)->forComponent(StatusComponent::CoreApi);

    expect($report['availability_percent'])->toBe(90.0)
        ->and($report['status'])->toBe('breached')
        ->and($report['error_budget']['remaining_percent'])->toBe(0.0)
        ->and($report['error_budget']['remaining_minutes'])->toBe(0.0);
});

it('has no data, and no verdict, without snapshots', function (): void {
    $report = app(SloCalculator::class)->forComponent(StatusComponent::Database);

    expect($report['status'])->toBe('no_data')->and($report['availability_percent'])->toBeNull();
});

it('takes the availability of the database from the health probe', function (): void {
    foreach ([true, true, true, false] as $minute => $healthy) {
        opsSnapshot(['db_healthy' => $healthy, 'recorded_at' => now()->subMinutes(10 - $minute)]);
    }

    expect(app(SloCalculator::class)->availability(StatusComponent::Database, now()->subDay(), now()))->toBe(75.0);
});

it('takes the availability of the workers from the failed job ratio and of invoicing from the SDI probes', function (): void {
    opsSnapshot(['recorded_at' => now()->subMinutes(5), 'jobs_total' => 0, 'jobs_failed_total' => 0]);
    opsSnapshot(['jobs_total' => 200, 'jobs_failed_total' => 2]);

    foreach ([true, true, true, false] as $ok) {
        DB::table('observability_connector_checks')->insert([
            'id' => (string) Str::uuid7(), 'tenant_id' => null, 'connector_key' => 'sdi', 'ok' => $ok, 'http_status' => $ok ? 200 : 500, 'latency_ms' => 400, 'checked_at' => now()->subMinutes(2)->format('Y-m-d H:i:s.u'),
        ]);
    }

    $slo = app(SloCalculator::class);

    expect($slo->availability(StatusComponent::BackgroundWorkers, now()->subDay(), now()))->toBe(99.0)
        ->and($slo->availability(StatusComponent::ElectronicInvoicing, now()->subDay(), now()))->toBe(75.0)
        ->and($slo->latencyCompliance(StatusComponent::ElectronicInvoicing, now()->subDay(), now(), 500))->toBe(100.0);
});

it('serves the SLO report and updates the objectives of a component', function (): void {
    obsPlatformAdmin();
    opsTrafficWindow(errors: 0);

    $report = $this->getJson(OBS_ADMIN_API.'/slo')->assertOk()->assertJsonCount(5, 'data')->json('data');
    expect(collect($report)->firstWhere('component', 'core_api')['objective']['availability_target'])->toBe(99.9);

    $this->putJson(OBS_ADMIN_API.'/slo/core_api', ['availability_target' => 99.99, 'latency_target_ms' => 300, 'latency_compliance_target' => 99, 'window_days' => 7])
        ->assertOk()
        ->assertJsonPath('data.objective.availability_target', 99.99)
        ->assertJsonPath('data.objective.window_days', 7);

    $this->putJson(OBS_ADMIN_API.'/slo/core_api', ['availability_target' => 99.5, 'latency_target_ms' => 300, 'latency_compliance_target' => 99, 'window_days' => 7])->assertOk();
    expect(DB::table('observability_slo_objectives')->where('component', 'core_api')->count())->toBe(1);

    $this->putJson(OBS_ADMIN_API.'/slo/moon_base', ['availability_target' => 99.5, 'latency_target_ms' => 300, 'latency_compliance_target' => 99, 'window_days' => 7])->assertNotFound();
    $this->putJson(OBS_ADMIN_API.'/slo/core_api', ['availability_target' => 20, 'latency_target_ms' => 0, 'latency_compliance_target' => 120, 'window_days' => 400])->assertUnprocessable();
});
