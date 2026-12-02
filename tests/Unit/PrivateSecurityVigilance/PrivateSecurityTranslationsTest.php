<?php

declare(strict_types=1);

use Database\Seeders\Translations\PrivateSecurityVigilanceTranslations;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmOutcome;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlarmType;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertSeverity;
use Modules\PrivateSecurityVigilance\Domain\Enums\AlertType;
use Modules\PrivateSecurityVigilance\Domain\Enums\AvailabilityStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\BillingCycle;
use Modules\PrivateSecurityVigilance\Domain\Enums\ComplianceLevel;
use Modules\PrivateSecurityVigilance\Domain\Enums\ContractStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\JurisdictionProfile;
use Modules\PrivateSecurityVigilance\Domain\Enums\PatrolRecurrence;
use Modules\PrivateSecurityVigilance\Domain\Enums\QualificationType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ScanStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceCategory;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ShiftStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;

const PSV_LOCALES = ['it', 'en', 'de', 'fr'];

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        QualificationType::class, JurisdictionProfile::class, AvailabilityStatus::class, DocumentType::class, VerificationStatus::class, ServiceType::class, ShiftStatus::class,
        ScanStatus::class, PatrolRecurrence::class, AlarmType::class, AlarmOutcome::class, ServiceCategory::class, BillingCycle::class, ContractStatus::class, AlertType::class,
        AlertSeverity::class, ComplianceLevel::class,
    ];

    foreach (PSV_LOCALES as $locale) {
        $texts = PrivateSecurityVigilanceTranslations::all($locale);
        $groups = [];

        foreach (array_keys($texts) as $key) {
            if (preg_match('/^PRIVATE_SECURITY\.V\.([^.]+)\./', $key, $match) === 1) {
                $groups[$match[1]] = true;
            }
        }

        foreach ($enums as $enum) {
            $covered = false;

            foreach (array_keys($groups) as $group) {
                $missing = array_filter($enum::values(), static fn (string $value): bool => trim((string) ($texts["PRIVATE_SECURITY.V.{$group}.{$value}"] ?? '')) === '');

                if ($missing === []) {
                    $covered = true;
                    break;
                }
            }

            expect($covered)->toBeTrue("{$enum} has no complete label group in {$locale}");
        }
    }
});

test('the dictionaries have the same keys in all languages and their placeholders survive', function (): void {
    $reference = array_keys(PrivateSecurityVigilanceTranslations::all('it'));

    foreach (['en', 'de', 'fr'] as $locale) {
        expect(array_keys(PrivateSecurityVigilanceTranslations::all($locale)))->toBe($reference, $locale);
    }

    foreach (PrivateSecurityVigilanceTranslations::definitions() as $key => $tuple) {
        preg_match_all('/\{[a-zA-Z_]+\}/', $tuple[0], $expected);

        foreach ([1, 2, 3] as $index) {
            expect(trim($tuple[$index]))->not->toBe('', "{$key} is empty in language {$index}");
            preg_match_all('/\{[a-zA-Z_]+\}/', $tuple[$index], $actual);
            expect($actual[0])->toEqualCanonicalizing($expected[0], "{$key} placeholders");
        }
    }
});

test('the dictionary uses only its own namespaces', function (): void {
    foreach (array_keys(PrivateSecurityVigilanceTranslations::all('en')) as $key) {
        expect(preg_match('/^(PRIVATE_SECURITY\.|NAV\.PRIVATE_SECURITY|PAGE_TITLE\.PRIVATE_SECURITY)/', $key))->toBe(1, "Unexpected namespace of {$key}");
    }
});

test('the backend language files have the same codes and the same placeholders in all languages', function (): void {
    $reference = require lang_path('it/private_security_vigilance.php');

    foreach (['en', 'de', 'fr'] as $locale) {
        $lang = require lang_path($locale.'/private_security_vigilance.php');

        foreach (array_keys($reference) as $group) {
            expect(array_keys($lang[$group]))->toBe(array_keys($reference[$group]), "{$locale} {$group}");

            foreach ($reference[$group] as $code => $text) {
                preg_match_all('/:[a-z_]+/', (string) $text, $expected);
                preg_match_all('/:[a-z_]+/', (string) $lang[$group][$code], $actual);
                expect($actual[0])->toEqualCanonicalizing($expected[0], "{$locale} {$group}.{$code} placeholders");
            }
        }
    }
});

test('the legal acronyms stay untranslated', function (): void {
    foreach (PSV_LOCALES as $locale) {
        $texts = PrivateSecurityVigilanceTranslations::all($locale);
        $armed = (string) ($texts['PRIVATE_SECURITY.V.qualification.armed_gpg'] ?? '');

        expect($armed)->toContain('GPG');
    }
});
