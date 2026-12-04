<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\BulkOperations\Models\BulkDuplicateReview;
use Modules\BulkOperations\Models\BulkOperation;

require_once __DIR__.'/BulkSupport.php';

uses(RefreshDatabase::class);

/**
 * The file of the deduplication tests: row 2 matches the stored customer by VAT number, row 3 is new and row 4 repeats row 3 inside the file.
 *
 * @return list<list<string>>
 */
function bulkDuplicateRows(): array
{
    return [
        ['company_name', 'vat_number', 'email'],
        ['Acme Updated Srl', '01234567897', 'new@acme.it'],
        ['Fresh Srl', '', 'fresh@example.it'],
        ['Fresh Again Srl', '', 'FRESH@example.it'],
    ];
}

test('the preview flags the rows that duplicate a stored record or an earlier row of the file', function (): void {
    bulkSetUp($this);
    bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897', 'email' => 'old@acme.it']);
    $upload = bulkUpload($this, 'customers', bulkCsv(bulkDuplicateRows()));

    $response = $this->postJson(BULK_API."/imports/{$upload['id']}/preview", [
        'mapping' => ['company_name' => 'company_name', 'vat_number' => 'vat_number', 'email' => 'email'],
        'dedupe_key' => 'vat_number',
    ])->assertOk()->assertJsonPath('data.summary.duplicates', 1);

    $rows = collect($response->json('data.rows'))->keyBy('row_number');
    expect($rows[2]['status'])->toBe('duplicate')
        ->and($rows[2]['duplicate_of'])->not->toBeNull();

    $emailKey = $this->postJson(BULK_API."/imports/{$upload['id']}/preview", [
        'mapping' => ['company_name' => 'company_name', 'vat_number' => 'vat_number', 'email' => 'email'],
        'dedupe_key' => 'email',
    ])->assertOk();

    $emailRows = collect($emailKey->json('data.rows'))->keyBy('row_number');
    expect($emailRows[3]['status'])->not->toBe('duplicate')
        ->and($emailRows[4]['status'])->toBe('duplicate');

    $this->postJson(BULK_API."/imports/{$upload['id']}/preview", ['mapping' => ['company_name' => 'company_name'], 'dedupe_key' => 'nope'])->assertUnprocessable();
});

test('the skip strategy leaves the stored record alone and counts the duplicate', function (): void {
    bulkSetUp($this);
    $stored = bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897', 'email' => 'old@acme.it']);

    $operation = bulkRunImport($this, 'customers', bulkDuplicateRows(), ['dedupe_key' => 'vat_number', 'dedupe_strategy' => 'skip']);

    expect($operation['duplicate_rows'])->toBe(1)
        ->and($operation['summary']['skipped'])->toBe(1)
        ->and($operation['summary']['created'])->toBe(2)
        ->and($stored->refresh()->company_name)->toBe('Acme Srl')
        ->and(Contact::query()->count())->toBe(3);
});

test('the update strategy merges the non-empty values into the stored record and the rollback restores them', function (): void {
    bulkSetUp($this);
    $stored = bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897', 'email' => 'old@acme.it', 'phone' => '+41 91 111 22 33']);

    $operation = bulkRunImport($this, 'customers', [
        ['company_name', 'vat_number', 'email', 'phone'],
        ['Acme Updated Srl', '01234567897', 'new@acme.it', ''],
    ], ['dedupe_key' => 'vat_number', 'dedupe_strategy' => 'update_existing', 'update_mode' => 'merge_non_empty']);

    expect($operation['summary']['updated'])->toBe(1)
        ->and($operation['success_rows'])->toBe(1)
        ->and($operation['duplicate_rows'])->toBe(1);

    $stored->refresh();
    expect($stored->company_name)->toBe('Acme Updated Srl')
        ->and($stored->email)->toBe('new@acme.it')
        ->and($stored->phone)->toBe('+41 91 111 22 33')
        ->and(Contact::query()->count())->toBe(1);

    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")
        ->assertOk()
        ->assertJsonPath('data.status', 'rolled_back')
        ->assertJsonPath('data.can_rollback', false);

    $stored->refresh();
    expect($stored->company_name)->toBe('Acme Srl')
        ->and($stored->email)->toBe('old@acme.it');
});

test('the overwrite mode also empties the fields the file leaves blank', function (): void {
    bulkSetUp($this);
    $stored = bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897', 'phone' => '+41 91 111 22 33']);

    bulkRunImport($this, 'customers', [['company_name', 'vat_number', 'phone'], ['Acme Srl', '01234567897', '']], ['dedupe_key' => 'vat_number', 'dedupe_strategy' => 'update_existing', 'update_mode' => 'overwrite']);

    expect($stored->refresh()->phone)->toBeNull();
});

