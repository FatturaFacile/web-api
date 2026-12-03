<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\ProductCategory;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\BulkOperations\Models\BulkDataQualityRule;
use Modules\BulkOperations\Models\BulkOperationSnapshot;

require_once __DIR__.'/BulkSupport.php';

uses(RefreshDatabase::class);

test('the audit scores the stored records, lists the integrity issues and counts the duplicate groups', function (): void {
    bulkSetUp($this);
    bulkCustomer($this, ['company_name' => 'Good Srl', 'vat_number' => 'IT01234567897', 'email' => 'good@example.it']);
    $badVat = bulkCustomer($this, ['company_name' => 'Bad VAT Srl', 'vat_number' => 'IT01234567890', 'email' => 'bad@example.it']);
    $noFiscal = bulkCustomer($this, ['company_name' => 'No Fiscal Srl', 'email' => 'nofiscal@example.it']);
    bulkCustomer($this, ['company_name' => 'Twin One Srl', 'vat_number' => 'IT01234567897', 'email' => 'twin@example.it']);
    bulkCustomer($this, ['company_name' => 'Twin Two Srl', 'vat_number' => 'it01234567897', 'email' => 'TWIN@example.it']);

    $response = $this->getJson(BULK_API.'/data-quality/audit?entity=customers')->assertOk();
    $issues = collect($response->json('data.issues'))->keyBy('rule_code');
    $duplicates = collect($response->json('data.duplicate_groups'))->keyBy('key_code');

    expect($response->json('data.total_records'))->toBe(5)
        ->and($response->json('data.scanned_records'))->toBe(5)
        ->and($issues['invalid_vat']['affected_count'])->toBe(1)
        ->and($issues['invalid_vat']['sample_ids'])->toBe([$badVat->id])
        ->and($issues['missing_fiscal_identifier']['affected_count'])->toBe(1)
        ->and($issues['missing_fiscal_identifier']['sample_ids'])->toBe([$noFiscal->id])
        ->and($duplicates['vat_number'])->toMatchArray(['groups' => 1, 'records' => 3])
        ->and($duplicates['email'])->toMatchArray(['groups' => 1, 'records' => 2])
        ->and($response->json('data.score'))->toBeLessThan(100.0)
        ->and($response->json('data.score'))->toBeGreaterThanOrEqual(0.0);
});

test('a clean entity scores one hundred and an empty one is not an error', function (): void {
    bulkSetUp($this);

    $this->getJson(BULK_API.'/data-quality/audit?entity=customers')->assertOk()->assertJsonPath('data.score', 100)->assertJsonPath('data.total_records', 0);

    bulkCustomer($this, ['company_name' => 'Good Srl', 'vat_number' => 'IT01234567897', 'email' => 'good@example.it']);
    $this->getJson(BULK_API.'/data-quality/audit?entity=customers')->assertOk()->assertJsonPath('data.score', 100)->assertJsonPath('data.issues', []);

    $this->getJson(BULK_API.'/data-quality/audit')->assertUnprocessable();
    $this->getJson(BULK_API.'/data-quality/audit?entity=nothing')->assertUnprocessable();
});

test('records that point at a missing record are reported as orphan references', function (): void {
    bulkSetUp($this);
    $category = new ProductCategory;
    $category->forceFill(['tenant_id' => $this->tenant->id, 'name' => 'Gone'])->save();
    bulkProduct($this, 'A-1', ['category_id' => $category->id]);
    // The category is deleted (soft) after the product was linked to it
    $category->delete();

    $issues = collect($this->getJson(BULK_API.'/data-quality/audit?entity=products')->assertOk()->json('data.issues'))->keyBy('rule_code');

    expect($issues['orphan_reference']['affected_count'])->toBe(1)
        ->and($issues['orphan_reference']['severity'])->toBe('error');
});

