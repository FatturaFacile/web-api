<?php

declare(strict_types=1);

use Database\Seeders\Translations\CuttingOptimizerTranslations;
use Modules\CuttingOptimizer\Domain\Enums\ExecutionStatus;
use Modules\CuttingOptimizer\Domain\Enums\GrainDirection;
use Modules\CuttingOptimizer\Domain\Enums\JobStatus;
use Modules\CuttingOptimizer\Domain\Enums\OptimizationType;
use Modules\CuttingOptimizer\Domain\Enums\RemnantStatus;
use Modules\CuttingOptimizer\Domain\Enums\SourceType;
use Modules\CuttingOptimizer\Domain\Enums\StockKind;

const CUT_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [OptimizationType::class, JobStatus::class, SourceType::class, GrainDirection::class, RemnantStatus::class, ExecutionStatus::class, StockKind::class];

    foreach (CUT_LOCALES as $locale) {
        $texts = CuttingOptimizerTranslations::all($locale);

        foreach ($enums as $enum) {
            foreach ($enum::cases() as $case) {
                expect($texts)->toHaveKey('CUTTING.V.'.$case->value);
                expect(trim($texts['CUTTING.V.'.$case->value]))->not->toBe('');
            }
        }

        expect($texts)->toHaveKeys(['CUTTING.V.PROFILE', 'CUTTING.V.REMNANT']);
    }
});

test('every text exists in the four languages and is not blank', function (): void {
    $keys = array_keys(CuttingOptimizerTranslations::definitions());

    expect($keys)->not->toBe([]);

    foreach (CuttingOptimizerTranslations::definitions() as $key => $tuple) {
        expect($tuple, $key)->toHaveCount(4);

        foreach ($tuple as $index => $text) {
            expect(trim($text), $key.' ['.CUT_LOCALES[$index].']')->not->toBe('');
        }
    }

    foreach (CUT_LOCALES as $locale) {
        expect(array_keys(CuttingOptimizerTranslations::all($locale)))->toEqualCanonicalizing(array_keys(CuttingOptimizerTranslations::all('en')));
    }
});

test('the navigation, the page titles and the export, defect and parameter families are seeded', function (): void {
    $texts = CuttingOptimizerTranslations::all('en');

    expect($texts)->toHaveKeys(['NAV.CUTTING', 'NAV.CUTTING_JOBS', 'NAV.CUTTING_REMNANTS', 'NAV.CUTTING_STOCK', 'NAV.CUTTING_WORKSPACE', 'PAGE_TITLE.CUTTING_JOBS', 'PAGE_TITLE.CUTTING_WORKSPACE']);

    foreach (['csv', 'xml', 'dxf', 'gcode', 'labels'] as $format) {
        expect($texts)->toHaveKey('CUTTING.UI.export.'.$format);
    }

    foreach (['knot', 'crack', 'vein', 'stain'] as $type) {
        expect($texts)->toHaveKey('CUTTING.UI.defect.type_'.$type);
    }

    foreach (['blade_kerf_mm', 'head_trim_mm', 'tail_trim_mm', 'clamp_grip_mm', 'part_spacing_mm', 'min_reusable_remnant_length_mm', 'min_reusable_remnant_width_mm', 'min_reusable_remnant_height_mm', 'remnant_priority_enabled', 'allow_90_deg_rotation', 'enforce_grain_direction'] as $parameter) {
        expect($texts)->toHaveKey('CUTTING.UI.param.'.$parameter);
    }
});

test('the API messages and errors exist in the four lang files with the same keys and placeholders', function (): void {
    $reference = require dirname(__DIR__, 3).'/lang/en/cutting_optimizer.php';

    foreach (CUT_LOCALES as $locale) {
        $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/cutting_optimizer.php';

        foreach (['messages', 'errors', 'pdf'] as $group) {
            expect(array_keys($lang[$group]), $locale.' '.$group)->toEqualCanonicalizing(array_keys($reference[$group]));

            foreach ($lang[$group] as $code => $text) {
                preg_match_all('/:([a-z_]+)/', $text, $found);
                preg_match_all('/:([a-z_]+)/', $reference[$group][$code], $expected);

                expect($found[1], $locale.' '.$group.'.'.$code)->toEqualCanonicalizing($expected[1]);
            }
        }
    }
});

test('the client texts of the API codes are the lang texts with {placeholders}', function (): void {
    $it = CuttingOptimizerTranslations::all('it');

    expect($it['CUTTING.ERR.job_not_open'])->toContain('{status}')
        ->and($it['CUTTING.ERR.too_many_pieces'])->toContain('{max}')
        ->and($it['CUTTING.MSG.job_solved'])->not->toBe('');

    expect(fn () => CuttingOptimizerTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});