test('the create-duplicate strategy adds the record anyway', function (): void {
    bulkSetUp($this);
    bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897']);

    $operation = bulkRunImport($this, 'customers', [['company_name', 'vat_number'], ['Acme Twin Srl', '01234567897']], ['dedupe_key' => 'vat_number', 'dedupe_strategy' => 'create_duplicate']);

    expect($operation['duplicate_rows'])->toBe(1)
        ->and($operation['success_rows'])->toBe(1)
        ->and(Contact::query()->where('vat_number', 'IT01234567897')->count())->toBe(2);
});

test('the flag-for-review strategy parks the row and a user merges, keeps or dismisses it', function (): void {
    bulkSetUp($this);
    $stored = bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897', 'email' => 'old@acme.it']);

    $operation = bulkRunImport($this, 'customers', [
        ['company_name', 'vat_number', 'email'],
        ['Acme Merge Srl', '01234567897', 'merge@acme.it'],
        ['Fresh Srl', '', 'fresh@example.it'],
    ], ['dedupe_key' => 'vat_number', 'dedupe_strategy' => 'flag_for_review']);

    expect($operation['summary']['flagged'])->toBe(1)
        ->and(Contact::query()->count())->toBe(2)
        ->and($stored->refresh()->company_name)->toBe('Acme Srl');

    $reviews = $this->getJson(BULK_API."/operations/{$operation['id']}/duplicates")->assertOk()->assertJsonCount(1, 'data');
    $reviewId = (string) $reviews->json('data.0.id');
    expect($reviews->json('data.0.status'))->toBe('pending')
        ->and($reviews->json('data.0.matched_record_id'))->toBe($stored->id);

    $this->postJson(BULK_API."/operations/{$operation['id']}/duplicates/{$reviewId}/resolve", ['action' => 'merge'])
        ->assertOk()
        ->assertJsonPath('data.status', 'merged');

    expect($stored->refresh()->company_name)->toBe('Acme Merge Srl');
    $this->postJson(BULK_API."/operations/{$operation['id']}/duplicates/{$reviewId}/resolve", ['action' => 'dismiss'])->assertStatus(409);
    $this->postJson(BULK_API."/operations/{$operation['id']}/duplicates/{$reviewId}/resolve", ['action' => 'explode'])->assertUnprocessable();

    // The merge is part of the operation and is undone with it
    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")->assertOk();
    expect($stored->refresh()->company_name)->toBe('Acme Srl')
        ->and(Contact::query()->count())->toBe(1);
});

test('keeping both creates the parked row as a new record', function (): void {
    bulkSetUp($this);
    bulkCustomer($this, ['company_name' => 'Acme Srl', 'vat_number' => 'IT01234567897']);

    $operation = bulkRunImport($this, 'customers', [['company_name', 'vat_number'], ['Acme Twin Srl', '01234567897']], ['dedupe_key' => 'vat_number', 'dedupe_strategy' => 'flag_for_review']);
    $reviewId = (string) $this->getJson(BULK_API."/operations/{$operation['id']}/duplicates")->json('data.0.id');

    $this->postJson(BULK_API."/operations/{$operation['id']}/duplicates/{$reviewId}/resolve", ['action' => 'keep_both'])->assertOk()->assertJsonPath('data.status', 'kept');

    expect(Contact::query()->where('vat_number', 'IT01234567897')->count())->toBe(2)
        ->and(BulkDuplicateReview::query()->where('status', 'kept')->count())->toBe(1);
});

test('rolling back an import removes the records it created', function (): void {
    bulkSetUp($this);
    $operation = bulkRunImport($this, 'customers', bulkCustomerRows());
    expect(Contact::query()->count())->toBe(3);

    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")
        ->assertOk()
        ->assertJsonPath('data.status', 'rolled_back');

    expect(Contact::withTrashed()->count())->toBe(0)
        ->and(BulkOperation::query()->findOrFail($operation['id'])->rolled_back_at)->not->toBeNull();

    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")->assertStatus(409);
});

test('a rollback is refused, and changes nothing, while documents still reference an imported record', function (): void {
    bulkSetUp($this);
    $operation = bulkRunImport($this, 'customers', bulkCustomerRows());
    $contact = Contact::query()->where('company_name', 'Acme Srl')->firstOrFail();

    DB::table('contact_addresses')->insert([
        'id' => (string) Str::uuid7(), 'tenant_id' => $this->tenant->id, 'contact_id' => $contact->id, 'street' => 'Via Roma 1', 'postal_code' => '20100', 'city' => 'Milano',
    ]);

    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")
        ->assertStatus(409);

    expect(Contact::query()->count())->toBe(3)
        ->and(BulkOperation::query()->findOrFail($operation['id'])->status->value)->toBe('completed');
});

test('an export or an operation that changed nothing can not be rolled back', function (): void {
    bulkSetUp($this);
    $export = $this->postJson(BULK_API.'/exports', ['entity' => 'customers', 'format' => 'csv'])->assertStatus(202)->json('data');

    expect($export['can_rollback'])->toBeFalse();
    $this->postJson(BULK_API."/operations/{$export['id']}/rollback")->assertStatus(409);
});
