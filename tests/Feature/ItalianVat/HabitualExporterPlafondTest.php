<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\LazilyRefreshDatabase;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\ItalianVat\Events\PlafondExceeded;
use Modules\ItalianVat\Services\HabitualExporterPlafondService;
use Modules\ItalianVat\Services\VatRegisterService;
use Modules\ItalianVat\Services\VatSectionService;

uses(LazilyRefreshDatabase::class);

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @return array{0: Tenant, 1: User}
 */
function plafondTenant(): array
{
    $tenant = Tenant::factory()->create(['vat_number' => 'IT00743110157', 'fiscal_code' => '00743110157']);
    $user = User::factory()->create();
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => 'accountant', 'permissions' => json_encode([])]);
    Sanctum::actingAs($user);
    test()->withHeader('X-Tenant-Id', (string) $tenant->id);
    app(TenantContext::class)->setTenant($tenant);

    return [$tenant, $user];
}

/**
 * Records a line without VAT in the first sectional of the register.
 */
function plafondEntry(Tenant $tenant, string $register, string $date, string $amount, string $nature, string $kind = 'ordinary'): void
{
    $sections = app(VatSectionService::class);
    $sections->ensureDefaults((string) $tenant->id);
    $section = $sections->list((string) $tenant->id)->firstWhere('register_type', $register);

    app(VatRegisterService::class)->record((string) $tenant->id, null, [
        'section_id' => $section->id,
        'entry_date' => $date,
        'document_number' => 'D-'.Str::random(6),
        'document_kind' => $kind,
        'taxable_amount' => $amount,
        'vat_rate' => 0,
        'vat_amount' => 0,
        'vat_nature' => $nature,
    ]);
}

it('computes the plafond of a calendar year from the export turnover of the previous year', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2025-03-10', '100000.00', 'N3.1');
    plafondEntry($tenant, 'sales', '2025-09-10', '20000.00', 'N3.2');
    plafondEntry($tenant, 'sales', '2025-09-11', '5000.00', 'N3.5');   // sale to another exporter: not an export
    plafondEntry($tenant, 'sales', '2024-12-31', '9999.00', 'N3.1');   // before the reference year
    plafondEntry($tenant, 'sales', '2026-01-02', '7777.00', 'N3.1');   // after the reference year
    plafondEntry($tenant, 'purchases', '2026-02-10', '30000.00', 'N3.5');
    plafondEntry($tenant, 'purchases', '2026-02-11', '5000.00', 'N4');   // other nature: not under a declaration of intent

    $result = app(HabitualExporterPlafondService::class)->assess((string) $tenant->id, 'calendar_year', CarbonImmutable::parse('2026-06-30'));

    expect($result['export_turnover'])->toBe('120000.00')
        ->and($result['plafond'])->toBe('120000.00')
        ->and($result['used'])->toBe('30000.00')
        ->and($result['residual'])->toBe('90000.00')
        ->and($result['usage_percentage'])->toBe('25.00')
        ->and($result['status'])->toBe('ok')
        ->and($result['exceeded'])->toBeFalse()
        ->and($result['reference_period'])->toBe(['from' => '2025-01-01', 'to' => '2025-12-31'])
        ->and($result['period_key'])->toBe('Y2026');
});

it('flags warning at 80 percent, exhausted at the plafond and exceeded one cent above it', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2025-05-01', '100000.00', 'N3.1');
    $service = app(HabitualExporterPlafondService::class);
    $asOf = CarbonImmutable::parse('2026-12-31');

    plafondEntry($tenant, 'purchases', '2026-03-01', '79999.99', 'N3.5');
    expect($service->assess((string) $tenant->id, 'calendar_year', $asOf)['status'])->toBe('ok');

    plafondEntry($tenant, 'purchases', '2026-03-02', '0.01', 'N3.5');
    expect($service->assess((string) $tenant->id, 'calendar_year', $asOf)['status'])->toBe('warning');

    plafondEntry($tenant, 'purchases', '2026-04-01', '20000.00', 'N3.5');
    $exhausted = $service->assess((string) $tenant->id, 'calendar_year', $asOf);
    expect($exhausted['status'])->toBe('exhausted')->and($exhausted['exceeded'])->toBeFalse()->and($exhausted['residual'])->toBe('0.00');

    plafondEntry($tenant, 'purchases', '2026-04-02', '0.01', 'N3.5');
    $exceeded = $service->assess((string) $tenant->id, 'calendar_year', $asOf);
    expect($exceeded['status'])->toBe('exceeded')
        ->and($exceeded['exceeded'])->toBeTrue()
        ->and($exceeded['excess'])->toBe('0.01')
        ->and($exceeded['regularization_deadline'])->toBe('2027-01-15');
});

