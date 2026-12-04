<?php

declare(strict_types=1);

use Database\Seeders\Translations\FrontierCrossBorderDocumentTranslations;
use Database\Seeders\Translations\FrontierCrossBorderFrontendTranslations;

/**
 * @param  array<string, array{0: string, 1: string, 2: string, 3: string}>  $definitions
 * @return list<string>
 */
function frontierTranslationProblems(array $definitions): array
{
    $problems = [];

    foreach ($definitions as $key => $tuple) {
        if (count($tuple) !== 4) {
            $problems[] = "{$key}: not four locales";

            continue;
        }

        $placeholders = static function (string $text): array {
            preg_match_all('/\{(\w+)\}/', $text, $matches);
            sort($matches[1]);

            return $matches[1];
        };

        foreach ($tuple as $index => $text) {
            if (trim($text) === '') {
                $problems[] = "{$key}: empty text at {$index}";
            }

            if ($placeholders($text) !== $placeholders($tuple[0])) {
                $problems[] = "{$key}: placeholders differ at {$index}";
            }
        }
    }

    return $problems;
}

test('the document labels have the four locales with the same placeholders', function (): void {
    expect(frontierTranslationProblems(FrontierCrossBorderDocumentTranslations::definitions()))->toBe([]);

    $keys = array_keys(FrontierCrossBorderDocumentTranslations::definitions());

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        expect(array_keys(FrontierCrossBorderDocumentTranslations::all($locale)))->toBe($keys);
    }
});

test('the UI texts have the four locales with the same placeholders and a unique prefix', function (): void {
    $definitions = FrontierCrossBorderFrontendTranslations::definitions();

    expect(frontierTranslationProblems($definitions))->toBe([])
        ->and($definitions)->not->toBeEmpty();

    foreach (array_keys($definitions) as $key) {
        expect(str_starts_with($key, 'xborder.') || str_starts_with($key, 'NAV.') || str_starts_with($key, 'PAGE_TITLE.') || str_starts_with($key, 'BREADCRUMB.'))->toBeTrue("Unexpected key {$key}");
    }
});

test('every label the documents ask for exists in the dictionary', function (): void {
    $root = dirname(__DIR__, 4).'/modules/18_Payroll';
    $files = [
        ...glob($root.'/resources/views/frontier-*.blade.php') ?: [],
        ...glob($root.'/src/Services/Frontier/*.php') ?: [],
    ];
    $used = [];

    foreach ($files as $file) {
        preg_match_all('/XBORDER_PDF\.[A-Z0-9_]+/', (string) file_get_contents($file), $matches);
        $used = [...$used, ...$matches[0]];
    }

    $missing = array_values(array_diff(array_unique($used), array_keys(FrontierCrossBorderDocumentTranslations::definitions())));

    expect($used)->not->toBeEmpty()
        ->and($missing)->toBe([]);
});

test('every code the API reports has a UI text', function (): void {
    $keys = array_keys(FrontierCrossBorderFrontendTranslations::definitions());
    $codes = [
        'permit_not_g', 'canton_not_border', 'municipality_outside_zone', 'municipality_unverified', 'not_daily_return', 'nights_away_exceeded',
        'status_date_missing', 'regime_mismatch', 'tariff_mismatch', 'residence_not_italy', 'continuity_interrupted', 'hired_after_transition',
        'telework_over_threshold', 'telework_near_threshold', 'exchange_rate_missing', 'regime_not_applicable', 'no_closed_payslips', 'share_not_applied',
        'ok', 'warning', 'critical', 'breach', 'old', 'new', 'not_covered',
        'frontier_old_regime', 'frontier_new_regime', 'teleworking_ratio', 'residence_municipality',
        'frontier_status_loss', 'permanent_establishment', 'social_security_coordination',
        'swiss_office', 'italy_remote', 'business_travel_ch', 'business_travel_other', 'leave_holiday',
    ];
    $missing = array_values(array_filter($codes, static fn (string $code): bool => ! in_array("xborder.code.{$code}", $keys, true)));

    expect($missing)->toBe([]);
});

test('an unsupported locale is refused', function (): void {
    FrontierCrossBorderDocumentTranslations::all('es');
})->throws(InvalidArgumentException::class);
