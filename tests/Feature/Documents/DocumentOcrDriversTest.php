<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Modules\Documents\Contracts\OcrEngine;
use Modules\Documents\DTOs\OcrResult;
use Modules\Documents\Engines\GoogleVisionOcrEngine;
use Modules\Documents\Engines\TesseractOcrEngine;
use Modules\Documents\Exceptions\OcrFailedException;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsOcrJob;
use Modules\Documents\Services\DocumentOcrPipeline;
use Modules\Documents\Services\OcrEngineRegistry;

require_once __DIR__.'/dms_helpers.php';

uses(RefreshDatabase::class);

function dsoEngine(string $name, ?OcrResult $result, bool $fails = false): OcrEngine
{
    return new class($name, $result, $fails) implements OcrEngine
    {
        public function __construct(private readonly string $label, private readonly ?OcrResult $result, private readonly bool $fails) {}

        public function name(): string
        {
            return $this->label;
        }

        public function supports(string $mimeType): bool
        {
            return $mimeType === 'text/plain';
        }

        public function recognize(string $contents, string $mimeType): OcrResult
        {
            return $this->fails ? throw new OcrFailedException('engine down') : $this->result;
        }
    };
}

beforeEach(function (): void {
    Storage::fake('local');
    config(['filesystems.private_disk' => 'local']);
    $this->tenant = Tenant::create(['name' => 'Alfa', 'legal_name' => 'Alfa SA']);
    $this->admin = dsxMember($this->tenant, 'admin');
    dsxActAs($this->admin, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

test('google cloud vision reads an image through the REST API', function (): void {
    config(['dms.ocr.driver' => 'google_vision', 'dms.ocr.google_vision.api_key' => 'test-key']);
    Http::fake(['vision.googleapis.com/*' => Http::response(['responses' => [['fullTextAnnotation' => ['text' => 'TOTAL 12.50 EUR', 'pages' => [['confidence' => 0.9], ['confidence' => 0.8]]]]]])]);

    $engine = new GoogleVisionOcrEngine;
    $result = $engine->recognize('binary image', 'image/png');

    expect($engine->supports('image/png'))->toBeTrue()
        ->and($engine->supports('application/pdf'))->toBeTrue()
        ->and($engine->supports('text/plain'))->toBeFalse()
        ->and($result->text)->toBe('TOTAL 12.50 EUR')
        ->and($result->confidence)->toBe(85.0);

    Http::assertSent(fn ($request) => str_contains($request->url(), 'images:annotate')
        && str_contains($request->url(), 'key=test-key')
        && $request['requests'][0]['features'][0]['type'] === 'DOCUMENT_TEXT_DETECTION'
        && $request['requests'][0]['image']['content'] === base64_encode('binary image'));
});

test('google cloud vision reads a pdf through the file endpoint', function (): void {
    config(['dms.ocr.driver' => 'google_vision', 'dms.ocr.google_vision.api_key' => 'test-key']);
    Http::fake(['vision.googleapis.com/*' => Http::response(['responses' => [['totalPages' => 2, 'responses' => [
        ['fullTextAnnotation' => ['text' => 'Page one']],
        ['fullTextAnnotation' => ['text' => 'Page two']],
    ]]]])]);

    $result = (new GoogleVisionOcrEngine)->recognize('%PDF-1.4', 'application/pdf');

    expect($result->text)->toBe("Page one\n\nPage two")->and($result->pageCount)->toBe(2);
    Http::assertSent(fn ($request) => str_contains($request->url(), 'files:annotate') && $request['requests'][0]['inputConfig']['mimeType'] === 'application/pdf');
});

test('google cloud vision stays out without a key and reports API errors', function (): void {
    config(['dms.ocr.driver' => 'google_vision', 'dms.ocr.google_vision.api_key' => null]);

    expect((new GoogleVisionOcrEngine)->supports('image/png'))->toBeFalse();

    config(['dms.ocr.google_vision.api_key' => 'k']);
    Http::fake(['vision.googleapis.com/*' => Http::sequence()
        ->push(['responses' => [['error' => ['message' => 'quota exceeded']]]])
        ->push('no', 503)]);

    expect(fn () => (new GoogleVisionOcrEngine)->recognize('x', 'image/png'))->toThrow(OcrFailedException::class, 'quota exceeded')
        ->and(fn () => (new GoogleVisionOcrEngine)->recognize('x', 'image/png'))->toThrow(OcrFailedException::class, '503');
});

test('tesseract only takes part when it is the driver or the fallback, and a missing binary fails cleanly', function (): void {
    $engine = new TesseractOcrEngine;

    config(['dms.ocr.driver' => 'text']);
    expect($engine->supports('image/jpeg'))->toBeFalse();

    config(['dms.ocr.driver' => 'tesseract']);
    expect($engine->supports('image/jpeg'))->toBeTrue()
        ->and($engine->supports('image/tiff'))->toBeTrue()
        ->and($engine->supports('image/webp'))->toBeTrue()
        ->and($engine->supports('application/pdf'))->toBeTrue()
        ->and($engine->supports('application/zip'))->toBeFalse();

    config(['dms.ocr.tesseract.binary' => 'definitely-not-installed-tesseract']);
    expect(fn () => $engine->recognize('not an image', 'image/png'))->toThrow(OcrFailedException::class);
});

test('the registry lists every engine that reads a format in order of preference', function (): void {
    $registry = new OcrEngineRegistry([dsoEngine('first', new OcrResult('a')), dsoEngine('second', new OcrResult('b'))]);

    expect(array_map(static fn (OcrEngine $engine): string => $engine->name(), $registry->enginesFor('text/plain')))->toBe(['first', 'second'])
        ->and($registry->supports('text/plain'))->toBeTrue()
        ->and($registry->supports('image/png'))->toBeFalse();
});

test('a failing engine hands over to the next one and the text feeds the search', function (): void {
    app()->bind(OcrEngineRegistry::class, fn (): OcrEngineRegistry => new OcrEngineRegistry([
        dsoEngine('primary', null, fails: true),
        dsoEngine('fallback', new OcrResult('Receipt from Bar Roma total 8.40', 1, 77.5)),
    ]));
    $id = dsxUpload('Scan', 'ignored by the stub', [], 'scan.txt');

    $job = $this->postJson("/api/v1/dms/documents/{$id}/ocr")->assertStatus(202)->json('data.id');
    $row = DmsOcrJob::query()->findOrFail($job);

    expect($row->status->value)->toBe('completed')
        ->and($row->engine)->toBe('fallback')
        ->and((float) $row->confidence)->toBe(77.5)
        ->and(DmsDocument::query()->findOrFail($id)->ocr_text)->toBe('Receipt from Bar Roma total 8.40');

    $this->getJson('/api/v1/dms/search?q=roma')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.snippet.source', 'ocr');
});

test('when every engine fails the run fails with the reason of the last one', function (): void {
    app()->bind(OcrEngineRegistry::class, fn (): OcrEngineRegistry => new OcrEngineRegistry([dsoEngine('only', null, fails: true)]));
    $id = dsxUpload('Scan', 'x', [], 'scan.txt');

    $job = $this->postJson("/api/v1/dms/documents/{$id}/ocr")->assertStatus(202)->json('data.id');

    expect(DmsOcrJob::query()->findOrFail($job)->status->value)->toBe('failed')
        ->and(DmsDocument::query()->findOrFail($id)->ocr_text)->toBeNull();
    $this->getJson("/api/v1/dms/ocr-jobs/{$job}")->assertJsonPath('data.failure_reason', 'engine down');
});

test('an upload is queued for OCR by itself when the pipeline is on and an engine reads the format', function (): void {
    Queue::fake();
    config(['dms.ocr.auto_queue' => true]);

    dsxUpload('Notes', 'plain text notes', [], 'notes.txt');
    dsxUpload('Archive', 'zip bytes', [], 'archive.zip');

    expect(DmsOcrJob::query()->count())->toBe(1);
});

test('the pipeline stays quiet when automatic OCR is off', function (): void {
    Queue::fake();
    config(['dms.ocr.auto_queue' => false]);

    dsxUpload('Notes', 'plain text notes', [], 'notes.txt');

    expect(DmsOcrJob::query()->count())->toBe(0);
});

test('a new version is read again and replaces the text of the document', function (): void {
    config(['dms.ocr.auto_queue' => true]);
    $id = dsxUpload('Notes', 'first words', [], 'notes.txt');

    $this->post("/api/v1/dms/documents/{$id}/versions", ['file' => UploadedFile::fake()->createWithContent('notes.txt', 'second words')], ['Accept' => 'application/json'])->assertCreated();

    expect(DmsOcrJob::query()->count())->toBe(2)
        ->and(DmsDocument::query()->findOrFail($id)->ocr_text)->toBe('second words')
        ->and(app(DocumentOcrPipeline::class)->canRead('text/plain'))->toBeTrue();
});
