<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;

require_once __DIR__.'/GroupConsolidationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    gcSetUp($this);
    $this->perimeterId = gcPerimeter($this);
    $this->holdingId = gcNodeApi($this, $this->perimeterId, 'H', ['name' => 'Holding SA']);
    $this->subId = gcNodeApi($this, $this->perimeterId, 'S', [
        'parent_node_id' => $this->holdingId, 'name' => 'Filiale Srl', 'country' => 'IT', 'functional_currency' => 'EUR', 'direct_ownership_pct' => 85,
    ]);
});

test('a JSON reporting package is imported, balanced and shown with its lines', function (): void {
    gcUpload($this, $this->holdingId, gcHoldingPackage())->assertCreated();

    $package = $this->getJson(GC_API."/nodes/{$this->holdingId}/package")->assertOk();

    expect($package->json('data.source'))->toBe('upload')
        ->and($package->json('data.lines_count'))->toBe(7)
        ->and($package->json('data.is_balanced'))->toBeTrue()
        ->and(collect($package->json('data.lines'))->pluck('account_code')->all())->toContain('1110')->toContain('4000');
});

test('a package that does not balance is stored but flagged and blocks the validation', function (): void {
    $lines = gcHoldingPackage();
    $lines[0]['debit'] = 999;

    gcUpload($this, $this->holdingId, $lines)->assertCreated()->assertJsonPath('data.is_balanced', false);
    $this->getJson(GC_API."/nodes/{$this->holdingId}/package")->assertOk()->assertJsonPath('data.is_balanced', false);
});

test('a line with an unknown intercompany tag or counterparty is rejected', function (): void {
    $lines = gcHoldingPackage();
    $lines[1]['ic_tag'] = 'bogus';
    gcUpload($this, $this->holdingId, $lines)->assertUnprocessable()->assertJsonPath('code', 'package_ic_tag_invalid');

    $lines = gcHoldingPackage();
    $lines[1]['counterparty'] = 'NOPE';
    gcUpload($this, $this->holdingId, $lines)->assertUnprocessable()->assertJsonPath('code', 'package_counterparty_unknown');
});

test('a file that is not a package is rejected', function (): void {
    $file = UploadedFile::fake()->createWithContent('broken.json', '{not json');

    $this->post(GC_API."/nodes/{$this->holdingId}/package/import", ['file' => $file], ['Accept' => 'application/json'])->assertUnprocessable();
    $this->postJson(GC_API."/nodes/{$this->holdingId}/package/import", [])->assertUnprocessable();
});

test('a CSV package is parsed with its intercompany tags', function (): void {
    $csv = "account_code,account_name,nature,debit,credit,counterparty,ic_tag\n"
        ."1000,Cash,asset,1000,0,,\n"
        ."2010,Intercompany payable,liability,0,400,H,ic_payable\n"
        ."3000,Share capital,equity,0,600,,\n";
    $file = UploadedFile::fake()->createWithContent('package.csv', $csv);

    $this->post(GC_API."/nodes/{$this->subId}/package/import", ['file' => $file], ['Accept' => 'application/json'])->assertCreated();

    $lines = collect($this->getJson(GC_API."/nodes/{$this->subId}/package")->json('data.lines'))->keyBy('account_code');

    expect($lines['2010']['ic_tag'])->toBe('ic_payable')->and($lines['2010']['counterparty'])->toBe('H');
});

test('importing again replaces the package and deleting removes it', function (): void {
    gcUpload($this, $this->holdingId, gcHoldingPackage())->assertCreated();
    gcUpload($this, $this->holdingId, gcHoldingPackage())->assertCreated();

    $this->getJson(GC_API."/nodes/{$this->holdingId}/package")->assertOk()->assertJsonPath('data.lines_count', 7);

    $this->deleteJson(GC_API."/nodes/{$this->holdingId}/package")->assertOk();
    $this->getJson(GC_API."/nodes/{$this->holdingId}/package")->assertOk()->assertJsonPath('data', null);
});

test('a package cannot be extracted for an external entity', function (): void {
    $this->postJson(GC_API."/nodes/{$this->subId}/package/extract")->assertUnprocessable()->assertJsonPath('code', 'node_is_external');
});

test('the package of another company cannot be read or replaced', function (): void {
    gcUpload($this, $this->holdingId, gcHoldingPackage())->assertCreated();

    gcActAs($this, $this->outsider, $this->otherTenant);

    $this->getJson(GC_API."/nodes/{$this->holdingId}/package")->assertNotFound();
    $this->deleteJson(GC_API."/nodes/{$this->holdingId}/package")->assertNotFound();
    gcUpload($this, $this->holdingId, gcHoldingPackage())->assertNotFound();
});

