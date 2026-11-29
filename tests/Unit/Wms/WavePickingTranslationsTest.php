<?php

declare(strict_types=1);

use Database\Seeders\Translations\ItalianFrontendTranslations;
use Database\Seeders\Translations\WavePickingUiFrontendTranslations;
use Modules\Wms\Picking\Enums\CartStatus;
use Modules\Wms\Picking\Enums\DeliveryPriority;
use Modules\Wms\Picking\Enums\PickingStrategy;
use Modules\Wms\Picking\Enums\ScaleMode;
use Modules\Wms\Picking\Enums\ShortReason;
use Modules\Wms\Picking\Enums\TaskLineStatus;
use Modules\Wms\Picking\Enums\WaveOrderStatus;
use Modules\Wms\Picking\Enums\WaveStatus;
use Modules\Wms\Picking\Enums\WeightSource;

const WAVE_PICKING_LOCALES = ['it', 'en', 'de', 'fr'];

test('every text of the picking screens exists and is filled in the four languages', function (): void {
    foreach (WavePickingUiFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('every enumeration value that is shown has a label', function (): void {
    foreach (WAVE_PICKING_LOCALES as $locale) {
        $texts = WavePickingUiFrontendTranslations::all($locale);
        $missing = [];

        foreach ([PickingStrategy::class, WaveStatus::class, WaveOrderStatus::class, TaskLineStatus::class, ShortReason::class, CartStatus::class, ScaleMode::class, DeliveryPriority::class, WeightSource::class] as $enum) {
            foreach ($enum::cases() as $case) {
                if (trim((string) ($texts['WMSPICK.V.'.$case->value] ?? '')) === '') {
                    $missing[] = $enum.'::'.$case->name;
                }
            }
        }

        expect($missing)->toBe([], "Enum labels missing in {$locale}");
    }
});

test('the keys of the picking screens never overlap the ones of the global dictionary', function (): void {
    $global = ItalianFrontendTranslations::all();

    expect(array_intersect_key(WavePickingUiFrontendTranslations::all('it'), $global))->toBe([]);
});

test('the placeholders of a text are the same in the four languages', function (): void {
    foreach (WavePickingUiFrontendTranslations::definitions() as $key => $texts) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $texts);

        expect(count(array_unique(array_map('json_encode', $sets))))->toBe(1, $key);
    }
});
