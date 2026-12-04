<?php

declare(strict_types=1);

use Database\Seeders\Translations\ItalianFrontendTranslations;
use Database\Seeders\Translations\MultiEchelonInventoryUiFrontendTranslations;

const MEIO_LOCALES = ['it', 'en', 'de', 'fr'];

test('every text of the inventory optimization screens exists and is filled in the four languages', function (): void {
    foreach (MultiEchelonInventoryUiFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('every quadrant, class, action, status, criterion and month has a label', function (): void {
    $values = [];

    foreach (['A', 'B', 'C'] as $abc) {
        $values[] = 'abc_'.$abc;

        foreach (['X', 'Y', 'Z'] as $xyz) {
            $values[] = $abc.$xyz;
            $values[] = $abc.$xyz.'_desc';
        }
    }

    foreach (['X', 'Y', 'Z'] as $xyz) {
        $values[] = 'xyz_'.$xyz;
    }

    foreach (['action_OK', 'action_INTERNAL_TRANSFER', 'action_EXTERNAL_PO', 'reorder_below_rop', 'reorder_ok', 'status_PENDING', 'status_APPROVED', 'status_REJECTED', 'status_EXECUTED', 'criterion_revenue', 'criterion_contribution_margin', 'criterion_pick_frequency', 'lt_history', 'lt_catalog', 'lt_policy', 'slob_90', 'slob_180', 'slob_365'] as $value) {
        $values[] = $value;
    }

    foreach (range(1, 12) as $month) {
        $values[] = 'month_'.$month;
    }

    foreach (MEIO_LOCALES as $locale) {
        $texts = MultiEchelonInventoryUiFrontendTranslations::all($locale);
        $missing = array_values(array_filter($values, static fn (string $value): bool => trim((string) ($texts['MEIO.V.'.$value] ?? '')) === ''));

        expect($missing)->toBe([], "Labels missing in {$locale}");
    }
});

test('the keys of the inventory optimization screens never overlap the ones of the global dictionary', function (): void {
    expect(array_intersect_key(MultiEchelonInventoryUiFrontendTranslations::all('it'), ItalianFrontendTranslations::all()))->toBe([]);
});

test('the placeholders of a text are the same in the four languages', function (): void {
    foreach (MultiEchelonInventoryUiFrontendTranslations::definitions() as $key => $texts) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $texts);

        expect(count(array_unique(array_map('json_encode', $sets))))->toBe(1, $key);
    }
});
