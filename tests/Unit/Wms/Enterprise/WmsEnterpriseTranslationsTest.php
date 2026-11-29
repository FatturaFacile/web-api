<?php

declare(strict_types=1);

use Database\Seeders\Translations\ItalianFrontendTranslations;
use Database\Seeders\Translations\WmsEnterpriseUiFrontendTranslations;
use Modules\Wms\Enterprise\Enums\ContainerType;
use Modules\Wms\Enterprise\Enums\LoadUnitStatus;
use Modules\Wms\Enterprise\Enums\ShipmentStatus;
use Modules\Wms\Enterprise\Services\WarehouseMapService;

const WMS_ENTERPRISE_LOCALES = ['it', 'en', 'de', 'fr'];

test('every text of the enterprise WMS screens exists and is filled in the four languages', function (): void {
    foreach (WmsEnterpriseUiFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('the placeholders of a text are the same in every language', function (): void {
    foreach (WmsEnterpriseUiFrontendTranslations::definitions() as $key => $texts) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z]+\}/', $text, $found);
            sort($found[0]);

            return $found[0];
        }, $texts);

        expect(array_unique(array_map('json_encode', $placeholders)))->toHaveCount(1, $key);
    }
});

test('every enumeration value that is shown has a label', function (): void {
    foreach (WMS_ENTERPRISE_LOCALES as $locale) {
        $texts = WmsEnterpriseUiFrontendTranslations::all($locale);
        $missing = [];

        foreach (LoadUnitStatus::cases() as $case) {
            $missing[] = isset($texts['WMSENT.V.'.$case->value]) ? null : 'status '.$case->value;
        }

        foreach (ShipmentStatus::cases() as $case) {
            $missing[] = isset($texts['WMSENT.V.'.$case->value]) ? null : 'shipment '.$case->value;
        }

        foreach (ContainerType::cases() as $case) {
            $missing[] = isset($texts['WMSENT.V.container_'.$case->value]) ? null : 'container '.$case->value;
        }

        foreach (WarehouseMapService::METRICS as $metric) {
            $missing[] = isset($texts['WMSENT.UI.map.lens_'.$metric]) ? null : 'lens '.$metric;
        }

        expect(array_values(array_filter($missing)))->toBe([], "Enum labels missing in {$locale}");
    }
});

test('the keys of the enterprise WMS screens never overlap the ones of the global dictionary', function (): void {
    expect(array_intersect_key(WmsEnterpriseUiFrontendTranslations::all('it'), ItalianFrontendTranslations::all()))->toBe([]);
});

test('an unsupported locale is refused', function (): void {
    expect(fn () => WmsEnterpriseUiFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});