test('the rules of an entity list the catalog and a tenant can switch a rule off or change its severity', function (): void {
    bulkSetUp($this);

    $rules = collect($this->getJson(BULK_API.'/data-quality/rules?entity=customers')->assertOk()->json('data.rules'));
    $byKey = $rules->keyBy(fn (array $rule): string => $rule['rule_type'].':'.$rule['rule_code']);

    expect($byKey->keys()->all())->toContain('normalization:iban', 'normalization:vat', 'integrity:invalid_iban', 'integrity:missing_fiscal_identifier', 'deduplication:dedupe_vat_number')
        ->and($byKey['integrity:invalid_iban'])->toMatchArray(['is_enabled' => true, 'severity' => 'error'])
        ->and($byKey['integrity:invalid_vat']['severity'])->toBe('warning');

    $this->putJson(BULK_API.'/data-quality/rules', ['entity_type' => 'customers', 'rules' => [
        ['rule_type' => 'integrity', 'rule_code' => 'invalid_iban', 'is_enabled' => true, 'severity' => 'warning'],
        ['rule_type' => 'integrity', 'rule_code' => 'invalid_vat', 'is_enabled' => false],
        ['rule_type' => 'normalization', 'rule_code' => 'phone', 'is_enabled' => false],
    ]])->assertOk();

    expect(BulkDataQualityRule::query()->where('entity_type', 'customers')->count())->toBe(3);

    $saved = collect($this->getJson(BULK_API.'/data-quality/rules?entity=customers')->json('data.rules'))->keyBy(fn (array $rule): string => $rule['rule_type'].':'.$rule['rule_code']);
    expect($saved['integrity:invalid_iban']['severity'])->toBe('warning')
        ->and($saved['integrity:invalid_vat']['is_enabled'])->toBeFalse()
        ->and($saved['normalization:phone']['is_enabled'])->toBeFalse();

    // Saving again updates the rows instead of adding new ones
    $this->putJson(BULK_API.'/data-quality/rules', ['entity_type' => 'customers', 'rules' => [['rule_type' => 'integrity', 'rule_code' => 'invalid_vat', 'is_enabled' => true]]])->assertOk();
    expect(BulkDataQualityRule::query()->where('entity_type', 'customers')->count())->toBe(3);

    $this->putJson(BULK_API.'/data-quality/rules', ['entity_type' => 'customers', 'rules' => [['rule_type' => 'integrity', 'rule_code' => 'no_such_rule', 'is_enabled' => true]]])->assertUnprocessable();
    $this->putJson(BULK_API.'/data-quality/rules', ['entity_type' => 'customers', 'rules' => [['rule_type' => 'integrity', 'rule_code' => 'invalid_iban', 'is_enabled' => true, 'severity' => 'fatal']]])->assertUnprocessable();
});

test('the tenant rules drive the import: a downgraded check lets the row in and a disabled normalizer keeps the raw value', function (): void {
    bulkSetUp($this);
    $this->putJson(BULK_API.'/data-quality/rules', ['entity_type' => 'customers', 'rules' => [
        ['rule_type' => 'integrity', 'rule_code' => 'invalid_iban', 'is_enabled' => true, 'severity' => 'warning'],
        ['rule_type' => 'normalization', 'rule_code' => 'lowercase_email', 'is_enabled' => false],
    ]])->assertOk();

    $operation = bulkRunImport($this, 'customers', [['company_name', 'iban', 'email'], ['Gamma Srl', 'CH9300762011623852958', 'Gamma@Example.IT']]);

    expect($operation['success_rows'])->toBe(1)
        ->and($operation['error_rows'])->toBe(0);

    $contact = Contact::query()->firstOrFail();
    // The e-mail setter of the contact lower-cases by itself, the stored IBAN is the one of the file
    expect($contact->iban)->toBe('CH9300762011623852958');
});

test('an import can switch normalizers on or off for one run', function (): void {
    bulkSetUp($this);

    $off = bulkRunImport($this, 'customers', [['company_name', 'first_name'], ['Acme Srl', '  ANNA   maria ']], ['normalizations' => []]);
    expect($off['success_rows'])->toBe(1)
        ->and(Contact::query()->value('first_name'))->toBe('  ANNA   maria ');

    Contact::query()->delete();

    bulkRunImport($this, 'customers', [['company_name', 'first_name'], ['Acme Srl', '  ANNA   maria ']], ['normalizations' => ['trim', 'collapse_spaces']]);
    expect(Contact::query()->value('first_name'))->toBe('ANNA maria');
});

