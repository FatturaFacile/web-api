<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Quality\Models\QmsInstrument;
use Modules\Quality\Models\QmsNonconformity;

uses(RefreshDatabase::class);

afterEach(fn () => app(TenantContext::class)->clear());

function area10Member(Tenant $tenant, string $role = 'owner'): User
{
    $user = User::create(['name' => 'Area10 '.Str::random(4), 'email' => Str::random(10).'@area10-test.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'it']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function area10Tenant(string $name): Tenant
{
    return Tenant::create(['name' => $name.' '.Str::random(4), 'legal_name' => $name.' Srl', 'country' => 'CH', 'default_currency' => 'CHF']);
}

it('returns the quality and maintenance indicators of the active company only', function (): void {
    $this->travelTo('2027-12-02 09:00:00');
    $tenant = area10Tenant('Area10 Uno');
    $other = area10Tenant('Area10 Due');
    app(TenantContext::class)->setTenant($tenant);
    Sanctum::actingAs(area10Member($tenant));

    QmsInstrument::create(['tenant_id' => $tenant->id, 'code' => 'CAL-1', 'name' => 'Calibro', 'status' => 'active', 'next_due_on' => '2027-11-01']);
    QmsInstrument::create(['tenant_id' => $other->id, 'code' => 'CAL-9', 'name' => 'Altro', 'status' => 'active', 'next_due_on' => '2027-11-01']);
    QmsNonconformity::create(['tenant_id' => $tenant->id, 'number' => 'NC-2027-0001', 'title' => 'Difetto', 'source' => 'internal', 'severity' => 'critical', 'status' => 'open', 'detected_at' => '2027-12-01']);

    $response = $this->withHeaders(['Accept' => 'application/json', 'X-Tenant-Id' => (string) $tenant->id])->getJson('/api/v1/quality/area10/dashboard');

    $response->assertOk()
        ->assertJsonPath('data.as_of', '2027-12-02')
        ->assertJsonPath('data.qms.overdue_calibrations', 1)
        ->assertJsonPath('data.qms.open_ncr_by_severity.critical', 1)
        ->assertJsonPath('data.alerts.overdue_calibrations.0.code', 'CAL-1')
        ->assertJsonStructure(['data' => ['qms' => ['fpy_percent', 'copq', 'on_time_closure_rate'], 'eam' => ['pm_compliance_percent', 'mttr_hours', 'mtbf_days', 'open_breakdown_work_orders', 'total_maintenance_cost'], 'alerts' => ['overdue_capa', 'upcoming_preventive']]]);
});

it('requires authentication', function (): void {
    $this->getJson('/api/v1/quality/area10/dashboard')->assertUnauthorized();
});