test('a reader cannot import a package', function (): void {
    gcActAs($this, $this->reader);

    gcUpload($this, $this->holdingId, gcHoldingPackage())->assertForbidden();
    $this->getJson(GC_API."/nodes/{$this->holdingId}/package")->assertOk();
});

test('the exchange rates are replaced as a set and read back', function (): void {
    $this->putJson(GC_API."/perimeters/{$this->perimeterId}/fx-rates", ['rates' => [
        ['currency' => 'EUR', 'rate_type' => 'closing', 'rate' => 0.95],
        ['currency' => 'EUR', 'rate_type' => 'average', 'rate' => 0.97],
    ]])->assertOk();

    $rates = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/fx-rates")->assertOk()->json('data');

    expect($rates)->toHaveCount(2)
        ->and(collect($rates)->firstWhere('rate_type', 'closing')['rate'])->toBe('0.95000000');

    $this->putJson(GC_API."/perimeters/{$this->perimeterId}/fx-rates", ['rates' => [['currency' => 'EUR', 'rate_type' => 'closing', 'rate' => 0]]])->assertUnprocessable();
    $this->putJson(GC_API."/perimeters/{$this->perimeterId}/fx-rates", ['rates' => [['currency' => 'EUR', 'rate_type' => 'bogus', 'rate' => 1]]])->assertUnprocessable();
});

test('the account mappings are replaced as a set and read back', function (): void {
    $this->putJson(GC_API."/perimeters/{$this->perimeterId}/account-mappings", ['mappings' => [
        ['node_id' => $this->subId, 'source_account_code' => '6100', 'group_account_code' => '5200'],
    ]])->assertOk();

    $mappings = $this->getJson(GC_API."/perimeters/{$this->perimeterId}/account-mappings")->assertOk()->json('data');

    expect($mappings)->toHaveCount(1)
        ->and($mappings[0]['source_account_code'])->toBe('6100')
        ->and($mappings[0]['group_account_code'])->toBe('5200');
});

test('an unrealized profit lot is created, calculated, changed and deleted', function (): void {
    $created = $this->postJson(GC_API."/perimeters/{$this->perimeterId}/inventory-eliminations", [
        'kind' => 'inventory',
        'seller_node_id' => $this->holdingId,
        'buyer_node_id' => $this->subId,
        'item_reference' => 'SKU-9',
        'remaining_quantity' => 20,
        'unit_transfer_price' => 10,
        'seller_margin_pct' => 25,
    ])->assertCreated();

    $id = (string) $created->json('data.id');
    expect($created->json('data.item_reference'))->toBe('SKU-9');

    $calculated = $this->postJson(GC_API."/perimeters/{$this->perimeterId}/inventory-eliminations/calculate")->assertOk();

    expect($calculated->json('data.items'))->toHaveCount(1)
        ->and($calculated->json('data.items.0.remaining_value'))->toBe('200.0000')
        ->and($calculated->json('data.items.0.item_reference'))->toBe('SKU-9');

    $this->putJson(GC_API."/inventory-eliminations/{$id}", ['remaining_quantity' => 40])->assertOk();
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/inventory-eliminations")->assertOk()->assertJsonCount(1, 'data');

    $this->deleteJson(GC_API."/inventory-eliminations/{$id}")->assertOk();
    $this->getJson(GC_API."/perimeters/{$this->perimeterId}/inventory-eliminations")->assertOk()->assertJsonCount(0, 'data');
});

test('a lot needs distinct entities of the perimeter and a margin between 0 and 100', function (): void {
    $base = [
        'kind' => 'inventory', 'seller_node_id' => $this->holdingId, 'buyer_node_id' => $this->subId,
        'item_reference' => 'X', 'remaining_quantity' => 1, 'unit_transfer_price' => 1, 'seller_margin_pct' => 10,
    ];
    $url = GC_API."/perimeters/{$this->perimeterId}/inventory-eliminations";

    $this->postJson($url, array_merge($base, ['buyer_node_id' => $this->holdingId]))->assertUnprocessable();
    $this->postJson($url, array_merge($base, ['seller_margin_pct' => 150]))->assertUnprocessable();
    $this->postJson($url, array_merge($base, ['kind' => 'bogus']))->assertUnprocessable();
    $this->postJson($url, array_merge($base, ['seller_node_id' => (string) \Illuminate\Support\Str::uuid()]))->assertUnprocessable()->assertJsonPath('code', 'lot_nodes_invalid');
});