test('the duplicate groups of a dedupe key list their records side by side', function (): void {
    bulkSetUp($this);
    bulkCustomer($this, ['company_name' => 'Twin One Srl', 'vat_number' => 'IT01234567897']);
    bulkCustomer($this, ['company_name' => 'Twin Two Srl', 'vat_number' => 'IT01234567897']);
    bulkCustomer($this, ['company_name' => 'Single Srl', 'vat_number' => 'IT00000000000']);

    $response = $this->getJson(BULK_API.'/data-quality/duplicates?entity=customers&key=vat_number')
        ->assertOk()
        ->assertJsonPath('meta.total', 1)
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.key_code', 'vat_number')
        ->assertJsonCount(2, 'data.0.records');

    expect(collect($response->json('data.0.records'))->pluck('company_name')->sort()->values()->all())->toBe(['Twin One Srl', 'Twin Two Srl'])
        ->and($response->json('data.0.records.0'))->toHaveKeys(['id', 'company_name', 'vat_number', 'email', 'updated_at']);

    $this->getJson(BULK_API.'/data-quality/duplicates?entity=customers&key=nope')->assertUnprocessable();
});

test('merging duplicates keeps the survivor, applies the field choices, fills its gaps and moves every reference', function (): void {
    bulkSetUp($this);
    $survivor = bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897', 'email' => null, 'phone' => null]);
    $duplicate = bulkCustomer($this, ['company_name' => 'Acme S.r.l.', 'vat_number' => 'IT01234567897', 'email' => 'info@acme.it', 'phone' => '+39 02 1234567']);
    $addressId = (string) Str::uuid7();
    DB::table('contact_addresses')->insert(['id' => $addressId, 'tenant_id' => $this->tenant->id, 'contact_id' => $duplicate->id, 'street' => 'Via Roma 1', 'postal_code' => '20100', 'city' => 'Milano']);

    $operation = $this->postJson(BULK_API.'/data-quality/merge', [
        'entity' => 'customers', 'survivor_id' => $survivor->id, 'duplicate_ids' => [$duplicate->id], 'field_choices' => ['company_name' => $duplicate->id],
    ])->assertOk()
        ->assertJsonPath('data.type', 'merge')
        ->assertJsonPath('data.status', 'completed')
        ->assertJsonPath('data.success_rows', 1)
        ->assertJsonPath('data.can_rollback', false)
        ->json('data');

    $survivor->refresh();
    expect($survivor->company_name)->toBe('Acme S.r.l.')
        ->and($survivor->email)->toBe('info@acme.it')
        ->and($survivor->phone)->toBe('+39 02 1234567')
        ->and(Contact::query()->whereKey($duplicate->id)->exists())->toBeFalse()
        ->and(Contact::withTrashed()->whereKey($duplicate->id)->exists())->toBeTrue()
        ->and(DB::table('contact_addresses')->where('id', $addressId)->value('contact_id'))->toBe($survivor->id)
        ->and(BulkOperationSnapshot::query()->where('bulk_operation_id', $operation['id'])->pluck('action')->sort()->values()->all())->toBe(['deleted', 'updated']);

    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")->assertStatus(409);
});

test('a merge needs existing records of the company and a survivor that is not its own duplicate', function (): void {
    bulkSetUp($this);
    $one = bulkCustomer($this, ['company_name' => 'One Srl']);
    $two = bulkCustomer($this, ['company_name' => 'Two Srl']);

    $merge = fn (array $body) => $this->postJson(BULK_API.'/data-quality/merge', array_merge(['entity' => 'customers'], $body));

    $merge(['survivor_id' => $one->id, 'duplicate_ids' => [$one->id]])->assertUnprocessable();
    $merge(['survivor_id' => $one->id, 'duplicate_ids' => ['00000000-0000-0000-0000-000000000000']])->assertUnprocessable();
    $merge(['survivor_id' => $one->id, 'duplicate_ids' => [$two->id], 'field_choices' => ['nope' => $two->id]])->assertUnprocessable();
    $merge(['survivor_id' => $one->id, 'duplicate_ids' => []])->assertUnprocessable();

    expect(Contact::query()->count())->toBe(2);
});

test('suppliers and customers are kept apart by every bulk feature', function (): void {
    bulkSetUp($this);
    bulkCustomer($this, ['company_name' => 'Shared Name', 'vat_number' => 'IT01234567897']);

    $operation = bulkRunImport($this, 'suppliers', [['company_name', 'vat_number'], ['Shared Name', '01234567897']], ['dedupe_key' => 'vat_number', 'dedupe_strategy' => 'skip']);

    expect($operation['duplicate_rows'])->toBe(0)
        ->and(Contact::query()->where('type', 'supplier')->count())->toBe(1)
        ->and(Contact::query()->where('type', 'customer')->count())->toBe(1);

    $audit = $this->getJson(BULK_API.'/data-quality/audit?entity=suppliers')->assertOk();
    expect($audit->json('data.total_records'))->toBe(1);
});
