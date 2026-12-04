<?php

declare(strict_types=1);

use Database\Seeders\Translations\FiscalPrintersUiFrontendTranslations;
use Modules\FiscalPrinters\Domain\Enums\ClosureTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Enums\TerminalTransactionStatus;

const FP_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return array<string, mixed>
 */
function fpLang(string $locale): array
{
    return require base_path('lang/'.$locale.'/fiscal_printers.php');
}

/**
 * @param  array<string, mixed>  $array
 * @return list<string>
 */
function fpLangKeys(array $array, string $prefix = ''): array
{
    $keys = [];

    foreach ($array as $key => $value) {
        is_array($value) ? array_push($keys, ...fpLangKeys($value, $prefix.$key.'.')) : $keys[] = $prefix.$key;
    }

    sort($keys);

    return $keys;
}

test('the API messages exist in the four languages with the same keys and placeholders', function (): void {
    $reference = fpLang('en');
    $keys = fpLangKeys($reference);

    foreach (FP_LOCALES as $locale) {
        $texts = fpLang($locale);

        expect(fpLangKeys($texts))->toBe($keys);

        foreach (['messages', 'errors', 'ledger', 'receipt'] as $group) {
            foreach ($reference[$group] as $key => $english) {
                preg_match_all('/:[a-z_]+/', $english, $expected);
                preg_match_all('/:[a-z_]+/', $texts[$group][$key], $actual);

                expect(trim($texts[$group][$key]))->not->toBe('')->and($actual[0])->toEqualCanonicalizing($expected[0], $locale.' '.$group.'.'.$key);
            }
        }
    }
});

test('every rule error raised by the domain has a message', function (): void {
    $used = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/120_FiscalPrinters/src'))) as $file) {
        if ($file->isFile() && $file->getExtension() === 'php') {
            preg_match_all("/FiscalComplianceException::invalid\\(\\s*'[^']+',\\s*(?:\\\$[a-z]+ === '' \\? )?'([a-z_]+)'/", (string) file_get_contents($file->getPathname()), $matches);
            array_push($used, ...$matches[1]);
        }
    }

    $errors = array_keys(fpLang('en')['errors']);

    expect(array_values(array_unique($used)))->not->toBeEmpty()->and(array_diff($used, $errors))->toBe([]);
});

test('every enumeration value has a label in the four languages of the interface', function (): void {
    $enums = [DriverProtocol::values(), DeviceStatus::values(), ReceiptDocumentType::values(), ClosureTransmissionStatus::values(), TerminalProvider::values(),
        array_map(static fn (EmissionTransmissionStatus $case): string => $case->value, EmissionTransmissionStatus::cases()),
        array_map(static fn (TerminalTransactionStatus $case): string => $case->value, TerminalTransactionStatus::cases())];

    foreach (FP_LOCALES as $locale) {
        $texts = FiscalPrintersUiFrontendTranslations::all($locale);

        foreach ($enums as $values) {
            foreach ($values as $value) {
                expect(trim($texts['FISCAL_PRINTERS.V.'.$value] ?? ''))->not->toBe('', $locale.' '.$value);
            }
        }
    }
});

test('the interface dictionary has every key in the four languages', function (): void {
    $definitions = FiscalPrintersUiFrontendTranslations::definitions();

    expect($definitions)->not->toBeEmpty();

    foreach ($definitions as $key => $tuple) {
        expect($tuple)->toHaveCount(4);

        foreach ($tuple as $text) {
            expect(trim($text))->not->toBe('', $key);
        }
    }

    foreach (FP_LOCALES as $locale) {
        expect(array_keys(FiscalPrintersUiFrontendTranslations::all($locale)))->toBe(array_keys($definitions));
    }
});
