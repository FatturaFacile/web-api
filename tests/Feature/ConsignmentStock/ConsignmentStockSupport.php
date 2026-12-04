<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\ConsignmentStockTranslationsSeeder;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Str;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;
use Modules\Inventory\Models\Warehouse;
use Modules\Logistics\Services\WarehouseStockService;
use Modules\Procurement\Models\Supplier;

require_once __DIR__.'/../Logistics/fixtures.php';

const CS_API = '/api/v1/consignment-stock';

/**
 * Builders of the consignment stock tests (Mod 186): an Italian company with an administrator, the dictionaries, a main warehouse with 100 pieces of a product,
 * a customer, and agreements and dispatches driven through the API.
 */
function csSetUp(object $test, string $role = 'admin'): void
{
    $test->seed(TranslationSeeder::class);
    (new ConsignmentStockTranslationsSeeder)->run();

    $test->tenant = logisticsTenant('Deposito Alfa');
    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);

    $test->stock = app(WarehouseStockService::class);
    $test->main = tfrWarehouse((string) $test->tenant->id, 'MAIN');
    $test->product = tfrProduct((string) $test->tenant->id, 'CS-1', 10, 30);
    $test->customer = tfrCustomer((string) $test->tenant->id, 'Cliente Deposito');
    $test->stock->receiveOpeningStock((string) $test->main->id, (string) $test->product->id, 100);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function csAgreement(object $test, ?Contact $partner = null, array $overrides = []): string
{
    $response = $test->postJson(CS_API.'/agreements', array_merge([
        'partner_id' => (string) ($partner ?? $test->customer)->id,
        'direction' => 'outbound_at_customer',
        'agreement_type' => 'consignment_call_off_stock',
    ], $overrides))->assertCreated();

    return (string) $response->json('data.id');
}

/**
 * Dispatches `$quantity` pieces of the product to the partner of the agreement; returns the response data.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function csDispatch(object $test, string $agreementId, float $quantity, ?string $date = null, array $overrides = [], ?Product $product = null): array
{
    return $test->postJson(CS_API.'/agreements/'.$agreementId.'/dispatch', array_merge([
        'origin_warehouse_id' => (string) $test->main->id,
        'delivery_date' => $date,
        'lines' => [['product_id' => (string) ($product ?? $test->product)->id, 'quantity' => $quantity]],
    ], $overrides))->assertCreated()->json('data');
}

/** A supplier contact with its procurement supplier record, the partner of a passive consignment. */
function csSupplier(object $test): Contact
{
    $contact = Contact::create(['id' => (string) Str::uuid7(), 'tenant_id' => $test->tenant->id, 'company_name' => 'Fornitore Deposito Srl', 'type' => 'supplier', 'country' => 'IT']);
    Supplier::factory()->create(['tenant_id' => $test->tenant->id, 'contact_id' => $contact->id]);

    return $contact;
}

function csOnHand(object $test, Warehouse|string $warehouse, ?Product $product = null): float
{
    return $test->stock->onHand((string) ($warehouse instanceof Warehouse ? $warehouse->id : $warehouse), (string) ($product ?? $test->product)->id);
}

/** Moves the statutory deadline of every lot of the agreement to `$deadline` (the clock of the tests does not run for a year). */
function csSetDeadline(string $agreementId, string $deadline): void
{
    ConsignmentStockLotPosition::query()->where('agreement_id', $agreementId)->get()->each(
        static fn (ConsignmentStockLotPosition $lot) => $lot->forceFill(['statutory_1year_deadline_date' => $deadline])->save(),
    );
}
