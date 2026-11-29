<?php

declare(strict_types=1);

use Illuminate\Database\Eloquent\Model;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Storage;
use Modules\PoolWellness\Application\Contracts\VanStockGateway;
use Modules\PoolWellness\Events\PoolServiceVisitCompleted;
use Modules\PoolWellness\Models\RegisterEntry;
use Modules\PoolWellness\Models\ServiceVisit;
use Modules\PoolWellness\Models\ServiceVisitConsumable;
use Modules\PoolWellness\Models\WaterChemistryLog;

require_once __DIR__.'/PoolSupport.php';

uses(RefreshDatabase::class);

const POOL_PNG = 'data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==';

/**
 * A planned opening visit of an installation with a contract; returns the visit id.
 *
 * @param  array<string, mixed>  $installation
 * @param  array<string, mixed>  $contract
 */
function poolPlannedVisit(object $test, array $installation = [], array $contract = []): string
{
    $pool = poolInstallation($test, array_merge(['name' => 'Villa Rossi'], $installation));
    poolContract($test, $pool, $contract);
    $test->postJson(POOL_API.'/campaigns', ['campaign_type' => 'OPENING', 'from' => '2027-03-01', 'to' => '2027-03-31'])->assertCreated();

    return (string) ServiceVisit::query()->where('installation_id', (string) $pool->id)->value('id');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function poolCompletion(object $test, array $overrides = []): array
{
    return array_merge([
        'readings' => poolReadings(['ph' => 7.4, 'tds_mg_l' => 1000]),
        'checklist' => [['code' => 'COVER_REMOVAL', 'done' => true], ['code' => 'FILTER_BACKWASH', 'done' => true, 'note' => '5 minutes'], ['code' => 'CHEMICAL_DOSING', 'done' => true]],
        'technician_notes' => 'Water clear after treatment.',
    ], $overrides);
}

test('completing a visit logs the water, deducts the van stock in kilograms, stages the extra consumables for invoicing and enters the backwash', function (): void {
    poolSetUp($this);
    Event::fake([PoolServiceVisitCompleted::class]);
    $van = poolFakeVanStock();
    $warehouse = poolVan($this);
    $product = poolProduct($this);
    $id = poolPlannedVisit($this);

    $response = $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, [
        'van_warehouse_id' => (string) $warehouse->id,
        'consumables' => [
            ['product_id' => (string) $product->id, 'chemical_code' => 'PH_MINUS_GRANULES', 'description' => 'pH Minus granulare', 'quantity' => 1400, 'unit' => 'G', 'from_van_stock' => true],
            ['description' => 'Replacement skimmer basket', 'quantity' => 1, 'unit' => 'PCS', 'unit_price' => 18.5, 'from_van_stock' => false],
        ],
        'water_makeup_m3' => 2.5,
    ]))->assertOk();

    expect($response->json('data.visit.status'))->toBe('COMPLETED')
        ->and($response->json('data.visit.backwash_performed'))->toBeTrue()
        ->and($response->json('data.visit.water_makeup_m3'))->toBe(2.5)
        ->and($response->json('data.visit.chemistry_log.compliance_status'))->toBe('COMPLIANT')
        ->and($response->json('data.visit.chemistry_log.lsi.state'))->toBe('BALANCED')
        ->and(collect($response->json('data.visit.checklist'))->firstWhere('code', 'FILTER_BACKWASH')['done'])->toBeTrue()
        ->and(collect($response->json('data.visit.checklist'))->firstWhere('code', 'BOTTOM_VACUUMING')['done'])->toBeFalse()
        ->and($response->json('data.stock_movements'))->toBe(1)
        ->and($response->json('data.billable_lines'))->toHaveCount(2)
        ->and($response->json('data.billable_lines.0.invoice_channel'))->toBe('FATTURAPA')
        // 1.4 kg at the 6.50 EUR sale price per kg = 9.10 EUR net
        ->and($response->json('data.billable_lines.0.total_net'))->toBe(9.1)
        ->and($response->json('data.billable_lines.0.vat_rate'))->toBe(22.0)
        ->and($van->deductions)->toHaveCount(1)
        ->and($van->deductions[0]['quantity'])->toBe(1.4)
        ->and($van->deductions[0]['warehouse'])->toBe((string) $warehouse->id)
        ->and($van->deductions[0]['cost'])->toBe(3.2)
        ->and(WaterChemistryLog::query()->where('visit_id', $id)->count())->toBe(1)
        ->and(RegisterEntry::query()->where('visit_id', $id)->pluck('entry_type')->map(fn ($type) => $type->value)->sort()->values()->all())->toBe(['FILTER_BACKWASH', 'WATER_MAKEUP']);
    Event::assertDispatched(PoolServiceVisitCompleted::class, fn (PoolServiceVisitCompleted $event): bool => $event->visitId === $id && $event->stockMovements === 1 && $event->billableLines === 2);

    $pending = $this->getJson(POOL_API.'/billing/pending-lines')->assertOk();

    expect($pending->json('data'))->toHaveCount(1)
        ->and($pending->json('data.0.invoice_channel'))->toBe('FATTURAPA')
        ->and($pending->json('data.0.total_net'))->toBe(27.6)
        ->and($pending->json('data.0.lines'))->toHaveCount(2);
});

