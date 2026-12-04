<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Invoice;
use App\Models\InvoiceItem;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Models\Warehouse;
use App\Services\Inventory\StockService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\RmaEngine\Models\RmaAuthorization;
use Modules\RmaEngine\Models\RmaPolicy;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2028-10-15 09:00:00');
    $this->tenant = Tenant::create(['name' => 'Rma Co '.Str::random(4), 'legal_name' => 'Rma Co Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $this->owner = User::create(['name' => 'Owner '.Str::random(4), 'email' => Str::random(8).'@mod089.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $this->owner->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant($this->tenant);
    Sanctum::actingAs($this->owner);
    $this->withHeaders(['X-Tenant-Id' => (string) $this->tenant->id]);

    $this->contact = Contact::create(['tenant_id' => $this->tenant->id, 'company_name' => 'Cliente Reso Srl', 'country' => 'IT']);
    $this->warehouse = Warehouse::create(['tenant_id' => $this->tenant->id, 'code' => 'MAIN', 'name' => 'Main', 'is_primary' => true]);
    $this->product = Product::create(['tenant_id' => $this->tenant->id, 'sku' => 'DRILL-1', 'name' => 'Cordless drill', 'cost_price' => 60.00, 'sale_price' => 120.00, 'tax_rate' => 22.00, 'track_inventory' => true]);
    app(StockService::class)->record((string) $this->product->id, 'in', 10.0, null, $this->warehouse, 60.00);

    $this->invoice = Invoice::create(['tenant_id' => $this->tenant->id, 'contact_id' => $this->contact->id, 'invoice_number' => 'INV-2028-050', 'date' => '2028-10-01', 'total_net' => 240.00, 'total_tax' => 52.80, 'total_gross' => 292.80, 'jurisdiction' => 'IT']);
    $this->item = InvoiceItem::create(['invoice_id' => $this->invoice->id, 'product_id' => $this->product->id, 'description' => 'Cordless drill', 'quantity' => 2, 'unit_price' => 120.00, 'tax_rate' => 22.00, 'line_total' => 240.00]);

    $this->open = fn (array $line = [], array $extra = []) => $this->postJson('/api/v1/rma-engine/rmas', [
        'customer_id' => $this->contact->id,
        'return_channel' => 'b2b_call',
        'source_type' => 'invoice',
        'source_id' => $this->invoice->id,
        'lines' => [['source_line_id' => $this->item->id, 'requested_qty' => 1, 'return_reason_code' => 'defective', ...$line]],
        ...$extra,
    ]);
});

afterEach(fn () => app(TenantContext::class)->clear());

it('opens a return with a sequential tenant scoped number and the first history entry', function (): void {
    $first = ($this->open)()->assertCreated()->json('data');
    $second = ($this->open)(['requested_qty' => 0.5])->assertCreated()->json('data');

    expect($first['rma_number'])->toBe('RMA-2028-00001')
        ->and($second['rma_number'])->toBe('RMA-2028-00002')
        ->and($first['status'])->toBe('requested')
        ->and($first['allowed_transitions'])->toBe(['approved', 'rejected'])
        ->and($first['history'])->toHaveCount(1)
        ->and($first['fiscal_country'])->toBe('IT');
});

it('refuses to return more than was sold, counting what other returns already took', function (): void {
    ($this->open)(['requested_qty' => 2])->assertCreated();

    ($this->open)(['requested_qty' => 1])->assertUnprocessable();
});

it('refuses a remorse return outside the return window unless an approver overrides it', function (): void {
    $this->travelTo('2028-12-15 09:00:00');

    ($this->open)(['return_reason_code' => 'customer_remorse'])->assertUnprocessable()->assertJsonValidationErrors('override_window');

    $created = ($this->open)(['return_reason_code' => 'customer_remorse'], ['override_window' => true])->assertCreated()->json('data');

    expect($created['window_overridden'])->toBeTrue();
});

it('judges a defective return against the warranty instead of the return window', function (): void {
    $this->travelTo('2028-12-15 09:00:00');

    ($this->open)(['return_reason_code' => 'defective'])->assertCreated();

    RmaPolicy::create(['tenant_id' => $this->tenant->id, 'fiscal_country' => 'IT', 'return_window_days' => 30, 'warranty_months' => 1, 'restocking_fee_percent' => 0]);
    $this->travelTo('2028-12-15 09:00:00');

    ($this->open)(['return_reason_code' => 'warranty_claim'])->assertUnprocessable();
});

