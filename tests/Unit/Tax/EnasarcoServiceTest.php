<?php

declare(strict_types=1);

use App\Exceptions\FiscalRuleException;
use App\Models\Contact;
use App\Models\EnasarcoAnnualLimit;
use App\Models\Invoice;
use App\Models\Tenant;
use App\Services\Invoicing\Tax\EnasarcoService;
use App\Services\Invoicing\Tax\FiscalInput;
use App\Services\Invoicing\Tax\FiscalLine;
use App\Services\Invoicing\Tax\ItalianFiscalCalculator;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\EnasarcoReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\GeneralLedger\Models\EnasarcoParameter;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = Tenant::create([
        'name' => 'Agente Rossi',
        'legal_name' => 'Mario Rossi Agente di Commercio',
        'vat_number' => '00811720580',
        'country' => 'IT',
        'default_currency' => 'EUR',
    ]);
    app(TenantContext::class)->setTenant($this->tenant);

    $this->principal = Contact::create(['tenant_id' => $this->tenant->id, 'company_name' => 'Mandante SpA', 'country' => 'IT']);
    $this->service = app(EnasarcoService::class);
});

function enasarcoInvoice(string $number, string $date, ?string $commissions, ?string $amount = null, string $type = 'standard'): Invoice
{
    return Invoice::create([
        'tenant_id' => test()->tenant->id,
        'contact_id' => test()->principal->id,
        'invoice_type' => $type,
        'invoice_number' => $number,
        'date' => $date,
        'currency' => 'EUR',
        'jurisdiction' => 'IT',
        'total_net' => $commissions ?? '0',
        'enasarco_commissions' => $commissions,
        'enasarco_amount' => $amount,
    ]);
}

test('a tenant row overrides the shared row, which overrides config', function (): void {
    // Shared rows are created outside a tenant context as global records.
    app(TenantContext::class)->clear();
    EnasarcoAnnualLimit::createGlobal(['year' => 2026, 'rate' => '5.00', 'annual_minimum' => '100.00', 'annual_maximum_commission' => '50000.00']);
    app(TenantContext::class)->setTenant($this->tenant);

    expect($this->service->limitsFor(2026))->toBe(['rate' => '5.00', 'annual_minimum' => '100.00', 'annual_maximum_commission' => '50000.00']);

    EnasarcoAnnualLimit::create(['tenant_id' => $this->tenant->id, 'year' => 2026, 'rate' => '4.00', 'annual_minimum' => '0.00', 'annual_maximum_commission' => '100000.00']);

    expect($this->service->limitsFor(2026)['rate'])->toBe('4.00')
        ->and($this->service->limitsFor(2025))->toBe(['rate' => '8.75', 'annual_minimum' => '439.00', 'annual_maximum_commission' => '28000.00']);
});

test('a year without a configured rate is rejected with enasarco_rate_not_configured', function (): void {
    try {
        $this->service->limitsFor(1999);
        $this->fail('Expected FiscalRuleException.');
    } catch (FiscalRuleException $exception) {
        expect($exception->errorCode)->toBe('enasarco_rate_not_configured')
            ->and($exception->field)->toBe('enasarco')
            ->and($exception->render()->getStatusCode())->toBe(422)
            ->and($exception->render()->getData(true)['code'])->toBe('enasarco_rate_not_configured');
    }
});

test('year-to-date commissions per principal feed the annual ceiling (99000 + 3000 on 100000 -> base 1000, 40.00)', function (): void {
    EnasarcoAnnualLimit::create(['tenant_id' => $this->tenant->id, 'year' => 2026, 'rate' => '4.00', 'annual_minimum' => '0.00', 'annual_maximum_commission' => '100000.00']);
    enasarcoInvoice('AG-1', '2026-02-10', '60000.00', '2400.00');
    enasarcoInvoice('AG-2', '2026-06-10', '39000.00', '1560.00');
    enasarcoInvoice('AG-OLD', '2025-12-31', '50000.00', '2000.00');

    $settings = $this->service->settingsFor($this->principal->id, 2026);

    expect($settings->ytdCommissions)->toBe('99000.00')
        ->and($settings->rate)->toBe('4.00')
        ->and($settings->annualMaximumCommission)->toBe('100000.00');

    $result = (new ItalianFiscalCalculator)->calculate(new FiscalInput(
        lines: [new FiscalLine('1', '3000.00', '22')],
        enasarco: $settings,
    ));

    expect($result->enasarcoTaxable)->toBe(100000)
        ->and($result->enasarco)->toBe(4000);
});

