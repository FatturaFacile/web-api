<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Models\SalesOrder;
use Modules\Invoicing\Models\SalesOrderItem;
use Modules\Procurement\Models\PurchaseOrderDropship;

require_once __DIR__.'/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = procTenant('Triangolazioni Alfa');
    $this->buyer = procMember($this->tenant, 'admin');
    procActAs($this->buyer, $this->tenant);
    $this->supplierId = procSupplier();
    $this->stock = procStockedCatalog($this->tenant, $this->supplierId, 'VAT-CARTON');
});

/**
 * Creates a dropshipment of a customer in the country, delivered to the same country; returns the response JSON.
 *
 * @return array<string, mixed>
 */
function dropVatCreate(string $customerCountry, ?string $supplierCountry = null): array
{
    if ($supplierCountry !== null) {
        DB::table('contacts')->where('id', test()->supplierId)->update(['country' => $supplierCountry]);
    }

    $customer = Contact::create(['tenant_id' => test()->tenant->id, 'type' => 'client', 'country' => $customerCountry, 'company_name' => 'Cliente '.$customerCountry]);
    $order = SalesOrder::create(['tenant_id' => test()->tenant->id, 'contact_id' => $customer->id, 'order_number' => 'SO-VAT-'.random_int(1000, 9999), 'date' => now()->toDateString(), 'currency' => 'EUR', 'total_net' => 400, 'total_tax' => 0, 'total_gross' => 400, 'status' => 'confirmed', 'order_type' => 'dropship']);
    $item = SalesOrderItem::create(['tenant_id' => test()->tenant->id, 'sales_order_id' => $order->id, 'description' => 'Articolo', 'quantity' => 4, 'unit_price' => 100, 'tax_rate' => 0, 'line_total' => 400]);

    return test()->postJson('/api/v1/procurement/dropshipments', [
        'sales_order_id' => $order->id,
        'supplier_id' => test()->supplierId,
        'delivery_address' => ['street' => 'Via Roma', 'postal_code' => '00100', 'city' => 'Città', 'country_code' => $customerCountry],
        'lines' => [['sales_order_item_id' => $item->id, 'supplier_catalog_id' => test()->stock['catalog_id'], 'unit_price' => '60', 'uom' => 'PCE']],
    ])->assertCreated()->json();
}

test('a dropshipment to a Swiss customer is an export and carries the Art. 8 annotation', function (): void {
    $drop = dropVatCreate('CH');

    expect($drop['vat_scheme'])->toBe('export')
        ->and($drop['vat_scheme_source'])->toBe('auto')
        ->and($drop['vat_buyer_country'])->toBe('IT')
        ->and($drop['vat_supplier_country'])->toBe('IT')
        ->and($drop['vat_customer_country'])->toBe('CH')
        ->and($drop['vat_zero_rated_sale'])->toBeTrue()
        ->and($drop['intrastat_required'])->toBeFalse()
        ->and($drop['vat_annotation_keys'])->toBe(['procurement.dropship.vat.annotation.export_art_8_dpr_633_72'])
        ->and($drop['vat_legal_reference'])->toBe('art. 8 DPR 633/72');
});

test('an Italian supplier shipping to an EU customer is the national triangulation with Intrastat dispatches', function (): void {
    $drop = dropVatCreate('DE');

    expect($drop['vat_scheme'])->toBe('national_triangulation')
        ->and($drop['vat_reverse_charge_sale'])->toBeTrue()
        ->and($drop['intrastat_required'])->toBeTrue()
        ->and($drop['intrastat_flow'])->toBe('dispatches')
        ->and($drop['vat_annotation_keys'])->toContain('procurement.dropship.vat.annotation.art_58_c1_dl_331_93');
});

