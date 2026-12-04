<?php

declare(strict_types=1);

use App\Models\Product;
use App\Models\ProductCategory;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use OpenSpout\Reader\XLSX\Reader;

require_once __DIR__.'/BulkSupport.php';

uses(RefreshDatabase::class);

test('the entity registry is served with fields, dedupe keys and the engine options', function (): void {
    bulkSetUp($this);

    $response = $this->getJson(BULK_API.'/entities')->assertOk();
    $entities = collect($response->json('data.entities'))->keyBy('key');

    expect($entities->keys()->all())->toContain('customers', 'suppliers', 'products', 'chart_of_accounts', 'vat_codes', 'employees', 'invoices')
        ->and($entities['customers']['label_key'])->toBe('BULK.ENTITY.customers')
        ->and($entities['customers']['importable'])->toBeTrue()
        ->and($entities['invoices']['importable'])->toBeFalse()
        ->and($entities['invoices']['exportable'])->toBeTrue()
        ->and($entities['products']['bulk_updatable'])->toBeTrue()
        ->and($entities['customers']['dedupe_keys'][0])->toBe(['code' => 'vat_number', 'label_key' => 'BULK.DEDUPE.vat_number', 'fields' => ['vat_number']])
        ->and(collect($entities['products']['fields'])->firstWhere('name', 'sku'))->toMatchArray(['required' => true, 'type' => 'string', 'label_key' => 'BULK.FIELD.sku'])
        ->and($response->json('data.dedupe_strategies'))->toBe(['skip', 'update_existing', 'create_duplicate', 'flag_for_review'])
        ->and($response->json('data.update_modes'))->toBe(['merge_non_empty', 'overwrite'])
        ->and($response->json('data.delimiters'))->toBe(SpreadsheetReader::DELIMITERS)
        ->and($response->json('data.encodings'))->toBe(SpreadsheetReader::ENCODINGS)
        ->and($response->json('data.bulk_update_modes'))->toContain('increase_percent', 'clear')
        ->and(collect($response->json('data.normalizers'))->pluck('code')->all())->toContain('iban', 'vat', 'phone');
});

test('a CSV template has a hint row, localized headers and an example row that an upload ignores', function (): void {
    bulkSetUp($this);

    $response = $this->get(BULK_API.'/entities/products/template?format=csv&delimiter=;&bom=1&locale=en')->assertOk();
    $content = (string) file_get_contents($response->baseResponse->getFile()->getPathname());
    $lines = preg_split("/\r\n/", trim($content));

    expect($response->baseResponse->getFile()->getFilename())->not->toBe('')
        ->and($content)->toStartWith("\xEF\xBB\xBF")
        ->and($lines)->toHaveCount(3)
        ->and($lines[0])->toStartWith("\xEF\xBB\xBF\"#text · required · max 100 characters\"")
        ->and($lines[1])->toContain('"Item code (SKU)";"Barcode";"Name"')
        ->and($lines[2])->toStartWith('"#SKU-001"');

    // Uploaded as it is, the template carries no data row: the hint and the example row are comments
    $upload = $this->post(BULK_API.'/imports', ['entity' => 'products', 'file' => UploadedFile::fake()->createWithContent('tpl.csv', $content)], ['Accept' => 'application/json']);
    $upload->assertUnprocessable();
});

test('the template follows the language, the delimiter and the byte order mark options', function (): void {
    bulkSetUp($this);

    $german = $this->get(BULK_API.'/entities/customers/template?format=csv&delimiter=,&bom=0&locale=de-CH')->assertOk();
    $content = (string) file_get_contents($german->baseResponse->getFile()->getPathname());

    expect($content)->not->toStartWith("\xEF\xBB\xBF")
        ->and($content)->toContain('"Firmenname","Vorname","Nachname"')
        ->and($content)->toContain('"#Text · optional · max. 255 Zeichen"');

    $this->getJson(BULK_API.'/entities/customers/template?format=pdf')->assertUnprocessable();
    $this->getJson(BULK_API.'/entities/customers/template?delimiter=x')->assertUnprocessable();
    $this->get(BULK_API.'/entities/invoices/template')->assertNotFound();
    $this->get(BULK_API.'/entities/unknown/template')->assertNotFound();
});

