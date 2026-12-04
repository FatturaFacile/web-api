<?php

declare(strict_types=1);

use Database\Seeders\Translations\MultiEchelonInventoryUiFrontendTranslations;
use Database\Seeders\Translations\PurchasingConsortiumFrontendTranslations;

test('every text of the consortium and buy tabs is filled in the four languages', function (): void {
    foreach (PurchasingConsortiumFrontendTranslations::definitions() as $key => $texts) {
        expect($texts)->toHaveCount(4, $key);

        foreach ($texts as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }
});

test('the consortium keys do not overlap with the keys of the optimization workspace', function (): void {
    $overlap = array_intersect_key(PurchasingConsortiumFrontendTranslations::definitions(), MultiEchelonInventoryUiFrontendTranslations::definitions());

    expect(array_keys($overlap))->toBe([]);
});

test('every status and method has a label and placeholders are the same in every language', function (): void {
    $values = ['cons_member_INVITED', 'cons_member_ACCEPTED', 'cons_member_DECLINED', 'cons_member_WITHDRAWN', 'cons_method_quantity', 'cons_method_value', 'cons_method_fixed_share', 'cons_run_DRAFT', 'cons_run_APPROVED', 'cons_run_ORDERED', 'cons_run_CANCELLED'];

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = PurchasingConsortiumFrontendTranslations::all($locale);

        foreach ($values as $value) {
            expect(trim((string) ($texts['MEIO.V.'.$value] ?? '')))->not->toBe('', $locale.' '.$value);
        }
    }

    foreach (PurchasingConsortiumFrontendTranslations::definitions() as $key => $tuple) {
        $placeholders = array_map(static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        }, $tuple);

        expect(array_unique(array_map('json_encode', $placeholders)))->toHaveCount(1, $key);
    }
});
