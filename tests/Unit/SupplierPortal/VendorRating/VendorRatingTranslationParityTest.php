<?php

declare(strict_types=1);

use Database\Seeders\Translations\VendorRatingFrontendTranslations;
use Illuminate\Support\Arr;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\Enums\VendorRatingTier;
use Modules\SupplierPortal\ValueObjects\RatingProfile;

const VR_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return list<string>
 */
function vrLangKeys(string $locale): array
{
    $keys = array_keys(Arr::dot(require base_path("lang/{$locale}/vendor_rating.php")));
    sort($keys);

    return $keys;
}

it('has the same backend keys in the four locales', function (): void {
    $english = vrLangKeys('en');

    expect($english)->not->toBeEmpty();

    foreach (VR_LOCALES as $locale) {
        expect(vrLangKeys($locale))->toBe($english);
    }
});

it('has no empty backend text', function (): void {
    foreach (VR_LOCALES as $locale) {
        foreach (Arr::dot(require base_path("lang/{$locale}/vendor_rating.php")) as $key => $text) {
            expect(trim((string) $text))->not->toBe('', "{$locale}: {$key}");
        }
    }
});

it('keeps the same placeholders in every backend locale', function (): void {
    $placeholders = static function (string $text): array {
        preg_match_all('/:[a-z_]+/', $text, $matches);
        $found = array_values(array_unique($matches[0]));
        sort($found);

        return $found;
    };

    $english = Arr::dot(require base_path('lang/en/vendor_rating.php'));

    foreach (['it', 'de', 'fr'] as $locale) {
        foreach (Arr::dot(require base_path("lang/{$locale}/vendor_rating.php")) as $key => $text) {
            expect($placeholders((string) $text))->toBe($placeholders((string) $english[$key]), "{$locale}: {$key}");
        }
    }
});

it('has the same frontend keys with a text in every locale', function (): void {
    foreach (VendorRatingFrontendTranslations::definitions() as $key => $tuple) {
        expect($tuple)->toHaveCount(4, $key)
            ->and(str_starts_with($key, 'VENDOR_RATING.'))->toBeTrue($key);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    $english = array_keys(VendorRatingFrontendTranslations::all('en'));

    foreach (VR_LOCALES as $locale) {
        expect(array_keys(VendorRatingFrontendTranslations::all($locale)))->toBe($english);
    }

    expect(fn () => VendorRatingFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

it('keeps the same placeholders in every frontend locale', function (): void {
    foreach (VendorRatingFrontendTranslations::definitions() as $key => $tuple) {
        $sets = array_map(static function (string $text): array {
            preg_match_all('/\{[a-z_]+\}/', $text, $matches);
            $found = array_values(array_unique($matches[0]));
            sort($found);

            return $found;
        }, $tuple);

        expect($sets[0])->toBe($sets[1], $key)->and($sets[2])->toBe($sets[1], $key)->and($sets[3])->toBe($sets[1], $key);
    }
});

it('translates every tier and KPI in the frontend dictionary', function (): void {
    $keys = array_keys(VendorRatingFrontendTranslations::all('en'));

    foreach (VendorRatingTier::values() as $tier) {
        expect($keys)->toContain("VENDOR_RATING.TIER.{$tier}.NAME", "VENDOR_RATING.TIER.{$tier}.MEANING");
    }

    foreach (VendorRatingKpi::values() as $kpi) {
        $kpi = strtoupper($kpi);
        expect($keys)->toContain("VENDOR_RATING.KPI.{$kpi}.NAME", "VENDOR_RATING.KPI.{$kpi}.DESCRIPTION", "VENDOR_RATING.KPI.{$kpi}.TOOLTIP");
    }

    expect($keys)->toContain('VENDOR_RATING.TIER.UNRATED.NAME');
});

it('translates every error code and hint code the API reports', function (): void {
    $frontend = array_keys(VendorRatingFrontendTranslations::all('en'));
    $backend = require base_path('lang/en/vendor_rating.php');

    foreach (array_keys($backend['errors']) as $code) {
        expect($frontend)->toContain('VENDOR_RATING.ERROR.'.strtoupper($code));
    }

    foreach (array_keys($backend['hints']) as $code) {
        expect($frontend)->toContain('VENDOR_RATING.HINT.'.$code);
    }

    // The profile violations the domain can report are all translated.
    $violations = RatingProfile::violations(['delivery' => '120', 'quality' => '0', 'price' => '0', 'compliance' => '0'], '10', '20', '30', 99);

    foreach ($violations as $code) {
        expect(array_keys($backend['errors']))->toContain($code);
    }
});
