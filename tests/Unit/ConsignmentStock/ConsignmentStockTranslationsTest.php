<?php

declare(strict_types=1);

use Database\Seeders\Translations\ConsignmentStockTranslations;
use Database\Seeders\Translations\ConsignmentStockUiTranslations;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;
use Modules\ConsignmentStock\Domain\Fiscal\ChKonsignationslagerZollMwStStrategy;
use Modules\ConsignmentStock\Domain\Fiscal\ItArt6Dpr633CallOffStockArt41BisStrategy;

test('every text exists in the four locales and is not empty', function (): void {
    foreach (ConsignmentStockTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', $key.' locale '.$index);
        }
    }
});

test('the placeholders are the same in all four locales', function (): void {
    foreach (ConsignmentStockTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect($sets[1])->toBe($sets[0], $key)->and($sets[2])->toBe($sets[0], $key)->and($sets[3])->toBe($sets[0], $key);
    }
});

test('the dictionary resolves each locale and rejects an unknown one', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(ConsignmentStockTranslations::all($locale))->toHaveKey('CONSIGNMENT.ERR.NOTHING_CONSUMED');
    }

    expect(fn () => ConsignmentStockTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the screens dictionary is part of the module dictionary', function (): void {
    expect(array_diff_key(ConsignmentStockUiTranslations::definitions(), ConsignmentStockTranslations::definitions()))->toBe([]);
});

test('every legal annotation written to the register has a text', function (): void {
    $keys = array_keys(ConsignmentStockTranslations::all('it'));

    foreach (['IT_EU' => new ItArt6Dpr633CallOffStockArt41BisStrategy, 'CH' => new ChKonsignationslagerZollMwStStrategy] as $strategy) {
        foreach (Direction::cases() as $direction) {
            foreach (RegisterMovementType::cases() as $movement) {
                expect($keys)->toContain('CONSIGNMENT.LEGAL.'.$strategy->registerNoteKey($direction, $movement));
            }
        }

        expect($keys)->toContain('CONSIGNMENT.LEGAL.'.$strategy->legalBasisKey());
    }
});

test('the frontend keys of the module are served by the dictionary', function (): void {
    $keys = array_keys(ConsignmentStockTranslations::all('en'));

    expect($keys)->toContain('NAV.CONSIGNMENT')->and($keys)->toContain('PAGE_TITLE.CONSIGNMENT_DASHBOARD');
});
