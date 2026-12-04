<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Product;
use App\Models\ProductCategory;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\BulkOperations\Models\BulkOperation;
use Modules\BulkOperations\Models\BulkOperationError;
use Modules\BulkOperations\Models\BulkOperationSnapshot;

require_once __DIR__.'/BulkSupport.php';

uses(RefreshDatabase::class);

test('uploading a file detects the delimiter, reads the header and suggests the column mapping', function (): void {
    bulkSetUp($this);

    $upload = bulkUpload($this, 'customers', bulkCsv(bulkCustomerRows()));

    expect($upload['data'])
        ->toHaveKey('suggested_mapping')
        ->and($upload['data']['status'])->toBe('pending')
        ->and($upload['data']['type'])->toBe('import')
        ->and($upload['data']['file']['delimiter'])->toBe(';')
        ->and($upload['data']['file']['encoding'])->toBe('UTF-8')
        ->and($upload['data']['file']['total_rows'])->toBe(5)
        ->and($upload['data']['file']['headers'])->toBe(['company_name', 'country', 'vat_number', 'email', 'iban'])
        ->and($upload['data']['suggested_mapping'])->toBe(bulkCustomerMapping());

    expect(Storage::disk('local')->exists(BulkOperation::query()->findOrFail($upload['id'])->file_path))->toBeTrue();
});

test('columns named with the localized label of a field are mapped as well', function (): void {
    bulkSetUp($this);

    $upload = bulkUpload($this, 'products', bulkCsv([['Item code (SKU)', 'Nome', 'Verkaufspreis', 'Unknown column'], ['A-1', 'Prodotto', '10', 'x']]));

    expect($upload['data']['suggested_mapping'])->toBe(['Item code (SKU)' => 'sku', 'Nome' => 'name', 'Verkaufspreis' => 'sale_price', 'Unknown column' => null]);
});

test('the preview validates the first rows and marks valid, warning and rejected rows without writing anything', function (): void {
    bulkSetUp($this);
    $upload = bulkUpload($this, 'customers', bulkCsv(bulkCustomerRows()));

    $response = $this->postJson(BULK_API."/imports/{$upload['id']}/preview", ['mapping' => bulkCustomerMapping()])
        ->assertOk()
        ->assertJsonPath('data.summary', ['checked' => 5, 'valid' => 2, 'warnings' => 1, 'errors' => 2, 'duplicates' => 0]);

    $rows = collect($response->json('data.rows'))->keyBy('row_number');

    expect($rows[2]['status'])->toBe('valid')
        ->and($rows[2]['normalized']['email'])->toBe('info@acme.it')
        ->and($rows[2]['normalized']['vat_number'])->toBe('IT01234567897')
        ->and($rows[3]['normalized']['vat_number'])->toBe('CHE-123.456.788 MWST')
        ->and($rows[4]['status'])->toBe('error')
        ->and($rows[4]['issues'][0]['code'])->toBe('invalid_iban')
        ->and($rows[4]['issues'][0]['column'])->toBe('iban')
        ->and($rows[4]['issues'][0]['message'])->toStartWith('The IBAN is not valid')
        ->and($rows[5]['status'])->toBe('error')
        ->and($rows[5]['issues'][0]['code'])->toBe('missing_identity')
        ->and($rows[6]['status'])->toBe('warning')
        ->and($rows[6]['issues'][0]['code'])->toBe('invalid_vat');

    expect(Contact::query()->count())->toBe(0);
});

test('the preview sample size is limited and the mapping is checked before an import starts', function (): void {
    bulkSetUp($this);
    $upload = bulkUpload($this, 'customers', bulkCsv(bulkCustomerRows()));

    $this->postJson(BULK_API."/imports/{$upload['id']}/preview", ['mapping' => bulkCustomerMapping(), 'sample_size' => 2])
        ->assertOk()
        ->assertJsonPath('data.summary.checked', 2);

    $this->postJson(BULK_API."/imports/{$upload['id']}/preview", ['sample_size' => 500])->assertUnprocessable();

    $this->postJson(BULK_API."/imports/{$upload['id']}/start", ['mapping' => ['email' => 'email']])
        ->assertUnprocessable()
        ->assertJsonValidationErrors('mapping');

    $this->postJson(BULK_API."/imports/{$upload['id']}/start", ['mapping' => ['company_name' => 'company_name', 'country' => 'company_name']])
        ->assertUnprocessable();

    $this->postJson(BULK_API."/imports/{$upload['id']}/start", ['mapping' => ['company_name' => 'bogus']])
        ->assertUnprocessable();
});

