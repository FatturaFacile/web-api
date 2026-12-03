<?php

declare(strict_types=1);

use App\Models\PaymentTerm;
use App\Models\Product;
use App\Models\ProductCategory;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\BulkOperations\Models\BulkOperationSnapshot;

require_once __DIR__.'/BulkSupport.php';

uses(RefreshDatabase::class);

test('the preview counts the affected records and shows the values before and after', function (): void {
    bulkSetUp($this);
    $one = bulkProduct($this, 'A-1', ['sale_price' => '100.00']);
    $two = bulkProduct($this, 'B-2', ['sale_price' => '200.00']);
    bulkProduct($this, 'C-3', ['sale_price' => '300.00']);

    $response = $this->postJson(BULK_API.'/bulk-updates/preview', bulkUpdateBody([$one, $two], [['field' => 'sale_price', 'mode' => 'increase_percent', 'value' => '10']]))
        ->assertOk()
        ->assertJsonPath('data.affected_count', 2);

    $sample = collect($response->json('data.sample'))->keyBy('id');

    expect($sample[$one->id]['label'])->toBe('A-1 Product A-1')
        ->and((float) $sample[$one->id]['before']['sale_price'])->toBe(100.0)
        ->and($sample[$one->id]['after']['sale_price'])->toBe('110.00')
        ->and($sample[$two->id]['after']['sale_price'])->toBe('220.00')
        ->and((float) Product::query()->where('sku', 'A-1')->value('sale_price'))->toBe(100.0);
});

test('a mass price adjustment by percentage is applied in the queue and undone by the rollback', function (): void {
    bulkSetUp($this);
    $products = [bulkProduct($this, 'A-1', ['sale_price' => '100.00']), bulkProduct($this, 'B-2', ['sale_price' => '50.00'])];
    $untouched = bulkProduct($this, 'C-3', ['sale_price' => '75.00']);

    $operation = $this->postJson(BULK_API.'/bulk-updates', bulkUpdateBody($products, [['field' => 'sale_price', 'mode' => 'increase_percent', 'value' => 10]]))
        ->assertStatus(202)
        ->assertJsonPath('data.type', 'bulk_update')
        ->assertJsonPath('data.status', 'completed')
        ->assertJsonPath('data.total_rows', 2)
        ->assertJsonPath('data.success_rows', 2)
        ->assertJsonPath('data.can_rollback', true)
        ->assertJsonPath('data.summary.updated', 2)
        ->json('data');

    expect((float) Product::query()->where('sku', 'A-1')->value('sale_price'))->toBe(110.0)
        ->and((float) Product::query()->where('sku', 'B-2')->value('sale_price'))->toBe(55.0)
        ->and((float) $untouched->refresh()->sale_price)->toBe(75.0)
        ->and(BulkOperationSnapshot::query()->where('bulk_operation_id', $operation['id'])->where('action', 'updated')->count())->toBe(2);

    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")
        ->assertOk()
        ->assertJsonPath('data.status', 'rolled_back');

    expect((float) Product::query()->where('sku', 'A-1')->value('sale_price'))->toBe(100.0)
        ->and((float) Product::query()->where('sku', 'B-2')->value('sale_price'))->toBe(50.0);
});

test('the modes set, clear, decrease percent and fixed amounts change the field as named', function (): void {
    bulkSetUp($this);
    $product = bulkProduct($this, 'A-1', ['sale_price' => '100.00', 'cost_price' => '40.00', 'tax_rate' => '22', 'hs_code' => '8471']);

    $run = fn (array $change) => $this->postJson(BULK_API.'/bulk-updates', bulkUpdateBody([$product], [$change]))->assertStatus(202);

    $run(['field' => 'sale_price', 'mode' => 'decrease_percent', 'value' => '25']);
    expect((float) $product->refresh()->sale_price)->toBe(75.0);

    $run(['field' => 'sale_price', 'mode' => 'increase_amount', 'value' => '5,50']);
    expect((float) $product->refresh()->sale_price)->toBe(80.5);

    $run(['field' => 'cost_price', 'mode' => 'decrease_amount', 'value' => '10']);
    expect((float) $product->refresh()->cost_price)->toBe(30.0);

    $run(['field' => 'tax_rate', 'mode' => 'set', 'value' => '8.1']);
    expect((float) $product->refresh()->tax_rate)->toBe(8.1);

    $run(['field' => 'is_active', 'mode' => 'set', 'value' => 'no']);
    expect((bool) $product->refresh()->is_active)->toBeFalse();

    $run(['field' => 'category_name', 'mode' => 'clear']);
    expect($product->refresh()->category_id)->toBeNull();
});

test('a lookup field is set by the name of the referenced record', function (): void {
    bulkSetUp($this);
    $category = new ProductCategory;
    $category->forceFill(['tenant_id' => $this->tenant->id, 'name' => 'Hardware'])->save();
    $product = bulkProduct($this, 'A-1');

    $this->postJson(BULK_API.'/bulk-updates', bulkUpdateBody([$product], [['field' => 'category_name', 'mode' => 'set', 'value' => 'hardware']]))->assertStatus(202);
    expect($product->refresh()->category_id)->toBe($category->id);

    $this->postJson(BULK_API.'/bulk-updates', bulkUpdateBody([$product], [['field' => 'category_name', 'mode' => 'set', 'value' => 'Missing']]))->assertUnprocessable();
});

