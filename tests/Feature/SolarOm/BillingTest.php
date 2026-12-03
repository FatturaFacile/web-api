<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Testing\TestResponse;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\ComplianceSchedule;
use Modules\SolarOm\Models\OmInvoice;

require_once __DIR__.'/SolarOmSupport.php';

uses(RefreshDatabase::class);

/**
 * Five days at 75 percent availability (8 sunlight hours, 2 hours of forced outage) on a plant guaranteeing 98.5 percent: the
 * shortfall is 23.5 points of a budget of 20,500 kWh at 0.1 EUR/kWh.
 *
 * @return list<array<string, mixed>>
 */
function soFailingWeek(): array
{
    return soDays([82, 82, 82, 82, 82], array_fill(0, 5, ['forced_outage_hours' => 2, 'module_temp_c' => 25, 'actual_ac_energy_kwh' => 4100]));
}

beforeEach(function (): void {
    soSetUp($this);
    $this->customer = soCustomer($this);
    $this->plant = soPlant($this);
});

function soInvoice(object $test, array $payload, int $status = 201): TestResponse
{
    return $test->postJson(SO_API.'/plants/'.$test->plant->id.'/invoices', $payload)->assertStatus($status);
}

it('invoices the monthly O&M fee of an Italian plant through the invoicing module', function (): void {
    $result = soInvoice($this, ['source' => 'om_fee', 'contact_id' => $this->customer->id, 'months' => 2])->json('data');

    $invoice = SalesInvoice::query()->findOrFail($result['invoice_id']);

    expect($result['kind'])->toBe('invoice')
        ->and($result['amount'])->toEqual(1100.0)
        ->and($invoice->invoice_type)->toBe('standard')
        ->and($invoice->jurisdiction)->toBe('IT')
        ->and($invoice->currency)->toBe('EUR')
        ->and((float) $invoice->total_net)->toEqual(1100.0)
        ->and((float) $invoice->total_tax)->toEqual(242.0)
        ->and($invoice->items->first()->description)->toContain('IT-PV-001');

    expect(treasuryInTenant($this->tenant, fn (): int => OmInvoice::query()->where('source_type', 'om_fee')->count()))->toBe(1)
        ->and($this->getJson(SO_API.'/plants/'.$this->plant->id.'/invoices')->assertOk()->json('data.0.invoice_id'))->toBe((string) $invoice->id);
});

it('invoices a Swiss plant in CHF for the QR-bill', function (): void {
    $plant = soPlant($this, ['code' => 'CH-PV-1', 'country' => 'CH', 'currency' => 'CHF', 'om_monthly_fee' => 900]);

    $result = $this->postJson(SO_API.'/plants/'.$plant->id.'/invoices', ['source' => 'om_fee', 'contact_id' => $this->customer->id])->assertCreated()->json('data');
    $invoice = SalesInvoice::query()->findOrFail($result['invoice_id']);

    expect($result['currency'])->toBe('CHF')->and($invoice->currency)->toBe('CHF')->and($invoice->jurisdiction)->toBe('CH')->and((float) $invoice->total_net)->toEqual(900.0);
});

it('uses the customer of the plant when no contact is given and asks for one otherwise', function (): void {
    soInvoice($this, ['source' => 'om_fee'], 422)->assertJsonPath('code', 'customer_contact_required');

    $this->putJson(SO_API.'/plants/'.$this->plant->id, ['customer_contact_id' => $this->customer->id])->assertOk();

    soInvoice($this, ['source' => 'om_fee'])->assertJsonPath('data.kind', 'invoice');
});

it('refuses the O&M fee of a plant without a monthly fee', function (): void {
    $free = soPlant($this, ['code' => 'FREE', 'om_monthly_fee' => 0]);

    $this->postJson(SO_API.'/plants/'.$free->id.'/invoices', ['source' => 'om_fee', 'contact_id' => $this->customer->id])->assertUnprocessable()->assertJsonPath('code', 'om_fee_not_configured');
});

it('issues a credit note for the SLA liquidated damages of a period below the guarantee', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soFailingWeek()])->assertOk();
    $period = ['from' => now()->subDays(4)->toDateString(), 'to' => now()->toDateString()];

    $result = soInvoice($this, ['source' => 'sla_settlement', 'contact_id' => $this->customer->id] + $period)->json('data');
    $note = SalesInvoice::query()->findOrFail($result['invoice_id']);

    expect($result['kind'])->toBe('credit_note')
        ->and($result['amount'])->toBe(481.75)
        ->and($note->invoice_type)->toBe('credit_note')
        ->and((float) $note->total_net)->toBe(481.75)
        ->and($note->items->first()->description)->toContain('IT-PV-001');

    soInvoice($this, ['source' => 'sla_settlement', 'contact_id' => $this->customer->id] + $period, 422)->assertJsonPath('code', 'already_invoiced');
});