test('a German supplier shipping to a French customer is the art. 58 c.2 triangular operation', function (): void {
    $drop = dropVatCreate('FR', 'DE');

    expect($drop['vat_scheme'])->toBe('eu_triangulation')
        ->and($drop['vat_supplier_country'])->toBe('DE')
        ->and($drop['vat_legal_reference'])->toBe('art. 58 c.2 DL 331/93')
        ->and($drop['vat_annotation_keys'])->toContain('procurement.dropship.vat.annotation.triangular_art_58_c2_dl_331_93');

    $this->assertDatabaseHas('purchase_order_dropships', ['id' => $drop['id'], 'vat_scheme' => 'eu_triangulation', 'intrastat_required' => true]);
});

test('a Swiss supplier shipping to an Italian customer is an import with VAT due at customs', function (): void {
    $drop = dropVatCreate('IT', 'CH');

    expect($drop['vat_scheme'])->toBe('import')
        ->and($drop['vat_import'])->toBeTrue()
        ->and($drop['intrastat_required'])->toBeFalse();
});

test('an accountant overrides the scheme with a reason, the audit keeps it and recompute restores the automatic one', function (): void {
    $drop = dropVatCreate('CH');

    $this->putJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme", ['vat_scheme' => 'out_of_scope', 'reason' => 'Goods never enter the Italian territory'])
        ->assertOk()
        ->assertJsonPath('vat_scheme', 'out_of_scope')
        ->assertJsonPath('vat_scheme_source', 'manual')
        ->assertJsonPath('vat_override_reason', 'Goods never enter the Italian territory')
        ->assertJsonPath('vat_zero_rated_sale', false);

    expect(PurchaseOrderDropship::query()->findOrFail($drop['id'])->vat_overridden_by)->toBe($this->buyer->id);

    $this->postJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme/recompute")
        ->assertOk()
        ->assertJsonPath('vat_scheme', 'export')
        ->assertJsonPath('vat_scheme_source', 'auto')
        ->assertJsonPath('vat_override_reason', null);
});

test('recompute follows a changed customer country', function (): void {
    $drop = dropVatCreate('CH', 'DE');
    expect($drop['vat_scheme'])->toBe('export');

    DB::table('purchase_order_dropships')->where('id', $drop['id'])->update(['recipient_country_code' => 'IT']);
    DB::table('contacts')->where('type', 'client')->update(['country' => 'IT']);

    $this->postJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme/recompute")
        ->assertOk()
        ->assertJsonPath('vat_scheme', 'intra_eu_acquisition')
        ->assertJsonPath('vat_reverse_charge_purchase', true)
        ->assertJsonPath('intrastat_flow', 'arrivals');
});

test('the override needs a reason and a known scheme', function (): void {
    $drop = dropVatCreate('CH');

    $this->putJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme", ['vat_scheme' => 'export'])->assertUnprocessable()->assertJsonValidationErrors('reason');
    $this->putJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme", ['vat_scheme' => 'made_up', 'reason' => 'Because I say so'])->assertUnprocessable()->assertJsonValidationErrors('vat_scheme');
});

test('a plain member cannot override or recompute the scheme', function (): void {
    $drop = dropVatCreate('CH');
    procActAs(procMember($this->tenant, 'member'), $this->tenant);

    $this->putJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme", ['vat_scheme' => 'domestic', 'reason' => 'Not my call'])->assertForbidden();
    $this->postJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme/recompute")->assertForbidden();
    $this->getJson("/api/v1/procurement/dropshipments/{$drop['id']}")->assertOk()->assertJsonPath('vat_scheme', 'export');
});

test('the scheme is frozen once the invoicing is authorised', function (): void {
    $drop = dropVatCreate('CH');
    DB::table('purchase_order_dropships')->where('id', $drop['id'])->update(['billing_authorized' => true]);

    $this->putJson("/api/v1/procurement/dropshipments/{$drop['id']}/vat-scheme", ['vat_scheme' => 'domestic', 'reason' => 'Too late now'])
        ->assertUnprocessable()
        ->assertJsonValidationErrors('vat_scheme');
});
