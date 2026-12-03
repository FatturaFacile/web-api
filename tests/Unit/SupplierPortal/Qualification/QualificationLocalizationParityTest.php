<?php

declare(strict_types=1);

use Database\Seeders\Translations\SelfBillingFrontendTranslations;
use Database\Seeders\Translations\SupplierAreaFrontendTranslations;
use Database\Seeders\Translations\SupplierOrderCollaborationFrontendTranslations;
use Database\Seeders\Translations\SupplierQualificationFrontendTranslations;
use Database\Seeders\Translations\VendorRatingFrontendTranslations;
use Modules\SupplierPortal\Support\SupplierDocumentCatalogue;

const SQ_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @param  array<string, mixed>  $array
 * @return array<string, string>
 */
function sqFlatten(array $array, string $prefix = ''): array
{
    $flat = [];

    foreach ($array as $key => $value) {
        is_array($value) ? $flat += sqFlatten($value, $prefix.$key.'.') : $flat[$prefix.$key] = (string) $value;
    }

    return $flat;
}

/**
 * @return list<string>
 */
function sqPlaceholders(string $text, string $pattern): array
{
    preg_match_all($pattern, $text, $matches);
    sort($matches[0]);

    return $matches[0];
}

test('the backend dictionary has the same keys and placeholders in the four locales', function (): void {
    $dictionaries = [];

    foreach (SQ_LOCALES as $locale) {
        $dictionaries[$locale] = sqFlatten(require lang_path("{$locale}/supplier_qualification.php"));
    }

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys($dictionaries[$locale]))->toBe(array_keys($dictionaries['en']));

        foreach ($dictionaries['en'] as $key => $english) {
            expect(trim($dictionaries[$locale][$key]))->not->toBe('', "{$locale}.{$key} is empty")
                ->and(sqPlaceholders($dictionaries[$locale][$key], '/:[a-z_]+/'))->toBe(sqPlaceholders($english, '/:[a-z_]+/'), "{$locale}.{$key} placeholders");
        }
    }
});

test('the backend dictionary names every document of the catalogue and every reason and error', function (): void {
    $english = sqFlatten(require lang_path('en/supplier_qualification.php'));

    foreach (SupplierDocumentCatalogue::codes() as $code) {
        expect($english)->toHaveKey("documents.{$code}");
    }

    foreach (['missing', 'rejected', 'expired'] as $reason) {
        expect($english)->toHaveKey("reasons.{$reason}");
    }

    foreach (['expiring', 'expiry_day', 'expired'] as $kind) {
        expect($english)->toHaveKey("notification.{$kind}.subject")->toHaveKey("notification.{$kind}.body")
            ->toHaveKey("portal_notification.{$kind}.subject")->toHaveKey("portal_notification.{$kind}.body");
    }

    foreach (['login', 'invitation', 'second_factor', 'enable_two_factor'] as $kind) {
        expect($english)->toHaveKey("mail.{$kind}.subject")->toHaveKey("mail.{$kind}.body");
    }
});

test('the frontend dictionary has the same keys, filled and with the same placeholders, in the four locales', function (): void {
    $definitions = SupplierQualificationFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($key)->toStartWith('SUPPLIER_QUALIFICATION.')->and($tuple)->toHaveCount(4);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', "{$key}[{$index}] is empty")
                ->and(sqPlaceholders($text, '/\{\{[a-z_]+\}\}/'))->toBe(sqPlaceholders($tuple[1], '/\{\{[a-z_]+\}\}/'), "{$key}[{$index}] placeholders");
        }
    }

    $keys = array_keys(SupplierQualificationFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(SupplierQualificationFrontendTranslations::all($locale)))->toBe($keys);
    }

    expect(fn () => SupplierQualificationFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('no frontend key is the prefix of another one, so the dictionary can be nested', function (): void {
    $keys = array_keys(SupplierQualificationFrontendTranslations::definitions());

    $clashes = [];

    foreach ($keys as $key) {
        foreach ($keys as $other) {
            if (str_starts_with($other, $key.'.')) {
                $clashes[] = "{$key} is a prefix of {$other}";
            }
        }
    }

    expect($clashes)->toBe([]);
});

test('every error code of the backend dictionary can be shown by the frontend', function (): void {
    $english = sqFlatten(require lang_path('en/supplier_qualification.php'));
    $frontend = SupplierQualificationFrontendTranslations::all('en');

    // The gate messages are built on the server (they list the documents); the API reports supplier_compliance_blocked.
    $serverOnly = ['purchase_order_blocked', 'payment_blocked'];

    foreach (array_keys($english) as $key) {
        if (! str_starts_with($key, 'errors.')) {
            continue;
        }

        $code = substr($key, strlen('errors.'));

        if (in_array($code, $serverOnly, true)) {
            continue;
        }

        expect($frontend)->toHaveKey("SUPPLIER_QUALIFICATION.ERROR.{$code}");
    }

    expect($frontend)->toHaveKey('SUPPLIER_QUALIFICATION.ERROR.supplier_compliance_blocked');
});

test('the supplier area dictionary is filled in the four locales, with the same placeholders and no key prefixing another', function (): void {
    $definitions = SupplierAreaFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($key)->toStartWith('SUPPLIER_AREA.')->and($tuple)->toHaveCount(4);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', "{$key}[{$index}] is empty")
                ->and(sqPlaceholders($text, '/\{\{[a-z_]+\}\}/'))->toBe(sqPlaceholders($tuple[1], '/\{\{[a-z_]+\}\}/'), "{$key}[{$index}] placeholders");
        }

        foreach (array_keys($definitions) as $other) {
            expect(str_starts_with($other, $key.'.'))->toBeFalse("{$key} is a prefix of {$other}");
        }
    }

    $keys = array_keys(SupplierAreaFrontendTranslations::all('en'));

    foreach (['it', 'de', 'fr'] as $locale) {
        expect(array_keys(SupplierAreaFrontendTranslations::all($locale)))->toBe($keys);
    }

    expect(fn () => SupplierAreaFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);

    foreach ([SupplierQualificationFrontendTranslations::class, SupplierOrderCollaborationFrontendTranslations::class, VendorRatingFrontendTranslations::class, SelfBillingFrontendTranslations::class] as $class) {
        expect(array_intersect(array_keys($definitions), array_keys($class::definitions())))->toBe([]);
    }
});

test('the frontend dictionary does not overlap with the other supplier portal parts', function (): void {
    $mine = array_keys(SupplierQualificationFrontendTranslations::definitions());

    foreach ([SupplierOrderCollaborationFrontendTranslations::class, VendorRatingFrontendTranslations::class, SelfBillingFrontendTranslations::class] as $class) {
        expect(array_intersect($mine, array_keys($class::definitions())))->toBe([]);
    }
});
