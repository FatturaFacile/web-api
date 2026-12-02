<?php

declare(strict_types=1);

use Database\Seeders\Translations\BankStatementImportCatalogTranslations;
use Modules\UniversalBankStatementImporter\Domain\Enums\AmountMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\BalanceStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\BatchStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\LineReconciliationStatus;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\PostingMode;
use Modules\UniversalBankStatementImporter\Domain\Enums\ProviderType;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;
use Modules\UniversalBankStatementImporter\Domain\Presets\PresetCatalog;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;

const BSI_LOCALES = ['it', 'en', 'de', 'fr'];

/**
 * @return array<string, array<string, string>>
 */
function bsiLang(string $locale): array
{
    return require dirname(__DIR__, 3).'/lang/'.$locale.'/bank_statement_import.php';
}

test('every enumeration value has a label in all four languages', function (): void {
    $groups = [
        'FILE_FORMAT' => FileFormat::values(), 'PROVIDER_TYPE' => ProviderType::values(), 'AMOUNT_MODE' => AmountMode::values(), 'MATCH_FIELD' => MatchField::values(),
        'ACTION_TYPE' => RuleActionType::values(), 'POSTING_MODE' => PostingMode::values(), 'RECON_STATUS' => LineReconciliationStatus::values(),
        'BATCH_STATUS' => BatchStatus::values(), 'BALANCE_STATUS' => BalanceStatus::values(), 'ENCODING' => ParserConfig::ENCODINGS,
        'FIELD' => ParserConfig::FIELDS, 'DIRECTION' => ['credit', 'debit', 'any'], 'FEE_MODE' => ['net_in_amount', 'gross_in_amount'],
        'NUMBER_FORMAT' => ['swiss', 'european', 'us', 'plain_comma', 'plain_dot'], 'DELIMITER' => ['auto', 'comma', 'semicolon', 'tab', 'pipe'], 'DATE_FORMAT' => ['auto', 'iso', 'excel_serial'],
    ];

    foreach (BSI_LOCALES as $locale) {
        $texts = BankStatementImportCatalogTranslations::all($locale);

        foreach ($groups as $group => $values) {
            foreach ($values as $value) {
                expect($texts)->toHaveKey("BANK_IMPORT.V.{$group}.{$value}");
                expect($texts["BANK_IMPORT.V.{$group}.{$value}"])->not->toBe('');
            }
        }
    }
});

test('every system preset and every default rule has its text in all four languages', function (): void {
    foreach (BSI_LOCALES as $locale) {
        $texts = BankStatementImportCatalogTranslations::all($locale);

        foreach (PresetCatalog::all() as $preset) {
            expect($texts)->toHaveKey("BANK_IMPORT.PRESET.{$preset['code']}.DESC");
        }

        foreach (PresetCatalog::rules() as $rule) {
            expect($texts)->toHaveKey($rule['name']);
        }
    }
});

test('the API message and error texts have the same keys in the four languages and the same placeholders', function (): void {
    $english = bsiLang('en');

    foreach (BSI_LOCALES as $locale) {
        $lang = bsiLang($locale);

        foreach (['messages', 'errors'] as $group) {
            expect(array_keys($lang[$group]))->toBe(array_keys($english[$group]));

            foreach ($lang[$group] as $code => $text) {
                preg_match_all('/:([a-z_]+)/', $text, $found);
                preg_match_all('/:([a-z_]+)/', $english[$group][$code], $expected);

                expect($found[1])->toEqualCanonicalizing($expected[1], "{$locale}.{$group}.{$code}");
            }
        }
    }
});

test('every error code the engine raises has an API text and a client text', function (): void {
    $codes = [];

    foreach (new RecursiveIteratorIterator(new RecursiveDirectoryIterator(dirname(__DIR__, 3).'/modules/102_UniversalBankStatementImporter/src', FilesystemIterator::SKIP_DOTS)) as $file) {
        if (! str_ends_with($file->getFilename(), '.php')) {
            continue;
        }

        preg_match_all("/new (?:StatementParseException|ImportRefusedException|InvalidRegexException)\('([a-z0-9_]+)'/", (string) file_get_contents($file->getPathname()), $found);
        $codes = [...$codes, ...$found[1]];
    }

    expect($codes)->not->toBeEmpty();

    foreach (BSI_LOCALES as $locale) {
        $texts = BankStatementImportCatalogTranslations::all($locale);

        foreach (array_unique($codes) as $code) {
            expect(bsiLang($locale)['errors'])->toHaveKey($code);
            expect($texts)->toHaveKey("BANK_IMPORT.ERR.{$code}");
        }
    }
});

test('the import warnings and the API messages are served to the client in every language', function (): void {
    $warnings = [
        'other_accounts_skipped', 'other_currencies_skipped', 'statement_gap', 'account_mismatch', 'currency_mismatch', 'balance_not_in_file', 'rule_error', 'handoff_failed',
        'tabular_optional_column_missing', 'bai2_missing_account_trailer', 'bai2_control_total_mismatch', 'bai2_record_count_mismatch', 'bai2_unclassified_type_code',
    ];

    foreach (BSI_LOCALES as $locale) {
        $texts = BankStatementImportCatalogTranslations::all($locale);

        foreach ($warnings as $code) {
            expect($texts)->toHaveKey("BANK_IMPORT.WARN.{$code}");
        }

        foreach (array_keys(bsiLang('en')['messages']) as $code) {
            expect($texts)->toHaveKey("BANK_IMPORT.MSG.{$code}");
        }
    }
});

test('the catalogue and the screen texts are registered in the frontend translation seeder', function (): void {
    $seeder = (string) file_get_contents(dirname(__DIR__, 3).'/database/seeders/FrontendTranslationSeeder.php');

    expect($seeder)->toContain('BankStatementImportCatalogTranslations::all($locale)')->toContain('BankStatementImportUiFrontendTranslations::all($locale)');
});

test('the validation attribute names exist in every language for the new request fields', function (): void {
    foreach (BSI_LOCALES as $locale) {
        $attributes = require dirname(__DIR__, 3).'/lang/'.$locale.'/validation_attributes.php';

        foreach (['parser_config', 'encoding', 'header_row_index', 'amount_mode', 'fee_mode', 'invert_sign', 'posting_mode', 'target_gl_account_id', 'match_field', 'extraction_group', 'file_format', 'samples'] as $field) {
            expect($attributes)->toHaveKey($field);
        }
    }
});
