<?php

declare(strict_types=1);

use Database\Seeders\Translations\SupplierOrderCollaborationFrontendTranslations;
use Illuminate\Support\Arr;
use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Enums\LogisticUnitType;
use Modules\SupplierPortal\Enums\OrderAttachmentKind;
use Modules\SupplierPortal\Enums\ProposalStatus;

const OC_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return array<string, string> the backend dictionary of a locale, flattened with dots
 */
function ocBackendDictionary(string $locale): array
{
    return Arr::dot(require base_path("lang/{$locale}/supplier_orders.php"));
}

/**
 * @return list<string> the placeholders of a text, sorted
 */
function ocPlaceholders(string $text, string $pattern): array
{
    preg_match_all($pattern, $text, $matches);
    $found = array_unique($matches[0]);
    sort($found);

    return array_values($found);
}

it('has the same backend keys in the four locales, with no empty text', function (): void {
    $reference = array_keys(ocBackendDictionary('en'));

    expect($reference)->not->toBeEmpty();

    foreach (OC_LOCALES as $locale) {
        $dictionary = ocBackendDictionary($locale);

        expect(array_keys($dictionary))->toBe($reference, "locale {$locale}");

        foreach ($dictionary as $key => $text) {
            expect(trim((string) $text))->not->toBe('', "{$locale}.{$key}");
        }
    }
});

it('uses the same placeholders in every language of the backend dictionary', function (): void {
    $english = ocBackendDictionary('en');

    foreach (OC_LOCALES as $locale) {
        foreach (ocBackendDictionary($locale) as $key => $text) {
            expect(ocPlaceholders((string) $text, '/:[a-z_]+/'))->toBe(ocPlaceholders((string) $english[$key], '/:[a-z_]+/'), "{$locale}.{$key}");
        }
    }
});

it('has the four languages for every frontend key, no empty text and the same keys per locale', function (): void {
    $definitions = SupplierOrderCollaborationFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($key)->toStartWith('SUPPLIER_ORDERS.')->and($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    $keys = array_keys($definitions);

    foreach (OC_LOCALES as $locale) {
        expect(array_keys(SupplierOrderCollaborationFrontendTranslations::all($locale)))->toBe($keys);
    }

    expect(static fn () => SupplierOrderCollaborationFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

it('uses the same {{placeholders}} in every language of the frontend dictionary', function (): void {
    foreach (SupplierOrderCollaborationFrontendTranslations::definitions() as $key => $tuple) {
        $reference = ocPlaceholders($tuple[1], '/\{\{[a-z_]+\}\}/');

        foreach ($tuple as $index => $text) {
            expect(ocPlaceholders($text, '/\{\{[a-z_]+\}\}/'))->toBe($reference, "{$key} [{$index}]");
        }
    }
});

it('has no frontend key that is also the parent of another key', function (): void {
    $keys = array_keys(SupplierOrderCollaborationFrontendTranslations::definitions());

    foreach ($keys as $key) {
        foreach ($keys as $other) {
            expect(str_starts_with($other, $key.'.'))->toBeFalse("{$key} is a leaf and a parent of {$other}");
        }
    }
});

it('has a frontend error text for every error code of the backend, with the same parameters', function (): void {
    $frontend = SupplierOrderCollaborationFrontendTranslations::all('en');

    foreach (require base_path('lang/en/supplier_orders.php') as $group => $entries) {
        if ($group !== 'errors') {
            continue;
        }

        foreach ($entries as $code => $text) {
            $key = 'SUPPLIER_ORDERS.ERROR.'.strtoupper($code);

            expect($frontend)->toHaveKey($key);

            $backendNames = array_map(static fn (string $placeholder): string => substr($placeholder, 1), ocPlaceholders($text, '/:[a-z_]+/'));
            $frontendNames = array_map(static fn (string $placeholder): string => trim($placeholder, '{}'), ocPlaceholders($frontend[$key], '/\{\{[a-z_]+\}\}/'));
            sort($backendNames);
            sort($frontendNames);

            expect($frontendNames)->toBe($backendNames, $key);
        }
    }
});

it('has a frontend validation text for every backend validation message', function (): void {
    $frontend = SupplierOrderCollaborationFrontendTranslations::all('en');

    $backend = require base_path('lang/en/supplier_orders.php');

    foreach (array_keys($backend['validation']) as $code) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.VALIDATION.'.strtoupper($code));
    }
});

it('has a label for every status, kind and unit type the API reports', function (): void {
    $frontend = SupplierOrderCollaborationFrontendTranslations::all('en');

    foreach (ProposalStatus::values() as $value) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.PROPOSAL.STATUS.'.$value);
    }

    foreach (AsnStatus::values() as $value) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.ASN.STATUS.'.$value);
    }

    foreach (LogisticUnitType::values() as $value) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.ASN.UNIT_TYPE_'.strtoupper($value));
    }

    foreach (OrderAttachmentKind::values() as $value) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.ATTACHMENT.KIND.'.strtoupper($value));
    }

    foreach (['SENT', 'CONFIRMED', 'PARTIALLY_RECEIVED', 'RECEIVED', 'CLOSED', 'CANCELLED'] as $status) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.ORDER_STATUS.'.$status);
    }

    foreach (['NOT_CONFIRMED', 'CONFIRMED', 'CHANGE_PENDING'] as $state) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.CONFIRMATION_STATE.'.$state);
    }
});

it('has the notification keys the database notifications refer to', function (): void {
    $frontend = SupplierOrderCollaborationFrontendTranslations::all('en');

    foreach (['PROPOSAL_SUBMITTED_TITLE', 'PROPOSAL_SUBMITTED_BODY', 'ASN_SUBMITTED_TITLE', 'ASN_SUBMITTED_BODY'] as $key) {
        expect($frontend)->toHaveKey('SUPPLIER_ORDERS.NOTIFICATION.'.$key);
    }
});

it('does not share a key with another frontend dictionary', function (): void {
    $own = array_keys(SupplierOrderCollaborationFrontendTranslations::definitions());

    foreach (['SupplierQualification', 'VendorRating', 'SelfBilling'] as $other) {
        $class = "Database\\Seeders\\Translations\\{$other}FrontendTranslations";

        if (! class_exists($class)) {
            continue;
        }

        expect(array_intersect($own, array_keys($class::definitions())))->toBe([], $other);
    }
});
