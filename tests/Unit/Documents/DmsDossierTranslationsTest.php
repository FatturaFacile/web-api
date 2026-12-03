<?php

declare(strict_types=1);

use Database\Seeders\FrontendTranslationSeeder;
use Database\Seeders\Translations\DmsDossierFrontendTranslations;
use Database\Seeders\Translations\ElectronicSignatureFrontendTranslations;

/**
 * The labels of the dossier are seed data in the four languages: the frontend ships no copy of them.
 *
 * @return list<string>
 */
function dossierPlaceholders(string $text): array
{
    preg_match_all('/\{([a-zA-Z]+)\}/', $text, $matches);
    sort($matches[1]);

    return $matches[1];
}

test('every label exists in the four languages with the same placeholders', function (): void {
    foreach (DmsDossierFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', "{$key} [{$index}] is empty");
            expect(dossierPlaceholders($text))->toBe(dossierPlaceholders($tuple[0]), "{$key} [{$index}] placeholders differ from the Italian text");
        }
    }
});

test('each language resolves the same keys and an unknown language is refused', function (): void {
    $it = DmsDossierFrontendTranslations::all('it');

    foreach (['en', 'de', 'fr'] as $locale) {
        expect(array_keys(DmsDossierFrontendTranslations::all($locale)))->toBe(array_keys($it));
    }

    expect(fn () => DmsDossierFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the labels are registered with the frontend translation seeder and share no key with the others', function (): void {
    $seeder = file_get_contents((new ReflectionClass(FrontendTranslationSeeder::class))->getFileName());

    expect($seeder)->toContain('DmsDossierFrontendTranslations::all($locale)');

    $keys = array_keys(DmsDossierFrontendTranslations::definitions());
    $signature = array_keys(ElectronicSignatureFrontendTranslations::definitions());

    expect(array_intersect($keys, $signature))->toBe([]);
});

test('the labels the screens build from a value exist for every value', function (): void {
    $keys = array_keys(DmsDossierFrontendTranslations::definitions());
    $expected = [];

    foreach (['none', 'pending', 'signed', 'declined', 'expired', 'cancelled', 'locked'] as $value) {
        $expected[] = "dmsDossier.signature.{$value}";
    }
    foreach (['queued', 'processing', 'completed', 'failed'] as $value) {
        $expected[] = "dmsDossier.ocr.{$value}";
    }
    foreach (['web', 'mobile_camera', 'signature', 'restore', 'api'] as $value) {
        $expected[] = "dmsDossier.source.{$value}";
    }
    foreach (['contract', 'invoice', 'receipt', 'identity', 'certificate', 'correspondence', 'technical', 'hr', 'other'] as $value) {
        $expected[] = "dmsDossier.category.{$value}";
    }
    foreach (['ocr', 'title', 'description', 'metadata'] as $value) {
        $expected[] = "dmsDossier.snippet.{$value}";
    }
    foreach (['queued', 'uploading', 'created', 'duplicate', 'quota_exceeded', 'failed'] as $value) {
        $expected[] = "dmsDossier.upload.status.{$value}";
    }
    foreach (['original_name', 'mime_type', 'size', 'sha256', 'uploaded_by'] as $value) {
        $expected[] = "dmsDossier.field.{$value}";
    }
    foreach (['contact', 'supplier', 'sales_order', 'purchase_order', 'project', 'employee', 'quote', 'invoice', 'supplier_invoice', 'delivery_note', 'service_contract', 'supplier_contract', 'asset', 'work_order', 'expense', 'ticket'] as $value) {
        $expected[] = "dmsDossier.entity.{$value}";
    }

    expect(array_values(array_diff($expected, $keys)))->toBe([]);
});