test('credit notes reduce the year-to-date commissions and the status reports the minimum shortfall', function (): void {
    EnasarcoAnnualLimit::create(['tenant_id' => $this->tenant->id, 'year' => 2026, 'rate' => '4.00', 'annual_minimum' => '500.00', 'annual_maximum_commission' => '100000.00']);
    enasarcoInvoice('AG-1', '2026-02-10', '10000.00', '400.00');
    enasarcoInvoice('NC-1', '2026-03-10', '2000.00', '80.00', 'credit_note');

    expect($this->service->status($this->principal->id, 2026))->toBe([
        'contact_id' => $this->principal->id,
        'year' => 2026,
        'rate' => '4.00',
        'ytd_commissions' => '8000.00',
        'annual_maximum' => '100000.00',
        'remaining_cap' => '92000.00',
        'annual_minimum' => '500.00',
        'ytd_contributions' => '320.00',
        'shortfall' => '180.00',
    ]);
});

test('commissions of other tenants are never counted', function (): void {
    EnasarcoAnnualLimit::create(['tenant_id' => $this->tenant->id, 'year' => 2026, 'rate' => '4.00', 'annual_minimum' => '0.00', 'annual_maximum_commission' => '100000.00']);
    enasarcoInvoice('AG-1', '2026-02-10', '1000.00', '40.00');

    $other = Tenant::create(['name' => 'Other', 'legal_name' => 'Other SRL', 'vat_number' => '01234567890', 'country' => 'IT', 'default_currency' => 'EUR']);
    app(TenantContext::class)->setTenant($other);

    expect($this->service->ytdCommissionsCents($this->principal->id, 2026))->toBe(0);
});

test('a year after the last configured one keeps the latest figures instead of failing', function (): void {
    $expected = ['rate' => '8.75', 'annual_minimum' => '439.00', 'annual_maximum_commission' => '28000.00'];

    expect($this->service->limitsFor(2027))->toBe($expected)
        ->and($this->service->limitsFor(2031))->toBe($expected)
        ->and($this->service->limitsFor(2027, 'single_mandate'))->toBe(['rate' => '8.75', 'annual_minimum' => '878.00', 'annual_maximum_commission' => '46000.00']);
});

test('the parameters table is read before the configuration, per mandate type and with the latest year not after the asked one', function (): void {
    app(TenantContext::class)->clear();
    foreach (['single_mandate' => ['46000', '878'], 'multi_mandate' => ['30000', '500']] as $type => [$ceiling, $minimum]) {
        EnasarcoParameter::createGlobal(['year' => 2026, 'agent_type' => $type, 'rate_percent' => '18.00', 'agent_share_percent' => '50.00', 'annual_ceiling' => $ceiling, 'minimum_contribution' => $minimum, 'source' => 'test']);
    }
    app(TenantContext::class)->setTenant($this->tenant);

    expect($this->service->limitsFor(2027, 'multi_mandate'))->toBe(['rate' => '9.00', 'annual_minimum' => '500.00', 'annual_maximum_commission' => '30000.00'])
        ->and($this->service->limitsFor(2026, 'single_mandate')['annual_maximum_commission'])->toBe('46000.00');

    // The agent type defaults to the tenant setting.
    $this->tenant->update(['settings' => ['enasarco_agent_type' => 'single_mandate']]);
    app(TenantContext::class)->setTenant($this->tenant->refresh());

    expect($this->service->limitsFor(2026)['annual_minimum'])->toBe('878.00');
});

test('the Enasarco reference seeder is idempotent and writes the configured years and mandates', function (): void {
    (new EnasarcoReferenceSeeder)->run();
    (new EnasarcoReferenceSeeder)->run();

    $rows = EnasarcoParameter::withoutGlobalScopes()->whereNull('tenant_id')->get();

    expect($rows)->toHaveCount(8)
        ->and($rows->pluck('year')->unique()->sort()->values()->all())->toBe([2024, 2025, 2026, 2027]);

    $mono = EnasarcoParameter::withoutGlobalScopes()->whereNull('tenant_id')->where('year', 2027)->where('agent_type', 'single_mandate')->firstOrFail();

    expect((string) $mono->rate_percent)->toBe('17.50')
        ->and((string) $mono->agent_share_percent)->toBe('50.00')
        ->and((string) $mono->annual_ceiling)->toBe('46000.00')
        ->and((string) $mono->minimum_contribution)->toBe('878.00');
});