it('runs the full lifecycle: approve with label, receive, inspect into stock and settle with a credit note', function (): void {
    $rma = ($this->open)()->assertCreated()->json('data');
    $id = $rma['id'];

    $approved = $this->postJson("/api/v1/rma-engine/rmas/{$id}/approve", ['carrier_code' => 'gls'])->assertOk()->json('data');

    expect($approved['status'])->toBe('in_transit')
        ->and($approved['carrier_code'])->toBe('gls')
        ->and($approved['rma_barcode'])->toBe($rma['rma_number'])
        ->and($approved['tracking_number'])->toMatch('/^\d{11}$/')
        ->and($approved['lines'][0]['approved_qty'])->toBe('1.0000');

    $this->get("/api/v1/rma-engine/rmas/{$id}/label")->assertOk()->assertSee($rma['rma_number'], false);

    $line = $approved['lines'][0]['id'];
    $stockBefore = app(StockService::class)->quantityOf((string) $this->product->id);

    $inspected = $this->postJson("/api/v1/rma-engine/rmas/{$id}/receive-inspect", [
        'source' => 'wms',
        'lines' => [['line_id' => $line, 'received_qty' => 1, 'disposition' => 'restock_sellable', 'notes' => 'Box opened, unit fine']],
    ])->assertOk()->json('data');

    expect($inspected['status'])->toBe('inspected')
        ->and($inspected['lines'][0]['inspection_disposition'])->toBe('restock_sellable')
        ->and(app(StockService::class)->quantityOf((string) $this->product->id))->toBe($stockBefore + 1.0)
        ->and(collect($inspected['inspection_logs'])->pluck('source')->unique()->all())->toBe(['wms']);

    $preview = $this->postJson("/api/v1/rma-engine/rmas/{$id}/settlement/preview", [
        'resolutions' => [['line_id' => $line, 'financial_resolution' => 'credit_note_refund']],
    ])->assertOk()->json('data');

    expect($preview['fiscal']['document_type'])->toBe('TD04')
        ->and($preview['totals']['net'])->toBe('120.00')
        ->and($preview['totals']['gross'])->toBe('146.40')
        ->and($preview['fiscal']['art26_one_year_exceeded'])->toBeFalse();

    $settled = $this->postJson("/api/v1/rma-engine/rmas/{$id}/settle", [
        'resolutions' => [['line_id' => $line, 'financial_resolution' => 'credit_note_refund']],
        'issue_credit_note_now' => false,
    ])->assertOk()->json('data');

    expect($settled['status'])->toBe('settled')
        ->and($settled['total_refund_amount'])->toBe('146.40')
        ->and(collect($settled['documents'])->pluck('document_type')->all())->toContain('credit_note', 'stock_movement', 'return_label')
        ->and(collect($settled['history'])->pluck('to_status')->all())->toBe(['requested', 'approved', 'in_transit', 'received', 'inspected', 'settled']);
});

it('charges the restocking fee only on commercial returns and never when the seller is at fault', function (): void {
    RmaPolicy::create(['tenant_id' => $this->tenant->id, 'fiscal_country' => 'IT', 'return_window_days' => 30, 'warranty_months' => 24, 'restocking_fee_percent' => 10]);

    $remorse = ($this->open)(['return_reason_code' => 'customer_remorse'])->assertCreated()->json('data');
    $defective = ($this->open)(['return_reason_code' => 'defective'])->assertCreated()->json('data');

    expect($remorse['lines'][0]['restocking_fee_percent'])->toBe('10.00')
        ->and($defective['lines'][0]['restocking_fee_percent'])->toBe('0.00');

    foreach ([$remorse, $defective] as $rma) {
        $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/approve", ['generate_label' => false])->assertOk();
        $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/receive-inspect", ['lines' => [['line_id' => $rma['lines'][0]['id'], 'disposition' => 'restock_sellable']]])->assertOk();
    }

    $remorsePlan = $this->postJson("/api/v1/rma-engine/rmas/{$remorse['id']}/settlement/preview", ['resolutions' => [['line_id' => $remorse['lines'][0]['id'], 'financial_resolution' => 'credit_note_refund']]])->assertOk()->json('data');
    $defectivePlan = $this->postJson("/api/v1/rma-engine/rmas/{$defective['id']}/settlement/preview", ['resolutions' => [['line_id' => $defective['lines'][0]['id'], 'financial_resolution' => 'credit_note_refund', 'restocking_fee_percent' => 50]]])->assertOk()->json('data');

    expect($remorsePlan['lines'][0]['restocking_fee_amount'])->toBe('12.00')
        ->and($remorsePlan['lines'][0]['net_refund_amount'])->toBe('108.00')
        ->and($defectivePlan['lines'][0]['restocking_fee_amount'])->toBe('0.00')
        ->and($defectivePlan['lines'][0]['net_refund_amount'])->toBe('120.00');
});

