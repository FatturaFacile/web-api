<?php

declare(strict_types=1);

use Database\Seeders\Translations\ItalianFrontendTranslations;
use Database\Seeders\Translations\WmsLogisticsUiFrontendTranslations;
use Modules\Wms\Enterprise\Enums\ContainerType;

const WMS_LOGISTICS_LOCALES = ['it', 'en', 'de', 'fr'];

test('every text of the logistics screens exists and is filled in the four languages', function (): void {
    foreach (WmsLogisticsUiFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('a placeholder of a text is written in the same way in every language', function (): void {
    foreach (WmsLogisticsUiFrontendTranslations::definitions() as $key => $texts) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z]+\}/', $text, $matches);
            sort($matches[0]);

            return $matches[0];
        }, $texts);

        expect(array_unique(array_map('json_encode', $placeholders)))->toHaveCount(1, $key);
    }
});

test('the pallet types offered by the planner have a label', function (): void {
    foreach (WMS_LOGISTICS_LOCALES as $locale) {
        $texts = WmsLogisticsUiFrontendTranslations::all($locale);

        foreach (['euro_pallet', 'industrial_pallet', 'roll_cage'] as $type) {
            expect(ContainerType::tryFrom($type))->not->toBeNull()
                ->and(trim((string) ($texts['WMSLOG.V.'.$type] ?? '')))->not->toBe('', "{$locale} {$type}");
        }
    }
});

test('the keys of the logistics screens never overlap the ones of the global dictionary', function (): void {
    $global = ItalianFrontendTranslations::all();

    expect(array_intersect_key(WmsLogisticsUiFrontendTranslations::all('it'), $global))->toBe([]);
});

test('an unsupported language is refused', function (): void {
    expect(fn () => WmsLogisticsUiFrontendTranslations::all('xx'))->toThrow(InvalidArgumentException::class);
});

test('the API messages of cartonization and pallets exist in the four backend dictionaries', function (): void {
    $keys = ['cartonization_nothing_to_pack', 'cartonization_too_large', 'cartonization_no_cartons', 'carton_max_below_tare', 'dimensions_incomplete', 'pallet_nothing_to_build', 'pallet_not_built', 'pallet_already_moving', 'pallet_container_invalid'];

    foreach (WMS_LOGISTICS_LOCALES as $locale) {
        $dictionary = require base_path("lang/{$locale}/wms_picking.php");

        foreach ($keys as $key) {
            expect(trim((string) ($dictionary['errors'][$key] ?? '')))->not->toBe('', "{$locale} errors.{$key}");
        }

        expect(trim((string) ($dictionary['pallet']['unit_note'] ?? '')))->not->toBe('', "{$locale} pallet.unit_note");
    }
});
