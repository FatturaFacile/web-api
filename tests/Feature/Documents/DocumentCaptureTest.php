<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Modules\Documents\Jobs\RunDocumentOcrJob;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsDocumentVersion;
use Modules\Documents\Models\DmsOcrJob;
use Modules\Documents\Services\ReceiptImagePreprocessor;

require_once __DIR__.'/dms_helpers.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    config(['filesystems.private_disk' => 'local']);
    $this->tenant = Tenant::create(['name' => 'Alfa', 'legal_name' => 'Alfa SA']);
    $this->admin = dsxMember($this->tenant, 'admin');
    dsxActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('a receipt photographed with the app is rotated, stripped of its metadata and stored as a mobile capture', function (): void {
    $response = $this->post('/api/v1/dms/documents/capture', [
        'file' => UploadedFile::fake()->image('receipt.jpg', 800, 1200),
        'capture' => [
            'rotation' => 90,
            'auto_enhance' => 1,
            'device' => 'Pixel 9',
            'app_version' => '2.4.0',
            'captured_at' => '2028-01-20T10:15:00Z',
        ],
    ], ['Accept' => 'application/json'])->assertCreated();

    $response->assertJsonPath('data.source', 'mobile_camera')
        ->assertJsonPath('data.document_type', 'receipt');

    $version = DmsDocumentVersion::query()->firstOrFail();
    $metadata = $version->capture_metadata;

    expect($version->source)->toBe('mobile_camera')
        ->and($metadata['processed'])->toBeTrue()
        ->and($metadata['exif_stripped'])->toBeTrue()
        ->and($metadata['auto_enhance'])->toBeTrue()
        ->and($metadata['rotation'])->toBe(90)
        ->and($metadata['device'])->toBe('Pixel 9')
        ->and($metadata['width'])->toBe(1200)
        ->and($metadata['height'])->toBe(800)
        ->and($metadata['original_sha256'])->not->toBe($version->sha256);
});

test('the capture is queued for OCR at once when an engine can read the image', function (): void {
    Queue::fake();
    config(['dms.ocr.driver' => 'tesseract']);

    $this->post('/api/v1/dms/documents/capture', ['file' => UploadedFile::fake()->image('receipt.png', 600, 400)], ['Accept' => 'application/json'])->assertCreated();

    Queue::assertPushed(RunDocumentOcrJob::class, 1);
    expect(DmsOcrJob::query()->count())->toBe(1)
        ->and(DmsOcrJob::query()->firstOrFail()->status->value)->toBe('queued');
});

test('without an engine for images the receipt is still stored and nothing is queued', function (): void {
    Queue::fake();
    config(['dms.ocr.driver' => 'text']);

    $this->post('/api/v1/dms/documents/capture', ['file' => UploadedFile::fake()->image('receipt.jpg', 600, 400)], ['Accept' => 'application/json'])->assertCreated();

    Queue::assertNothingPushed();
    expect(DmsDocument::query()->count())->toBe(1);
});

test('the receipt can be linked to the record it belongs to and gets a title and tags', function (): void {
    $contact = Contact::create(['tenant_id' => $this->tenant->id, 'type' => 'customer', 'company_name' => 'Acme']);

    $this->post('/api/v1/dms/documents/capture', [
        'file' => UploadedFile::fake()->image('receipt.jpg', 600, 400),
        'title' => 'Lunch with Acme',
        'linkable_type' => 'contact',
        'linkable_id' => $contact->id,
    ], ['Accept' => 'application/json'])->assertCreated()->assertJsonPath('data.title', 'Lunch with Acme');

    $this->getJson("/api/v1/dms/dossiers/contact/{$contact->id}/documents")->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.source', 'mobile_camera');
});

test('a receipt linked to a record that does not exist is refused before anything is stored', function (): void {
    $this->post('/api/v1/dms/documents/capture', [
        'file' => UploadedFile::fake()->image('receipt.jpg', 600, 400),
        'linkable_type' => 'contact',
        'linkable_id' => (string) Str::uuid(),
    ], ['Accept' => 'application/json'])->assertUnprocessable()->assertJsonValidationErrors(['linkable_id']);

    expect(DmsDocument::query()->count())->toBe(0)->and(Storage::disk('local')->allFiles())->toBe([]);
});

test('a document is not a photo', function (): void {
    $this->post('/api/v1/dms/documents/capture', ['file' => UploadedFile::fake()->createWithContent('receipt.pdf', '%PDF-1.4')], ['Accept' => 'application/json'])->assertUnprocessable()->assertJsonValidationErrors(['file']);
});

test('bad capture hints are refused', function (): void {
    $this->post('/api/v1/dms/documents/capture', [
        'file' => UploadedFile::fake()->image('receipt.jpg', 300, 300),
        'capture' => ['rotation' => 45, 'deskew_angle' => 80, 'corners' => [['x' => 0, 'y' => 0]]],
    ], ['Accept' => 'application/json'])->assertUnprocessable()->assertJsonValidationErrors(['capture.rotation', 'capture.deskew_angle', 'capture.corners']);
});

test('the preprocessor crops to the corners of the receipt and shrinks very large photos', function (): void {
    config(['dms.capture.max_dimension' => 500]);
    $image = imagecreatetruecolor(1000, 800);
    ob_start();
    imagepng($image);
    $png = (string) ob_get_clean();

    $cropped = app(ReceiptImagePreprocessor::class)->process($png, 'image/png', [
        'corners' => [['x' => 0.1, 'y' => 0.1], ['x' => 0.9, 'y' => 0.1], ['x' => 0.9, 'y' => 0.9], ['x' => 0.1, 'y' => 0.9]],
    ]);

    // 800x640 after the crop, scaled down to fit 500 pixels on the longest side.
    expect($cropped['metadata']['width'])->toBe(500)
        ->and($cropped['metadata']['height'])->toBe(400)
        ->and($cropped['mime_type'])->toBe('image/png');

    $client = app(ReceiptImagePreprocessor::class)->process($png, 'image/png', [
        'client_corrected' => true,
        'corners' => [['x' => 0.4, 'y' => 0.4], ['x' => 0.6, 'y' => 0.4], ['x' => 0.6, 'y' => 0.6], ['x' => 0.4, 'y' => 0.6]],
    ]);

    // An image the app already corrected is not cropped again.
    expect($client['metadata']['width'])->toBe(500);
});

test('a format the image library cannot decode is stored as it is and reported as not processed', function (): void {
    $result = app(ReceiptImagePreprocessor::class)->process('II*fake tiff bytes', 'image/tiff', []);

    expect($result['metadata']['processed'])->toBeFalse()
        ->and($result['metadata']['exif_stripped'])->toBeFalse()
        ->and($result['content'])->toBe('II*fake tiff bytes')
        ->and($result['extension'])->toBe('tiff');
});