it('blocks the VAT variation of a commercial return after one year (Art. 26 DPR 633/72, nature N2.2)', function (): void {
    $old = Invoice::create(['tenant_id' => $this->tenant->id, 'contact_id' => $this->contact->id, 'invoice_number' => 'INV-2027-001', 'date' => '2027-06-01', 'total_net' => 120.00, 'total_tax' => 26.40, 'total_gross' => 146.40, 'jurisdiction' => 'IT']);
    $oldItem = InvoiceItem::create(['invoice_id' => $old->id, 'product_id' => $this->product->id, 'description' => 'Cordless drill', 'quantity' => 1, 'unit_price' => 120.00, 'tax_rate' => 22.00, 'line_total' => 120.00]);

    $rma = $this->postJson('/api/v1/rma-engine/rmas', [
        'customer_id' => $this->contact->id, 'return_channel' => 'portal', 'source_type' => 'invoice', 'source_id' => $old->id, 'override_window' => true,
        'lines' => [['source_line_id' => $oldItem->id, 'requested_qty' => 1, 'return_reason_code' => 'customer_remorse']],
    ])->assertCreated()->json('data');

    $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/approve", ['generate_label' => false])->assertOk();
    $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/receive-inspect", ['lines' => [['line_id' => $rma['lines'][0]['id'], 'disposition' => 'restock_sellable']]])->assertOk();

    $plan = $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/settlement/preview", ['resolutions' => [['line_id' => $rma['lines'][0]['id'], 'financial_resolution' => 'credit_note_refund', 'restocking_fee_percent' => 0]]])->assertOk()->json('data');

    expect($plan['fiscal']['art26_one_year_exceeded'])->toBeTrue()
        ->and($plan['fiscal']['vat_recoverable'])->toBeFalse()
        ->and($plan['fiscal']['natura'])->toBe('N2.2')
        ->and($plan['fiscal']['warning_code'])->toBe('IT_ART26_OVER_ONE_YEAR_N2_2')
        ->and($plan['lines'][0]['vat_amount'])->toBe('0.00')
        ->and($plan['lines'][0]['gross_refund_amount'])->toBe('120.00');
});

it('rejects a return with a reason and keeps it terminal', function (): void {
    $rma = ($this->open)()->assertCreated()->json('data');

    $rejected = $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/approve", ['rejection_reason' => 'Out of policy'])->assertOk()->json('data');

    expect($rejected['status'])->toBe('rejected')->and($rejected['rejection_reason'])->toBe('Out of policy')->and($rejected['allowed_transitions'])->toBe([]);

    $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/approve", ['generate_label' => false])->assertUnprocessable();
});

it('refuses to settle a return that was not inspected', function (): void {
    $rma = ($this->open)()->assertCreated()->json('data');

    $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/settle", ['resolutions' => [['line_id' => $rma['lines'][0]['id'], 'financial_resolution' => 'reject_no_refund']]])->assertUnprocessable();
});

it('sends goods to quarantine, scrap and supplier bays and refuses a supplier return without supplier', function (): void {
    $rma = ($this->open)(['requested_qty' => 1])->assertCreated()->json('data');
    $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/approve", ['generate_label' => false])->assertOk();

    $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/receive-inspect", ['lines' => [['line_id' => $rma['lines'][0]['id'], 'disposition' => 'return_to_supplier']]])->assertUnprocessable();

    $done = $this->postJson("/api/v1/rma-engine/rmas/{$rma['id']}/receive-inspect", ['lines' => [['line_id' => $rma['lines'][0]['id'], 'disposition' => 'scrap_write_off']]])->assertOk()->json('data');

    expect($done['status'])->toBe('inspected')->and($done['lines'][0]['inspection_disposition'])->toBe('scrap_write_off');
    expect(Warehouse::query()->where('tenant_id', $this->tenant->id)->where('code', 'RMA-SCRAP')->exists())->toBeTrue();
});

it('lists the queue with filters, the KPI strip and resolves a scanned barcode', function (): void {
    $first = ($this->open)()->assertCreated()->json('data');
    $second = ($this->open)(['requested_qty' => 0.5])->assertCreated()->json('data');
    $this->postJson("/api/v1/rma-engine/rmas/{$second['id']}/approve", ['carrier_code' => 'dhl'])->assertOk();

    $this->getJson('/api/v1/rma-engine/rmas?stage=pending_approval')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $first['id']);
    $this->getJson('/api/v1/rma-engine/rmas?carrier_code=dhl')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $second['id']);
    $this->getJson('/api/v1/rma-engine/rmas?search=Cliente')->assertOk()->assertJsonCount(2, 'data');

    $summary = $this->getJson('/api/v1/rma-engine/summary')->assertOk()->json('data');
    expect($summary['pending_approval']['count'])->toBe(1)->and($summary['in_transit']['count'])->toBe(1);

    $this->getJson('/api/v1/rma-engine/scan/'.$first['rma_number'])->assertOk()->assertJsonPath('data.id', $first['id']);
});

it('keeps returns inside the company', function (): void {
    $rma = ($this->open)()->assertCreated()->json('data');
    $other = Tenant::create(['name' => 'Other '.Str::random(4), 'legal_name' => 'Other Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $stranger = User::create(['name' => 'Stranger', 'email' => Str::random(8).'@other.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $stranger->tenants()->attach($other->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant($other);
    Sanctum::actingAs($stranger);
    $this->withHeaders(['X-Tenant-Id' => (string) $other->id]);

    $this->getJson("/api/v1/rma-engine/rmas/{$rma['id']}")->assertNotFound();
    expect(RmaAuthorization::query()->count())->toBe(0);
});