it('invoices the performance bonus of a period above the guarantee', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soDays([82, 82, 82])])->assertOk();

    $result = soInvoice($this, ['source' => 'sla_settlement', 'contact_id' => $this->customer->id, 'from' => now()->subDays(2)->toDateString(), 'to' => now()->toDateString()])->json('data');

    expect($result['kind'])->toBe('invoice')->and($result['amount'])->toBeGreaterThan(0.0);
});

it('has nothing to settle when the availability sits on the guarantee, and needs the period', function (): void {
    $this->putJson(SO_API.'/plants/'.$this->plant->id, ['guaranteed_availability_percent' => 100])->assertOk();
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/telemetry', ['days' => soDays([82, 82])])->assertOk();
    $period = ['from' => now()->subDay()->toDateString(), 'to' => now()->toDateString()];

    soInvoice($this, ['source' => 'sla_settlement', 'contact_id' => $this->customer->id] + $period, 422)->assertJsonPath('code', 'sla_nothing_to_settle');
    soInvoice($this, ['source' => 'sla_settlement', 'contact_id' => $this->customer->id], 422)->assertJsonPath('code', 'sla_period_required');
});

it('invoices an executed washing campaign once and links the invoice to it', function (): void {
    $campaign = (string) $this->postJson(SO_API.'/plants/'.$this->plant->id.'/campaigns', ['campaign_type' => 'panel_washing', 'scheduled_date' => '2026-11-20', 'cost' => 3500])->assertCreated()->json('data.id');

    soInvoice($this, ['source' => 'washing_campaign', 'contact_id' => $this->customer->id, 'source_id' => $campaign], 422)->assertJsonPath('code', 'campaign_not_billable');

    $this->postJson(SO_API.'/campaigns/'.$campaign.'/execute', ['executed_on' => '2026-11-20'])->assertOk();

    $result = soInvoice($this, ['source' => 'washing_campaign', 'contact_id' => $this->customer->id, 'source_id' => $campaign])->json('data');

    expect($result['amount'])->toEqual(3500.0)
        ->and(treasuryInTenant($this->tenant, fn (): ?string => Campaign::query()->findOrFail($campaign)->invoice_id))->toBe($result['invoice_id']);

    soInvoice($this, ['source' => 'washing_campaign', 'contact_id' => $this->customer->id, 'source_id' => $campaign], 422);
});

it('invoices a completed compliance service with the agreed amount', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/compliance/generate', [])->assertOk();
    $item = collect($this->getJson(SO_API.'/compliance?plant_id='.$this->plant->id)->json('data'))->firstWhere('compliance_type', 'spi_relay_test_5years_cei016_021');

    soInvoice($this, ['source' => 'compliance_service', 'contact_id' => $this->customer->id, 'source_id' => $item['id'], 'amount' => 800], 422)->assertJsonPath('code', 'schedule_not_completed');

    $this->postJson(SO_API.'/compliance/'.$item['id'].'/complete', ['completed_on' => '2026-11-10', 'certificate_number' => 'SPI-2026-1'])->assertOk();

    soInvoice($this, ['source' => 'compliance_service', 'contact_id' => $this->customer->id, 'source_id' => $item['id']], 422)->assertJsonPath('code', 'billing_amount_required');

    $result = soInvoice($this, ['source' => 'compliance_service', 'contact_id' => $this->customer->id, 'source_id' => $item['id'], 'amount' => 800])->json('data');

    expect($result['amount'])->toEqual(800.0)
        ->and(treasuryInTenant($this->tenant, fn (): ?string => ComplianceSchedule::query()->findOrFail($item['id'])->invoice_id))->toBe($result['invoice_id']);
});

it('reserves the generation of documents to owners, administrators and accountants', function (string $role, int $status): void {
    treasuryActor($this, $role);

    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/invoices', ['source' => 'om_fee', 'contact_id' => $this->customer->id])->assertStatus($status);
})->with([
    'owner' => ['owner', 201],
    'admin' => ['admin', 201],
    'accountant' => ['accountant', 201],
    'operations manager' => ['operations_manager', 403],
    'member' => ['member', 403],
    'read-only accountant' => ['accountant_readonly', 403],
]);