test('an XLSX template opens with the data sheet and an instructions sheet listing the accepted values', function (): void {
    bulkSetUp($this);

    $response = $this->get(BULK_API.'/entities/chart_of_accounts/template?format=xlsx&locale=en')->assertOk();
    $path = $response->baseResponse->getFile()->getPathname();
    $reader = new Reader;
    $reader->open($path);
    $sheets = [];

    foreach ($reader->getSheetIterator() as $sheet) {
        $rows = [];

        foreach ($sheet->getRowIterator() as $row) {
            $rows[] = $row->toArray();
        }

        $sheets[$sheet->getName()] = $rows;
    }

    $reader->close();

    expect(array_keys($sheets))->toBe(['Data', 'Instructions'])
        ->and($sheets['Data'])->toHaveCount(3)
        ->and($sheets['Data'][1][0])->toBe('Code')
        ->and(collect($sheets['Instructions'])->contains(fn (array $row): bool => ($row[0] ?? null) === 'type' && str_contains((string) ($row[4] ?? ''), 'asset | expense')))->toBeTrue();
});

test('a product export is queued, written as CSV in the chosen columns and downloaded', function (): void {
    bulkSetUp($this);
    bulkProduct($this, 'A-1', ['name' => 'Alpha', 'sale_price' => '10.50']);
    bulkProduct($this, 'B-2', ['name' => 'Beta', 'sale_price' => '20.00']);
    bulkProduct($this, 'C-3', ['name' => 'Gamma', 'sale_price' => '30.00']);

    $response = $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'csv', 'delimiter' => ';', 'columns' => ['sku', 'name', 'sale_price'], 'filters' => ['sku' => 'b-2']])
        ->assertStatus(202)
        ->assertJsonPath('data.type', 'export')
        ->assertJsonPath('data.status', 'completed')
        ->assertJsonPath('data.total_rows', 1)
        ->assertJsonPath('data.has_output_file', true);

    $id = (string) $response->json('data.id');
    $download = $this->get(BULK_API."/operations/{$id}/download")->assertOk();
    $content = $download->streamedContent();

    expect($content)->toStartWith("\xEF\xBB\xBF\"Item code (SKU)\";\"Name\";\"Sale price\"")
        ->and($content)->toContain('"B-2";"Beta";"20.0000"')
        ->and($content)->not->toContain('Alpha');
});

test('an export streams every record, filters by search text and supports XLSX', function (): void {
    bulkSetUp($this);

    foreach (range(1, 25) as $number) {
        bulkProduct($this, sprintf('P-%03d', $number), ['name' => $number % 2 === 0 ? 'Even '.$number : 'Odd '.$number]);
    }

    $all = $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'xlsx'])->assertStatus(202)->assertJsonPath('data.total_rows', 25)->assertJsonPath('data.status', 'completed');
    expect($all->json('data.file_name'))->toEndWith('.xlsx');

    $search = $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'csv', 'search' => 'even'])->assertStatus(202)->assertJsonPath('data.total_rows', 12);
    $content = $this->get(BULK_API.'/operations/'.$search->json('data.id').'/download')->streamedContent();

    expect(substr_count($content, "\r\n"))->toBe(13);
});

test('exported lookup columns carry the label of the referenced record and exports respect the tenant', function (): void {
    bulkSetUp($this);
    $category = new ProductCategory;
    $category->forceFill(['tenant_id' => $this->tenant->id, 'name' => 'Services'])->save();
    bulkProduct($this, 'A-1', ['category_id' => $category->id]);
    $foreign = new Product;
    $foreign->forceFill(['tenant_id' => $this->otherTenant->id, 'sku' => 'FOREIGN', 'name' => 'Foreign'])->save();

    $id = (string) $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'csv', 'columns' => ['sku', 'category_name']])->assertStatus(202)->json('data.id');
    $content = $this->get(BULK_API."/operations/{$id}/download")->streamedContent();

    expect($content)->toContain('"A-1";"Services"')
        ->and($content)->not->toContain('FOREIGN');
});

test('an export of an unknown column, an unknown filter or an unsupported entity is rejected', function (): void {
    bulkSetUp($this);

    $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'csv', 'columns' => ['bogus']])->assertUnprocessable();
    $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'csv', 'filters' => ['bogus' => 'x']])->assertUnprocessable();
    $this->postJson(BULK_API.'/exports', ['entity' => 'nothing', 'format' => 'csv'])->assertUnprocessable();
    $this->postJson(BULK_API.'/exports', ['entity' => 'products', 'format' => 'pdf'])->assertUnprocessable();
});

test('the invoices of the company can be exported', function (): void {
    bulkSetUp($this);

    $this->postJson(BULK_API.'/exports', ['entity' => 'invoices', 'format' => 'csv'])
        ->assertStatus(202)
        ->assertJsonPath('data.status', 'completed')
        ->assertJsonPath('data.total_rows', 0);
});
