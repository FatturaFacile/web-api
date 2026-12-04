<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\PackagingComplianceTranslationsSeeder;
use Database\Seeders\PackagingTariffSeeder;
use Illuminate\Support\Str;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\Invoicing\Models\SalesDeliveryNote;
use Modules\Invoicing\Models\SalesDeliveryNoteItem;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\PackagingCompliance\Models\ReturnableContainerType;

require_once __DIR__.'/../Logistics/fixtures.php';

const PKG_API = '/api/v1';

/**
 * Builders of the packaging tests (Mod 151): an Italian (or Swiss) company with an administrator, the global dictionary and tariffs, products with their
 * packaging levels, customers, container types, delivery notes and invoices driven through the API and the invoicing service.
 */
function pkgSetUp(object $test, string $country = 'IT', string $role = 'admin'): void
{
    $test->tenant = Tenant::create([
        'name' => 'Imballi '.Str::random(4), 'legal_name' => 'Imballi SA', 'country' => $country, 'default_currency' => $country === 'CH' ? 'CHF' : 'EUR',
    ]);
    app(TenantContext::class)->setTenant($test->tenant);

    (new PackagingComplianceTranslationsSeeder)->run();
    (new PackagingTariffSeeder)->run();

    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function pkgCustomer(array $overrides = []): Contact
{
    return Contact::create(array_merge([
        'type' => 'customer', 'company_name' => 'Cliente '.Str::random(4), 'email' => Str::lower(Str::random(6)).'@cliente.example', 'country' => 'IT',
        'vat_number' => 'IT'.random_int(10000000000, 99999999999), 'document_language' => 'it',
    ], $overrides));
}

function pkgProduct(string $name = 'Bottiglia'): Product
{
    return Product::create(['sku' => 'P-'.Str::random(6), 'name' => $name, 'unit_measure' => 'PZ']);
}

/**
 * Saves the packaging levels of a product through the API.
 *
 * @param  list<array<string, mixed>>  $levels
 */
function pkgSpec(object $test, Product $product, array $levels): void
{
    $test->putJson(PKG_API.'/products/'.$product->id.'/packaging-spec', ['levels' => $levels])->assertOk();
}

/**
 * The classic IT profile: 12 bottles per carton (paper, 0.4 kg) and 40 cartons per pallet (wood, 25 kg), the bottle itself in glass (0.35 kg).
 *
 * @return list<array<string, mixed>>
 */
function pkgItalianLevels(?string $palletContainerId = null): array
{
    return [
        ['level' => 'PRIMARY', 'material' => 'GLASS', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 0.35],
        ['level' => 'SECONDARY', 'material' => 'PAPER', 'units_per_package' => 12, 'packaging_unit_weight_kg' => 0.4],
        ['level' => 'TERTIARY', 'material' => 'WOOD', 'units_per_package' => 40, 'packaging_unit_weight_kg' => 25, 'returnable_container_type_id' => $palletContainerId],
    ];
}

function pkgContainer(object $test, string $code = 'EPAL', string $kind = 'EPAL_PALLET', float $deposit = 8.0, int $days = 30, string $currency = 'EUR', ?Product $product = null): ReturnableContainerType
{
    $id = (string) $test->postJson(PKG_API.'/packaging/container-types', [
        'code' => $code, 'container_type' => $kind, 'name' => 'Pallet '.$code, 'product_id' => $product?->id,
        'deposit_unit_value' => $deposit, 'currency' => $currency, 'max_return_days' => $days, 'is_active' => true,
    ])->assertCreated()->json('data.id');

    return ReturnableContainerType::query()->findOrFail($id);
}

/**
 * A draft sales invoice created through the invoicing service (it appends the environmental lines when the products have a packaging profile).
 *
 * @param  list<array{0: Product, 1: int|float, 2?: float, 3?: float}>  $lines  [product, quantity, unit price, VAT rate]
 * @param  array<string, mixed>  $header
 */
function pkgInvoice(object $test, Contact $customer, array $lines, array $header = []): SalesInvoice
{
    $items = array_map(static fn (array $line): array => [
        'product_id' => $line[0]->id, 'description' => $line[0]->name, 'quantity' => $line[1], 'unit_price' => $line[2] ?? 10.0, 'tax_rate' => $line[3] ?? 22.0,
    ], $lines);

    return app(InvoicingServiceInterface::class)->createInvoice(array_merge([
        'tenant_id' => $test->tenant->id, 'contact_id' => $customer->id, 'date' => '2026-03-10',
    ], $header), $items);
}

/**
 * A delivery note with one line per [product, quantity].
 *
 * @param  list<array{0: Product, 1: int|float}>  $lines
 */
function pkgNote(object $test, Contact $customer, array $lines, string $date = '2026-03-10'): SalesDeliveryNote
{
    $note = SalesDeliveryNote::create([
        'tenant_id' => $test->tenant->id, 'contact_id' => $customer->id, 'ddt_number' => 'DDT-'.Str::random(6), 'date' => $date, 'status' => 'draft',
    ]);

    foreach ($lines as $line) {
        SalesDeliveryNoteItem::create([
            'tenant_id' => $test->tenant->id, 'delivery_note_id' => $note->id, 'product_id' => $line[0]->id,
            'description' => $line[0]->name, 'quantity' => $line[1], 'uom' => 'PZ',
        ]);
    }

    return $note;
}

/**
 * Records a manual movement of returnable containers through the API.
 *
 * @param  array<string, mixed>  $extra
 */
function pkgMove(object $test, Contact $partner, ReturnableContainerType $container, string $movement, float $quantity, string $date, array $extra = []): array
{
    return $test->postJson(PKG_API.'/packaging/returnables/movements', array_merge([
        'partner_id' => $partner->id, 'partner_role' => 'CUSTOMER', 'container_type_id' => $container->id, 'movement_type' => $movement,
        'quantity' => $quantity, 'document_date' => $date,
    ], $extra))->assertCreated()->json('data');
}