test('the import runs in the queue, creates the valid rows, reports the rejected ones and downloads the error report', function (): void {
    bulkSetUp($this);

    $operation = bulkRunImport($this, 'customers', bulkCustomerRows());

    expect($operation['status'])->toBe('completed')
        ->and($operation['total_rows'])->toBe(5)
        ->and($operation['processed_rows'])->toBe(5)
        ->and($operation['success_rows'])->toBe(3)
        ->and($operation['error_rows'])->toBe(2)
        ->and($operation['progress_percent'])->toBe(100)
        ->and($operation['has_error_report'])->toBeTrue()
        ->and($operation['can_rollback'])->toBeTrue()
        ->and($operation['summary']['created'])->toBe(3)
        ->and($operation['summary']['warnings'])->toBe(1);

    $customers = Contact::query()->where('type', 'customer')->orderBy('company_name')->get();

    expect($customers->pluck('company_name')->all())->toBe(['Acme Srl', 'Beta SA', 'Delta Srl'])
        ->and($customers->first()->email)->toBe('info@acme.it')
        ->and($customers->first()->vat_number)->toBe('IT01234567897')
        ->and($customers[1]->country)->toBe('CH')
        ->and($customers[1]->iban)->toBe('CH9300762011623852957')
        ->and(BulkOperationError::query()->where('bulk_operation_id', $operation['id'])->orderBy('row_number')->pluck('row_number')->all())->toBe([4, 5])
        ->and(BulkOperationSnapshot::query()->where('bulk_operation_id', $operation['id'])->where('action', 'created')->count())->toBe(3);

    $csv = $this->get(BULK_API."/operations/{$operation['id']}/error-report?format=csv")->assertOk();
    $content = $csv->streamedContent();

    expect($content)->toStartWith("\xEF\xBB\xBF")
        ->and($content)->toContain('Gamma Srl')
        ->and($content)->toContain('CH9300762011623852958')
        ->and($content)->toContain('The IBAN is not valid')
        ->and($content)->toContain('Provide at least one of: company_name, last_name')
        ->and($content)->not->toContain('BULK.ERR.');

    $this->get(BULK_API."/operations/{$operation['id']}/error-report?format=xlsx")->assertOk();
});

test('an operation reports its progress and the history lists imports newest first with filters', function (): void {
    bulkSetUp($this);
    $first = bulkRunImport($this, 'customers', bulkCustomerRows());
    $second = bulkRunImport($this, 'products', [['sku', 'name'], ['A-1', 'Alpha']]);

    $this->getJson(BULK_API."/operations/{$first['id']}")
        ->assertOk()
        ->assertJsonPath('data.id', $first['id'])
        ->assertJsonPath('data.is_finished', true)
        ->assertJsonPath('data.user.name', 'Accountant User');

    $this->getJson(BULK_API.'/operations')
        ->assertOk()
        ->assertJsonPath('meta.total', 2)
        ->assertJsonPath('data.0.id', $second['id']);

    $this->getJson(BULK_API.'/operations?entity_type=customers&status=completed&type=import')
        ->assertOk()
        ->assertJsonPath('meta.total', 1)
        ->assertJsonPath('data.0.id', $first['id']);

    $this->getJson(BULK_API.'/operations?status=weird')->assertUnprocessable();
});

test('an import larger than one chunk is split, processed chunk by chunk and counted exactly', function (): void {
    bulkSetUp($this);
    $rows = [['sku', 'name', 'sale_price']];

    for ($row = 1; $row <= 1150; $row++) {
        $rows[] = ["SKU-{$row}", "Product {$row}", (string) ($row % 100).'.50'];
    }

    // One bad price in the middle chunk
    $rows[1050][2] = 'not a price';

    $operation = bulkRunImport($this, 'products', $rows);

    expect($operation['status'])->toBe('completed')
        ->and($operation['total_rows'])->toBe(1150)
        ->and($operation['processed_rows'])->toBe(1150)
        ->and($operation['success_rows'])->toBe(1149)
        ->and($operation['error_rows'])->toBe(1)
        ->and(BulkOperation::query()->findOrFail($operation['id'])->meta('chunks'))->toBe(2)
        ->and(Product::query()->count())->toBe(1149);

    expect(collect(Storage::disk('local')->allFiles('bulk-operations'))->filter(fn (string $file): bool => str_contains($file, '/chunks/'))->isEmpty())->toBeTrue();
});

