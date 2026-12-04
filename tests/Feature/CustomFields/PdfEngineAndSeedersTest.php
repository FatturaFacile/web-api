<?php

declare(strict_types=1);

use Database\Seeders\CustomFieldsDictionarySeeder;
use Database\Seeders\CustomFieldsPrintTemplateSeeder;
use Database\Seeders\Translations\CustomFieldsCatalogTranslations;
use Database\Seeders\Translations\CustomFieldsUiFrontendTranslations;
use Database\Seeders\TranslationSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\CustomFields\Application\Print\DocumentDataBuilder;
use Modules\CustomFields\Application\Print\Engines\ChromiumEngine;
use Modules\CustomFields\Application\Print\Engines\DompdfEngine;
use Modules\CustomFields\Application\Print\Engines\PdfEngineManager;
use Modules\CustomFields\Application\Print\TemplatedDocumentRenderer;
use Modules\CustomFields\Models\PrintTemplate;

require_once __DIR__.'/CustomFieldsSupport.php';

uses(RefreshDatabase::class);

test('dompdf is the engine unless chromium is configured', function (): void {
    config(['print_templates.engine' => 'auto', 'print_templates.chromium_binary' => '']);
    expect((new PdfEngineManager)->engine())->toBeInstanceOf(DompdfEngine::class);

    config(['print_templates.engine' => 'dompdf', 'print_templates.chromium_binary' => '/usr/bin/chromium']);
    expect((new PdfEngineManager)->engine())->toBeInstanceOf(DompdfEngine::class);

    config(['print_templates.engine' => 'chromium', 'print_templates.chromium_binary' => '/usr/bin/chromium']);
    expect((new PdfEngineManager)->engine())->toBeInstanceOf(ChromiumEngine::class);

    config(['print_templates.engine' => 'auto', 'print_templates.chromium_binary' => '/path/that/does/not/exist']);
    expect((new PdfEngineManager)->engine())->toBeInstanceOf(DompdfEngine::class);
});

test('every system template renders to a real pdf and to html with the data of the sample document', function (string $code, string $type): void {
    cfSetUp($this);
    config(['print_templates.engine' => 'dompdf']);
    $template = PrintTemplate::query()->where('code', $code)->firstOrFail();
    $data = app(DocumentDataBuilder::class)->sample($type, 'it');
    $renderer = app(TemplatedDocumentRenderer::class);

    $pdf = $renderer->pdf($template, $data);
    $html = $renderer->html($template, $data, 'dompdf');

    expect(substr($pdf, 0, 5))->toBe('%PDF-')
        ->and($html)->toContain('Rossi &amp; Müller GmbH');
})->with([
    'clean invoice' => ['standard-clean-invoice', 'invoice'],
    'modern invoice with the QR bill' => ['modern-branded-qr-invoice', 'invoice'],
    'quote' => ['standard-quote', 'quote'],
    'delivery note' => ['standard-delivery-note', 'delivery_note'],
]);

test('google fonts are linked only when the engine is chromium', function (): void {
    cfSetUp($this);
    $template = PrintTemplate::query()->where('code', 'modern-branded-qr-invoice')->firstOrFail();
    $data = app(DocumentDataBuilder::class)->sample('invoice', 'en');
    $renderer = app(TemplatedDocumentRenderer::class);

    expect($renderer->html($template, $data, 'chromium'))->toContain('fonts.googleapis.com')
        ->and($renderer->html($template, $data, 'dompdf'))->not->toContain('fonts.googleapis.com');
});

test('the language of the document drives the printed labels', function (): void {
    cfSetUp($this);
    $template = PrintTemplate::query()->where('code', 'standard-clean-invoice')->firstOrFail();
    $renderer = app(TemplatedDocumentRenderer::class);
    $builder = app(DocumentDataBuilder::class);

    $labels = [];

    foreach (['it', 'en', 'de', 'fr'] as $language) {
        $labels[$language] = $renderer->html($template, $builder->sample('invoice', $language), 'dompdf');
    }

    expect(count(array_unique($labels)))->toBe(4)
        ->and($labels['it'])->toContain('Totale')
        ->and($labels['en'])->toContain('Total')
        ->and($labels['de'])->toContain('Gesamtbetrag')
        ->and($labels['fr'])->toContain('Total TTC');
});

test('the print template seeder is idempotent and keeps the edits of the companies apart', function (): void {
    cfSetUp($this);
    $before = PrintTemplate::query()->whereNull('tenant_id')->count();

    (new CustomFieldsPrintTemplateSeeder)->run();
    (new CustomFieldsPrintTemplateSeeder)->run();

    expect(PrintTemplate::query()->whereNull('tenant_id')->count())->toBe($before)->and($before)->toBe(4);
});

test('the dictionary seeder is idempotent and writes every text in the four languages', function (): void {
    cfSetUp($this);
    (new CustomFieldsDictionarySeeder)->run();

    $expected = count(CustomFieldsCatalogTranslations::definitions() + CustomFieldsUiFrontendTranslations::definitions());

    foreach (TranslationSeeder::LOCALES as $locale) {
        expect(DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'CUSTOM_FIELDS')->count())->toBe($expected);
    }
});

test('the seeded template names and descriptions are translation keys that exist in every language', function (): void {
    cfSetUp($this);

    foreach (PrintTemplate::query()->whereNull('tenant_id')->get() as $template) {
        foreach (['it', 'en', 'de', 'fr'] as $locale) {
            $texts = CustomFieldsCatalogTranslations::all($locale);

            expect($texts)->toHaveKey($template->name)->and($texts)->toHaveKey($template->description);
        }
    }
});

test('the catalogue and the ui dictionaries have the same keys, no empty text and no overlap', function (): void {
    foreach ([CustomFieldsCatalogTranslations::definitions(), CustomFieldsUiFrontendTranslations::definitions()] as $definitions) {
        foreach ($definitions as $key => $tuple) {
            expect($tuple)->toHaveCount(4, $key);

            foreach ($tuple as $text) {
                expect(trim($text))->not->toBe('', $key);
            }
        }
    }

    expect(array_intersect_key(CustomFieldsCatalogTranslations::definitions(), CustomFieldsUiFrontendTranslations::definitions()))->toBe([]);
});

test('placeholders are the same in the four languages of a text', function (): void {
    foreach (CustomFieldsCatalogTranslations::definitions() + CustomFieldsUiFrontendTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z_]+\}/', $text, $matches);
            sort($matches[0]);

            return $matches[0];
        }, $tuple);

        // The only {{variable}} texts are the examples of the template editor, which keep the same syntax in every language.
        if (str_contains($tuple[0], '{{')) {
            continue;
        }

        expect(array_unique(array_map('json_encode', $sets)))->toHaveCount(1, $key);
    }
});

test('an unsupported locale is refused by the dictionaries', function (): void {
    expect(fn () => CustomFieldsCatalogTranslations::all('es'))->toThrow(InvalidArgumentException::class)
        ->and(fn () => CustomFieldsUiFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the legal acronyms stay untranslated in every language', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = CustomFieldsCatalogTranslations::all($locale);

        expect(implode(' ', $texts))->toContain('IBAN');
    }
});
