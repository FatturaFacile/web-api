<?php

declare(strict_types=1);

use Database\Seeders\Translations\SiemAccessLogsFrontendTranslations;
use Modules\SiemAccessLogs\Domain\Enums\AccessAnomaly;
use Modules\SiemAccessLogs\Domain\Enums\AccessEventType;
use Modules\SiemAccessLogs\Domain\Enums\ClientPlatform;
use Modules\SiemAccessLogs\Domain\Enums\DataAccessAction;
use Modules\SiemAccessLogs\Domain\Enums\ErrorSeverity;
use Modules\SiemAccessLogs\Domain\Enums\ServiceComponent;

const SIEM_LOCALES = ['it', 'en', 'de', 'fr'];

/** `LoginSuccess` -> `LOGIN_SUCCESS`, the form of an enumeration value in the translation keys. */
function siemSnake(string $value): string
{
    return strtoupper((string) preg_replace('/([a-z0-9])([A-Z])/', '$1_$2', $value));
}

test('every enumeration value has a label in the four languages', function (): void {
    $enums = [
        'EVENT' => AccessEventType::class, 'PLATFORM' => ClientPlatform::class, 'ANOMALY' => AccessAnomaly::class, 'COMPONENT' => ServiceComponent::class,
        'SEVERITY' => ErrorSeverity::class, 'JOURNAL_ACTION' => DataAccessAction::class,
    ];

    foreach (SIEM_LOCALES as $locale) {
        $texts = SiemAccessLogsFrontendTranslations::all($locale);

        foreach ($enums as $group => $enum) {
            foreach ($enum::cases() as $case) {
                expect($texts)->toHaveKey("SIEM.{$group}.".siemSnake($case->value));
            }
        }

        foreach (['VALID', 'BROKEN', 'EMPTY'] as $status) {
            expect($texts)->toHaveKey("SIEM.CHAIN.{$status}");
        }

        foreach (['ACTIVE', 'REVOKED', 'EXPIRED', 'ALL'] as $status) {
            expect($texts)->toHaveKey("SIEM.STATUS.{$status}");
        }
    }
});

test('the four languages carry the same keys, the same placeholders and no empty text', function (): void {
    $reference = SiemAccessLogsFrontendTranslations::definitions();

    foreach ($reference as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        preg_match_all('/\{(\w+)\}/', $tuple[1], $english);

        foreach ($tuple as $index => $text) {
            expect(trim($text))->not->toBe('', "{$key} is empty in locale #{$index}");

            preg_match_all('/\{(\w+)\}/', $text, $found);
            $placeholders = $found[1];
            $expected = $english[1];
            sort($placeholders);
            sort($expected);

            expect($placeholders)->toBe($expected, "{$key} placeholders differ in locale #{$index}");
        }
    }

    foreach (SIEM_LOCALES as $locale) {
        expect(array_keys(SiemAccessLogsFrontendTranslations::all($locale)))->toBe(array_keys($reference));
    }
});

test('an unsupported language is refused', function (): void {
    expect(fn () => SiemAccessLogsFrontendTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the page titles, the menu entries and the legal names are all served by the API', function (): void {
    $texts = SiemAccessLogsFrontendTranslations::all('en');

    expect($texts)->toHaveKeys(['PAGE_TITLE.SIEM', 'PAGE_TITLE.SIEM_MY_SESSIONS', 'SIEM.NAV.CONSOLE', 'SIEM.NAV.MY_SESSIONS', 'SIEM.SESSIONS.REVOKE_ALL'])
        ->and(SiemAccessLogsFrontendTranslations::all('it')['SIEM.SESSIONS.REVOKE_ALL'])->toBe('Disconnetti tutti i dispositivi')
        ->and(SiemAccessLogsFrontendTranslations::all('it')['SIEM.COMPLIANCE.JURISDICTION_IT'])->toContain('Garante Privacy')
        ->and(SiemAccessLogsFrontendTranslations::all('de')['SIEM.COMPLIANCE.JURISDICTION_CH'])->toContain('EDÖB');
});

test('the backend dictionary has the same keys in the four languages', function (): void {
    $flatten = static function (array $lines, string $prefix = '') use (&$flatten): array {
        $keys = [];

        foreach ($lines as $key => $value) {
            is_array($value) ? $keys = [...$keys, ...$flatten($value, "{$prefix}{$key}.")] : $keys[] = "{$prefix}{$key}";
        }

        return $keys;
    };

    $reference = $flatten(require dirname(__DIR__, 3).'/lang/en/siem_access_logs.php');

    foreach (['it', 'de', 'fr'] as $locale) {
        expect($flatten(require dirname(__DIR__, 3)."/lang/{$locale}/siem_access_logs.php"))->toBe($reference);
    }
});