test('the full dry-run validates the whole file and writes nothing', function (): void {
    bulkSetUp($this);
    $upload = bulkUpload($this, 'customers', bulkCsv(bulkCustomerRows()));

    $this->postJson(BULK_API."/imports/{$upload['id']}/preview", ['mapping' => bulkCustomerMapping(), 'full_dry_run' => true])->assertStatus(202);

    $operation = $this->getJson(BULK_API."/operations/{$upload['id']}")->assertOk();

    expect($operation->json('data.status'))->toBe('pending')
        ->and($operation->json('data.dry_run'))->toBe(['total_rows' => 5, 'valid' => 2, 'warnings' => 1, 'errors' => 2, 'duplicates' => 0])
        ->and($operation->json('data.has_error_report'))->toBeTrue()
        ->and(Contact::query()->count())->toBe(0);

    $this->postJson(BULK_API."/imports/{$upload['id']}/start", ['mapping' => bulkCustomerMapping()])->assertStatus(202)->assertJsonPath('data.status', 'completed');
    expect(Contact::query()->count())->toBe(3);
});

test('a started import can not be started twice and files of the wrong type are refused', function (): void {
    bulkSetUp($this);
    $operation = bulkRunImport($this, 'products', [['sku', 'name'], ['A-1', 'Alpha']]);

    $this->postJson(BULK_API."/imports/{$operation['id']}/start", ['mapping' => ['sku' => 'sku', 'name' => 'name']])->assertStatus(409);

    $this->post(BULK_API.'/imports', ['entity' => 'products', 'file' => UploadedFile::fake()->create('notes.pdf', 10, 'application/pdf')], ['Accept' => 'application/json'])->assertUnprocessable();
    $this->post(BULK_API.'/imports', ['entity' => 'invoices', 'file' => bulkCsv([['a'], ['b']])], ['Accept' => 'application/json'])->assertUnprocessable();
    $this->post(BULK_API.'/imports', ['entity' => 'products', 'file' => bulkCsv([['sku', 'name']])], ['Accept' => 'application/json'])->assertUnprocessable();
});

test('a Windows-1252 file with a semicolon delimiter is imported with its accents', function (): void {
    bulkSetUp($this);
    $content = mb_convert_encoding("company_name;country\nMüller & Söhne AG;CH\n", 'Windows-1252', 'UTF-8');
    $file = UploadedFile::fake()->createWithContent('legacy.csv', $content);

    $upload = bulkUpload($this, 'customers', $file);

    expect($upload['data']['file']['encoding'])->toBe('Windows-1252');

    $this->postJson(BULK_API."/imports/{$upload['id']}/start", ['mapping' => ['company_name' => 'company_name', 'country' => 'country']])->assertStatus(202);

    expect(Contact::query()->value('company_name'))->toBe('Müller & Söhne AG');
});

test('lookup columns resolve to the referenced record and an unknown reference is rejected', function (): void {
    bulkSetUp($this);
    $category = new ProductCategory;
    $category->forceFill(['tenant_id' => $this->tenant->id, 'name' => 'Services'])->save();

    $operation = bulkRunImport($this, 'products', [
        ['sku', 'name', 'category_name'],
        ['A-1', 'Alpha', 'services'],
        ['A-2', 'Beta', 'Missing category'],
    ]);

    expect($operation['success_rows'])->toBe(1)
        ->and($operation['error_rows'])->toBe(1)
        ->and(Product::query()->where('sku', 'A-1')->value('category_id'))->toBe($category->id);
});

test('another company can not see or start the operations of this one', function (): void {
    bulkSetUp($this);
    $operation = bulkRunImport($this, 'products', [['sku', 'name'], ['A-1', 'Alpha']]);

    bulkActor($this, 'accountant', $this->otherTenant);

    $this->getJson(BULK_API."/operations/{$operation['id']}")->assertNotFound();
    $this->getJson(BULK_API.'/operations')->assertOk()->assertJsonPath('meta.total', 0);
    $this->postJson(BULK_API."/operations/{$operation['id']}/rollback")->assertNotFound();
});