it('starts a new year from the turnover of the year that just closed', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2026-05-01', '50000.00', 'N3.1');
    plafondEntry($tenant, 'purchases', '2026-06-01', '40000.00', 'N3.5');
    $service = app(HabitualExporterPlafondService::class);

    $lastDay = $service->assess((string) $tenant->id, 'calendar_year', CarbonImmutable::parse('2026-12-31'));
    $firstDay = $service->assess((string) $tenant->id, 'calendar_year', CarbonImmutable::parse('2027-01-01'));

    // 2026: no turnover in 2025, so the 40000 bought is already above a plafond of zero.
    expect($lastDay['plafond'])->toBe('0.00')->and($lastDay['exceeded'])->toBeTrue()
        // 2027: plafond of 50000, purchases of the new year start from zero.
        ->and($firstDay['plafond'])->toBe('50000.00')
        ->and($firstDay['used'])->toBe('0.00')
        ->and($firstDay['exceeded'])->toBeFalse()
        ->and($firstDay['period_key'])->toBe('Y2027');
});

it('computes the mobile twelve months plafond on the whole months before the month of the date', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2025-06-30', '11111.00', 'N3.1');   // one day before the window
    plafondEntry($tenant, 'sales', '2025-07-01', '40000.00', 'N3.1');   // first day of the window
    plafondEntry($tenant, 'sales', '2026-06-30', '10000.00', 'N3.1');   // last day of the window
    plafondEntry($tenant, 'sales', '2026-07-01', '8888.00', 'N3.1');    // month of the date: not in the turnover
    plafondEntry($tenant, 'purchases', '2025-07-31', '3333.00', 'N3.5');  // before the usage window
    plafondEntry($tenant, 'purchases', '2025-08-01', '20000.00', 'N3.5'); // first day of the usage window
    plafondEntry($tenant, 'purchases', '2026-07-31', '5000.00', 'N3.5');  // last day of the usage window

    $result = app(HabitualExporterPlafondService::class)->assess((string) $tenant->id, 'mobile_12_months', CarbonImmutable::parse('2026-07-10'));

    expect($result['reference_period'])->toBe(['from' => '2025-07-01', 'to' => '2026-06-30'])
        ->and($result['usage_period'])->toBe(['from' => '2025-08-01', 'to' => '2026-07-31'])
        ->and($result['plafond'])->toBe('50000.00')
        ->and($result['used'])->toBe('25000.00')
        ->and($result['residual'])->toBe('25000.00')
        ->and($result['period_key'])->toBe('M2026-07');
});

it('never counts the register of another tenant and subtracts credit notes from the turnover', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2025-03-10', '100000.00', 'N3.1');
    plafondEntry($tenant, 'sales', '2025-04-10', '10000.00', 'N3.1', 'credit_note');

    $other = Tenant::factory()->create();
    plafondEntry($other, 'sales', '2025-03-10', '999999.00', 'N3.1');

    $result = app(HabitualExporterPlafondService::class)->assess((string) $tenant->id, 'calendar_year', CarbonImmutable::parse('2026-02-01'));

    expect($result['plafond'])->toBe('90000.00');
});

it('raises the splafonamento event once per period evaluation and prepares a single TD21 draft for the excess', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2025-05-01', '10000.00', 'N3.1');
    plafondEntry($tenant, 'purchases', '2026-03-01', '12500.00', 'N3.5');
    $service = app(HabitualExporterPlafondService::class);

    $service->evaluate((string) $tenant->id, 'calendar_year', CarbonImmutable::parse('2026-03-20'));
    $service->evaluate((string) $tenant->id, 'calendar_year', CarbonImmutable::parse('2026-03-25'));

    $drafts = SelfInvoice::query()->where('tenant_id', $tenant->id)->where('document_type', 'TD21')->get();

    expect($drafts)->toHaveCount(1)
        ->and((string) $drafts->first()->taxable_amount_eur)->toBe('2500.00')
        ->and((string) $drafts->first()->vat_amount_eur)->toBe('550.00')
        ->and((string) $drafts->first()->deductible_vat_eur)->toBe('0.00')
        ->and($drafts->first()->status->value)->toBe('DRAFT')
        ->and($drafts->first()->transmission_deadline_date->toDateString())->toBe('2026-04-15');
});

it('raises nothing while the purchases are within the plafond', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2025-05-01', '10000.00', 'N3.1');
    plafondEntry($tenant, 'purchases', '2026-03-01', '10000.00', 'N3.5');
    Event::fake([PlafondExceeded::class]);

    app(HabitualExporterPlafondService::class)->evaluate((string) $tenant->id, 'calendar_year', CarbonImmutable::parse('2026-03-20'));

    Event::assertNotDispatched(PlafondExceeded::class);
});

it('exposes the plafond and its evaluation through the API', function (): void {
    [$tenant] = plafondTenant();
    plafondEntry($tenant, 'sales', '2025-05-01', '10000.00', 'N3.1');
    plafondEntry($tenant, 'purchases', '2026-03-01', '4000.00', 'N3.5');

    $this->getJson('/api/v1/italian-vat/plafond/exporter?mode=calendar_year&as_of=2026-06-30')
        ->assertOk()
        ->assertJsonPath('data.plafond', '10000.00')
        ->assertJsonPath('data.used', '4000.00')
        ->assertJsonPath('data.status', 'ok');

    $this->getJson('/api/v1/italian-vat/plafond/exporter?mode=weekly')->assertUnprocessable();

    $this->postJson('/api/v1/italian-vat/plafond/exporter/evaluate', ['mode' => 'mobile_12_months', 'as_of' => '2026-06-30'])
        ->assertOk()
        ->assertJsonPath('data.mode', 'mobile_12_months');
});