test('the consumables of an all-inclusive contract are included and nothing is billed', function (): void {
    poolSetUp($this);
    $van = poolFakeVanStock();
    $warehouse = poolVan($this);
    $product = poolProduct($this);
    $id = poolPlannedVisit($this, [], ['contract_type' => 'FIXED_ALL_INCLUSIVE']);

    $response = $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, [
        'van_warehouse_id' => (string) $warehouse->id,
        'consumables' => [['product_id' => (string) $product->id, 'description' => 'pH Minus granulare', 'quantity' => 500, 'unit' => 'G', 'from_van_stock' => true]],
    ]))->assertOk();

    expect($response->json('data.billable_lines'))->toBe([])
        ->and($response->json('data.visit.consumables.0.billing_status'))->toBe('INCLUDED')
        ->and($van->deductions)->toHaveCount(1);
    $this->getJson(POOL_API.'/billing/pending-lines')->assertOk()->assertJsonCount(0, 'data');
});

test('a Swiss customer is billed through the QR-Bill channel', function (): void {
    poolSetUp($this);
    poolFakeVanStock();
    $id = poolPlannedVisit($this, ['name' => 'Thermalis', 'country' => 'CH', 'standard_profile' => 'SIA_385_9']);

    $response = $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, ['consumables' => [['description' => 'Algaecide', 'quantity' => 2, 'unit' => 'L', 'unit_price' => 12]]]))->assertOk();

    expect($response->json('data.billable_lines.0.invoice_channel'))->toBe('QR_BILL')
        ->and($response->json('data.billable_lines.0.vat_rate'))->toBe(8.1)
        ->and($response->json('data.billable_lines.0.total_net'))->toBe(24.0);
});

test('stock cannot be deducted without choosing the van warehouse', function (): void {
    poolSetUp($this);
    poolFakeVanStock();
    $product = poolProduct($this);
    $id = poolPlannedVisit($this);

    $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, ['consumables' => [['product_id' => (string) $product->id, 'description' => 'pH Minus', 'quantity' => 100, 'unit' => 'G', 'from_van_stock' => true]]]))
        ->assertUnprocessable()->assertJsonPath('code', 'van_warehouse_required');

    expect(ServiceVisit::query()->findOrFail($id)->status->value)->toBe('PLANNED')
        ->and(ServiceVisitConsumable::query()->count())->toBe(0);
});

test('a visit is completed once', function (): void {
    poolSetUp($this);
    $id = poolPlannedVisit($this);

    $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this))->assertOk();
    $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this))->assertUnprocessable()->assertJsonPath('code', 'visit_not_open');
    $this->postJson(POOL_API.'/visits/00000000-0000-7000-8000-000000000000/complete', poolCompletion($this))->assertNotFound();
});

test('the photos before and after are stored on the private disk and a file that is not an image is refused without touching the visit', function (): void {
    poolSetUp($this);
    Storage::fake('local');
    $id = poolPlannedVisit($this);

    $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, ['photos' => [['kind' => 'BEFORE', 'data_url' => 'data:image/png;base64,'.base64_encode('not an image')]]]))
        ->assertUnprocessable()->assertJsonPath('code', 'invalid_photo');
    expect(ServiceVisit::query()->findOrFail($id)->status->value)->toBe('PLANNED');

    $response = $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, ['photos' => [['kind' => 'BEFORE', 'data_url' => POOL_PNG], ['kind' => 'AFTER', 'data_url' => POOL_PNG]]]))->assertOk();
    $photos = $response->json('data.visit.photos');

    expect($photos)->toHaveCount(2)
        ->and(collect($photos)->pluck('kind')->all())->toBe(['BEFORE', 'AFTER']);
    foreach ($photos as $photo) {
        Storage::disk('local')->assertExists($photo['path']);
        expect($photo['path'])->toStartWith('pool-wellness/'.$this->tenant->id.'/'.$id.'/');
    }
});

