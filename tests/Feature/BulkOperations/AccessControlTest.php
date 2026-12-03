<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/BulkSupport.php';

uses(RefreshDatabase::class);

test('the bulk endpoints need a signed-in member of a company', function (): void {
    $this->getJson(BULK_API.'/entities')->assertUnauthorized();
    $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'csv'])->assertUnauthorized();
    $this->getJson(BULK_API.'/operations')->assertUnauthorized();
});

test('a read-only accountant can browse the history and preview but can not import, export, update or roll back', function (): void {
    bulkSetUp($this);
    $product = bulkProduct($this, 'A-1', ['sale_price' => '100.00']);
    $operation = bulkRunImport($this, 'products', [['sku', 'name'], ['B-2', 'Beta']]);

    bulkActor($this, 'accountant_readonly');

    $this->getJson(BULK_API.'/entities')->assertOk();
    $this->getJson(BULK_API.'/operations')->assertOk();
    $this->getJson(BULK_API."/operations/{$operation['id']}")->assertOk();
    $this->getJson(BULK_API.'/data-quality/audit?entity=products')->assertOk();
    $this->postJson(BULK_API.'/bulk-updates/preview', bulkUpdateBody([$product], [['field' => 'sale_price', 'mode' => 'increase_percent', 'value' => '10']]))->assertOk();

    $this->post(BULK_API.'/imports', ['entity' => 'products', 'file' => bulkCsv([['sku', 'name'], ['C-3', 'Gamma']])], ['Accept' => 'application/json'])->assertForbidden();
    $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'csv'])->assertForbidden();
    $this->postJson(BULK_API.'/bulk-updates', bulkUpdateBody([$product], [['field' => 'sale_price', 'mode' => 'set', 'value' => '1']]))->assertForbidden();
    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")->assertForbidden();
    $this->putJson(BULK_API.'/data-quality/rules', ['entity_type' => 'products', 'rules' => [['rule_type' => 'integrity', 'rule_code' => 'price_outlier', 'is_enabled' => false]]])->assertForbidden();
    $this->postJson(BULK_API.'/data-quality/merge', ['entity' => 'products', 'survivor_id' => $product->id, 'duplicate_ids' => [$product->id]])->assertForbidden();

    expect((float) $product->refresh()->sale_price)->toBe(100.0);
});

test('a role outside finance has no access to the module at all', function (): void {
    bulkSetUp($this, 'sales_manager');

    $this->getJson(BULK_API.'/entities')->assertForbidden();
    $this->getJson(BULK_API.'/operations')->assertForbidden();
});

test('the data quality rules of one company do not leak to another', function (): void {
    bulkSetUp($this);
    $this->putJson(BULK_API.'/data-quality/rules', ['entity_type' => 'customers', 'rules' => [['rule_type' => 'integrity', 'rule_code' => 'invalid_iban', 'is_enabled' => false]]])->assertOk();

    bulkActor($this, 'accountant', $this->otherTenant);

    $rules = collect($this->getJson(BULK_API.'/data-quality/rules?entity=customers')->json('data.rules'))->keyBy(fn (array $rule): string => $rule['rule_type'].':'.$rule['rule_code']);
    expect($rules['integrity:invalid_iban']['is_enabled'])->toBeTrue();
});
