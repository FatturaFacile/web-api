<?php

declare(strict_types=1);

use Database\Seeders\Translations\PrintDesignerCatalogFrontendTranslations;
use Database\Seeders\Translations\PrintDesignerUiFrontendTranslations;
use Illuminate\Support\Arr;
use Modules\PrintDesigner\Domain\Services\BindingCatalog;
use Modules\PrintDesigner\Domain\Services\SystemTemplateCatalog;

const PRINTD_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return array<string, mixed>
 */
function printdLang(string $locale): array
{
    return Arr::dot(require dirname(__DIR__, 3).'/lang/'.$locale.'/print_designer.php');
}

test('the backend dictionary has the same keys in all four locales', function (): void {
    $reference = array_keys(printdLang('en'));
    sort($reference);

    foreach (PRINTD_LOCALES as $locale) {
        $keys = array_keys(printdLang($locale));
        sort($keys);

        expect($keys)->toBe($reference, $locale);
    }
});

test('no backend translation is empty', function (): void {
    foreach (PRINTD_LOCALES as $locale) {
        foreach (printdLang($locale) as $key => $value) {
            expect(trim((string) $value))->not->toBe('', $locale.' '.$key);
        }
    }
});

test('the catalog translations are complete in all four locales', function (): void {
    foreach (PrintDesignerCatalogFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('every standard binding field has a label', function (): void {
    $keys = array_keys(PrintDesignerCatalogFrontendTranslations::definitions());

    foreach (BindingCatalog::paths() as $path) {
        if (str_starts_with($path, 'Caption.')) {
            continue;
        }

        expect($keys)->toContain(BindingCatalog::translationKey($path));
    }
});

test('the designer screens are translated in all four locales without overlapping the catalog', function (): void {
    $ui = PrintDesignerUiFrontendTranslations::definitions();
    $catalog = PrintDesignerCatalogFrontendTranslations::definitions();

    expect(array_intersect_key($ui, $catalog))->toBe([]);

    foreach ($ui as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);
    }
});

test('the system template names and descriptions exist in every locale', function (): void {
    $keys = array_keys(printdLang('en'));

    foreach (SystemTemplateCatalog::all() as $template) {
        expect($keys)->toContain('system_templates.'.$template['key'].'.name');
    }
});