test('a failure while deducting the stock rolls the visit back and removes the stored photos', function (): void {
    poolSetUp($this);
    Storage::fake('local');
    $warehouse = poolVan($this);
    $product = poolProduct($this);
    app()->instance(VanStockGateway::class, new class implements VanStockGateway
    {
        public function deduct(string $productId, float $quantity, string $warehouseId, Model $reference, float $unitCost, string $note): bool
        {
            throw new RuntimeException('Warehouse locked');
        }
    });
    $id = poolPlannedVisit($this);

    $this->withoutExceptionHandling();
    expect(fn () => $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, [
        'van_warehouse_id' => (string) $warehouse->id,
        'photos' => [['kind' => 'AFTER', 'data_url' => POOL_PNG]],
        'consumables' => [['product_id' => (string) $product->id, 'description' => 'pH Minus', 'quantity' => 100, 'unit' => 'G', 'from_van_stock' => true]],
    ])))->toThrow(RuntimeException::class, 'Warehouse locked');

    expect(ServiceVisit::query()->findOrFail($id)->status->value)->toBe('PLANNED')
        ->and(ServiceVisitConsumable::query()->count())->toBe(0)
        ->and(WaterChemistryLog::query()->count())->toBe(0)
        ->and(Storage::disk('local')->allFiles())->toBe([]);
});

test('the customer visit report summarises readings, Langelier status, chemicals, tasks and photos in JSON and as printable HTML', function (): void {
    poolSetUp($this);
    Storage::fake('local');
    poolFakeVanStock();
    $owner = poolOwner($this, 'Famiglia Rossi');
    $id = poolPlannedVisit($this, ['customer_id' => (string) $owner->id, 'address_line' => 'Via dei Platani 12']);
    $this->postJson(POOL_API.'/visits/'.$id.'/complete', poolCompletion($this, [
        'consumables' => [['description' => 'pH Minus granulare', 'quantity' => 1.4, 'unit' => 'KG', 'unit_price' => 6.5]],
        'photos' => [['kind' => 'AFTER', 'data_url' => POOL_PNG]],
    ]))->assertOk();

    $report = $this->getJson(POOL_API.'/visits/'.$id.'/report')->assertOk();

    expect($report->json('data.number'))->toBe('PWV-2027-000001')
        ->and($report->json('data.customer_name'))->toBe('Famiglia Rossi')
        ->and($report->json('data.installation.address'))->toContain('Via dei Platani 12')
        ->and($report->json('data.lsi.state'))->toBe('BALANCED')
        ->and($report->json('data.compliance.status'))->toBe('COMPLIANT')
        ->and($report->json('data.readings.ph'))->toBe(7.4)
        ->and($report->json('data.chemicals_added.0.description'))->toBe('pH Minus granulare')
        ->and(collect($report->json('data.tasks'))->firstWhere('code', 'COVER_REMOVAL')['done'])->toBeTrue()
        ->and($report->json('data.photos.0.kind'))->toBe('AFTER');

    $html = $this->withHeader('Accept-Language', 'it')->get(POOL_API.'/visits/'.$id.'/report/print')->assertOk();

    expect($html->headers->get('Content-Type'))->toContain('text/html')
        ->and($html->getContent())->toContain('PWV-2027-000001')
        ->and($html->getContent())->toContain('Rapporto di intervento')
        ->and($html->getContent())->toContain('Famiglia Rossi')
        ->and($html->getContent())->toContain('Equilibrata');
});

test('the readings of a visit are optional and a visit can be completed with the checklist alone', function (): void {
    poolSetUp($this);
    $id = poolPlannedVisit($this);

    $this->postJson(POOL_API.'/visits/'.$id.'/complete', ['checklist' => [['code' => 'COVER_REMOVAL', 'done' => true]]])->assertOk()->assertJsonPath('data.visit.chemistry_log', null)->assertJsonPath('data.visit.backwash_performed', false);
    expect(WaterChemistryLog::query()->count())->toBe(0);
});

test('the completion payload is validated', function (): void {
    poolSetUp($this);
    $id = poolPlannedVisit($this);

    $this->postJson(POOL_API.'/visits/'.$id.'/complete', ['checklist' => [['code' => 'FLY_TO_MOON', 'done' => true]]])->assertUnprocessable()->assertJsonValidationErrors(['checklist.0.code']);
    $this->postJson(POOL_API.'/visits/'.$id.'/complete', ['consumables' => [['description' => 'x', 'quantity' => 0, 'unit' => 'G']]])->assertUnprocessable()->assertJsonValidationErrors(['consumables.0.quantity']);
    $this->postJson(POOL_API.'/visits/'.$id.'/complete', ['consumables' => [['description' => 'x', 'quantity' => 1, 'unit' => 'BARREL']]])->assertUnprocessable()->assertJsonValidationErrors(['consumables.0.unit']);
    $this->postJson(POOL_API.'/visits/'.$id.'/complete', ['photos' => [['kind' => 'DURING', 'data_url' => POOL_PNG]]])->assertUnprocessable()->assertJsonValidationErrors(['photos.0.kind']);
    $this->postJson(POOL_API.'/visits/'.$id.'/complete', ['readings' => ['free_chlorine_mg_l' => 1]])->assertUnprocessable()->assertJsonValidationErrors(['readings.ph']);
});
