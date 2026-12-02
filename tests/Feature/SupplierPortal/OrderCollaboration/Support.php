<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Inventory\Models\StockItem;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\SupplierCatalog;
use Modules\SupplierPortal\Mail\SupplierPortalAccessMail;

/*
| Shared helpers of the order collaboration tests (proposals, shipping notices, shared files). Included with
| require_once by every test file of the folder, so each file also runs alone in a parallel worker.
*/

function ocTenant(string $name = 'Officine Rossi'): Tenant
{
    return Tenant::create(['name' => $name, 'legal_name' => $name.' Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
}

function ocMember(Tenant $tenant, string $role, string $locale = 'it'): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.it', 'password' => Str::password(20), 'locale' => $locale]);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => null]);

    return $user;
}

function ocActAs(User $user, Tenant $tenant): mixed
{
    Sanctum::actingAs($user);
    test()->flushHeaders();

    return test()->withHeader('X-Tenant-Id', $tenant->id);
}

function ocPortal(string $token): mixed
{
    test()->flushHeaders();

    return test()->withHeader('X-Supplier-Token', $token);
}

function ocSupplier(Tenant $tenant, ?string $email = null): Supplier
{
    return app(TenantContext::class)->runWithTenant($tenant, static function () use ($tenant, $email): Supplier {
        $supplier = Supplier::factory()->approved()->create(['tenant_id' => $tenant->id, 'qualification_status' => 'prospect', 'is_approved_vendor' => false]);
        Contact::query()->whereKey($supplier->contact_id)->update(['email' => $email ?? 'fornitore'.Str::random(5).'@example.it', 'document_language' => 'de']);

        return $supplier->refresh();
    });
}

/**
 * Invites the supplier and returns the personal portal token mailed to it.
 */
function ocToken(Tenant $tenant, User $buyer, Supplier $supplier): string
{
    ocActAs($buyer, $tenant);
    test()->postJson('/api/v1/supplier-portal/onboardings', ['supplier_id' => $supplier->id, 'country' => 'IT', 'invitation_email' => 'forn@example.it'])->assertCreated();

    return Mail::sent(SupplierPortalAccessMail::class)->last()->token;
}

/**
 * A purchase order of the supplier with one line per entry: qty, price, date, optional catalog (SupplierCatalog) and
 * received quantity.
 *
 * @param  list<array{qty: string, price: string, date?: string|null, catalog?: SupplierCatalog|null, received?: string}>  $lines
 * @param  array<string, mixed>  $attributes
 */
function ocOrder(Supplier $supplier, array $lines, string $status = 'sent', array $attributes = []): PurchaseOrder
{
    return app(TenantContext::class)->runWithTenant(Tenant::query()->findOrFail($supplier->tenant_id), static function () use ($supplier, $lines, $status, $attributes): PurchaseOrder {
        $order = PurchaseOrder::factory()->create(['tenant_id' => $supplier->tenant_id, 'supplier_id' => $supplier->id, 'status' => $status, ...$attributes]);
        $net = '0.00';

        foreach (array_values($lines) as $index => $line) {
            $lineNet = bcmul($line['qty'], $line['price'], 2);
            $net = bcadd($net, $lineNet, 2);
            $tax = bcdiv(bcmul($lineNet, '22', 4), '100', 2);

            PurchaseOrderLine::factory()->create([
                'tenant_id' => $supplier->tenant_id,
                'purchase_order_id' => $order->id,
                'line_number' => $index + 1,
                'supplier_catalog_id' => ($line['catalog'] ?? null)?->id,
                'description' => 'Component '.($index + 1),
                'quantity_ordered' => $line['qty'],
                'quantity_received' => $line['received'] ?? '0',
                'unit_price' => $line['price'],
                'uom_conversion_factor' => '1',
                'expected_delivery_date' => $line['date'] ?? '2027-07-01',
                'line_net_amount' => $lineNet,
                'line_tax_amount' => $tax,
                'line_total_amount' => bcadd($lineNet, $tax, 2),
            ]);
        }

        $tax = bcdiv(bcmul($net, '22', 4), '100', 2);
        $gross = bcadd($net, $tax, 2);
        $order->update(['net_amount' => $net, 'tax_amount' => $tax, 'total_amount' => $gross, 'total_net' => $net, 'total_tax' => $tax, 'total_gross' => $gross, 'expected_delivery_date' => '2027-07-01']);

        return $order->refresh();
    });
}

/**
 * @return list<PurchaseOrderLine>
 */
function ocLines(PurchaseOrder $order): array
{
    return app(TenantContext::class)->runWithTenant(Tenant::query()->findOrFail($order->tenant_id), static fn (): array => PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->orderBy('line_number')->get()->all());
}

function ocFreshLine(string $lineId): PurchaseOrderLine
{
    return app(TenantContext::class)->runWithTenant(test()->tenant, static fn (): PurchaseOrderLine => PurchaseOrderLine::query()->findOrFail($lineId));
}

function ocFreshOrder(PurchaseOrder $order): PurchaseOrder
{
    return app(TenantContext::class)->runWithTenant(test()->tenant, static fn (): PurchaseOrder => PurchaseOrder::query()->findOrFail($order->id));
}

/**
 * A catalogue entry of the supplier whose internal SKU is that of a new stock item (lot tracked, with a shelf life when asked).
 */
function ocTrackedCatalog(Supplier $supplier, bool $shelfLife = false, string $tracking = 'lot'): SupplierCatalog
{
    return app(TenantContext::class)->runWithTenant(Tenant::query()->findOrFail($supplier->tenant_id), static function () use ($supplier, $shelfLife, $tracking): SupplierCatalog {
        $sku = 'SKU-'.strtoupper(Str::random(8));
        StockItem::factory()->create(['tenant_id' => $supplier->tenant_id, 'sku' => $sku, 'tracking_type' => $tracking, 'shelf_life_days' => $shelfLife ? 365 : null]);

        return SupplierCatalog::factory()->create(['tenant_id' => $supplier->tenant_id, 'supplier_id' => $supplier->id, 'internal_sku' => $sku]);
    });
}

/**
 * The check digit of the GS1 mod-10 algorithm, independent of the code under test.
 */
function ocCheckDigit(string $body): int
{
    $sum = 0;

    foreach (array_reverse(str_split($body)) as $index => $digit) {
        $sum += (int) $digit * ($index % 2 === 0 ? 3 : 1);
    }

    return (10 - $sum % 10) % 10;
}

function ocSscc(string $serial = '000000001'): string
{
    $body = '3'.'0614141'.str_pad($serial, 9, '0', STR_PAD_LEFT);

    return $body.ocCheckDigit($body);
}

/**
 * A valid payload of a shipping notice on the order, one line per order line.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ocAsnPayload(PurchaseOrder $order, array $overrides = []): array
{
    $lines = array_map(static fn (PurchaseOrderLine $line): array => [
        'purchase_order_line_id' => $line->id,
        'quantity_shipped' => '10',
        'supplier_lot_number' => 'LOT-1',
        'production_date' => '2027-06-01',
        'lot_expiry_date' => '2028-06-01',
    ], ocLines($order));

    return [
        'purchase_order_id' => $order->id,
        'supplier_ddt_number' => 'DDT-'.Str::upper(Str::random(5)),
        'supplier_ddt_date' => '2027-06-10',
        'ship_date' => '2027-06-11',
        'expected_arrival_date' => '2027-06-14',
        'carrier_name' => 'Trasporti Veloci',
        'tracking_number' => 'TRK123',
        'packages_count' => 2,
        'gross_weight_kg' => '120.500',
        'lines' => $lines,
        'logistic_units' => [['sscc' => ocSscc('000000001'), 'unit_type' => 'pallet', 'gross_weight_kg' => '100', 'lines' => [['line_number' => 1, 'quantity' => '10']]]],
        ...$overrides,
    ];
}