test('a selection by filters updates the matching records only', function (): void {
    bulkSetUp($this);
    bulkProduct($this, 'A-1', ['sale_price' => '10.00', 'is_active' => true]);
    bulkProduct($this, 'B-2', ['sale_price' => '10.00', 'is_active' => false]);

    $operation = $this->postJson(BULK_API.'/bulk-updates', [
        'entity' => 'products', 'filters' => ['is_active' => 'true'], 'changes' => [['field' => 'sale_price', 'mode' => 'increase_amount', 'value' => '5']],
    ])->assertStatus(202)->assertJsonPath('data.total_rows', 1)->json('data');

    expect((float) Product::query()->where('sku', 'A-1')->value('sale_price'))->toBe(15.0)
        ->and((float) Product::query()->where('sku', 'B-2')->value('sale_price'))->toBe(10.0)
        ->and($operation['success_rows'])->toBe(1);
});

test('a record whose new value breaks the field rules is reported and the others are still updated', function (): void {
    bulkSetUp($this);
    bulkProduct($this, 'CHEAP', ['sale_price' => '4.00']);
    bulkProduct($this, 'DEAR', ['sale_price' => '100.00']);

    $operation = $this->postJson(BULK_API.'/bulk-updates', [
        'entity' => 'products', 'filters' => ['unit_measure' => 'PZ'], 'changes' => [['field' => 'sale_price', 'mode' => 'decrease_amount', 'value' => '10']],
    ])->assertStatus(202)->json('data');

    expect($operation['success_rows'])->toBe(1)
        ->and($operation['error_rows'])->toBe(1)
        ->and($operation['has_error_report'])->toBeTrue()
        ->and((float) Product::query()->where('sku', 'CHEAP')->value('sale_price'))->toBe(4.0)
        ->and((float) Product::query()->where('sku', 'DEAR')->value('sale_price'))->toBe(90.0);

    $report = $this->get(BULK_API."/operations/{$operation['id']}/error-report")->assertOk()->streamedContent();
    expect($report)->toContain('CHEAP')->toContain('outside the allowed range');
});

test('invalid bulk updates are refused before anything is queued', function (): void {
    bulkSetUp($this);
    $product = bulkProduct($this, 'A-1');
    $update = fn (array $changes, array $extra = []) => $this->postJson(BULK_API.'/bulk-updates', bulkUpdateBody([$product], $changes, $extra));

    $update([['field' => 'sku', 'mode' => 'set', 'value' => 'X']])->assertUnprocessable();
    $update([['field' => 'hs_code', 'mode' => 'increase_percent', 'value' => '5']])->assertUnprocessable();
    $update([['field' => 'is_active', 'mode' => 'increase_amount', 'value' => '5']])->assertUnprocessable();
    $update([['field' => 'sale_price', 'mode' => 'set']])->assertUnprocessable();
    $update([['field' => 'sale_price', 'mode' => 'set', 'value' => 'abc']])->assertUnprocessable();
    $update([['field' => 'sale_price', 'mode' => 'explode', 'value' => '1']])->assertUnprocessable();
    $update([])->assertUnprocessable();
    $this->postJson(BULK_API.'/bulk-updates', ['entity' => 'products', 'changes' => [['field' => 'sale_price', 'mode' => 'set', 'value' => '1']]])->assertUnprocessable();
    $this->postJson(BULK_API.'/bulk-updates', ['entity' => 'invoices', 'ids' => [$product->id], 'changes' => [['field' => 'status', 'mode' => 'set', 'value' => 'x']]])->assertUnprocessable();
    $this->postJson(BULK_API.'/bulk-updates', ['entity' => 'products', 'ids' => ['00000000-0000-0000-0000-000000000000'], 'changes' => [['field' => 'sale_price', 'mode' => 'set', 'value' => '1']]])->assertUnprocessable();
});

test('payment terms of customers are updated in bulk through the term code', function (): void {
    bulkSetUp($this);
    $term = new PaymentTerm;
    $term->forceFill(['tenant_id' => $this->tenant->id, 'code' => 'NET60', 'name' => 'Net 60', 'days' => 60])->save();
    $customer = bulkCustomer($this, ['company_name' => 'Acme Srl', 'payment_terms_days' => 30]);

    $this->postJson(BULK_API.'/bulk-updates', ['entity' => 'customers', 'ids' => [$customer->id], 'changes' => [
        ['field' => 'payment_term_code', 'mode' => 'set', 'value' => 'NET60'],
        ['field' => 'payment_terms_days', 'mode' => 'set', 'value' => 60],
    ]])->assertStatus(202)->assertJsonPath('data.success_rows', 1);

    $customer->refresh();
    expect($customer->payment_term_id)->toBe($term->id)
        ->and((int) $customer->payment_terms_days)->toBe(60);
});
