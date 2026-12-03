<?php

declare(strict_types=1);

use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Parsers\TabularGridReader;
use Modules\UniversalBankStatementImporter\Domain\Parsers\TabularStatementParser;
use Modules\UniversalBankStatementImporter\Domain\Presets\PresetCatalog;
use Modules\UniversalBankStatementImporter\Domain\Support\DateParser;
use Modules\UniversalBankStatementImporter\Domain\Support\SafeRegex;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserContext;

test('the catalogue holds the ten required card, acquirer and fintech presets with unique codes', function (): void {
    $codes = array_column(PresetCatalog::all(), 'code');

    expect($codes)->toContain('VISECA', 'CORNERCARD', 'SWISSCARD', 'TWINT_ACQUIRING', 'NEXI', 'AMERICAN_EXPRESS', 'PAYPAL', 'STRIPE', 'WISE_BUSINESS', 'REVOLUT_BUSINESS')
        ->and($codes)->toBe(array_values(array_unique($codes)));
});

test('every preset names rules that exist, and every default rule has a valid pattern', function (): void {
    $rules = PresetCatalog::rules();

    foreach (PresetCatalog::all() as $preset) {
        foreach ($preset['rules'] as $key) {
            expect($rules)->toHaveKey($key);
        }
    }

    foreach ($rules as $key => $rule) {
        expect(SafeRegex::isValid($rule['pattern']))->toBeTrue("pattern of {$key}")
            ->and($rule['name'])->toStartWith('BANK_IMPORT.RULE.');
    }

    // The FX rule needs a ledger account the engine cannot know: it ships inactive.
    expect($rules['fx_difference']['is_active'])->toBeFalse()->and($rules['bank_fees']['is_active'])->toBeTrue();
});

test('every preset configuration is a complete reader configuration', function (): void {
    foreach (PresetCatalog::all() as $preset) {
        $config = ParserConfig::fromArray($preset['parser_config']);

        expect($config->toArray())->toMatchArray(['amount_mode' => $preset['parser_config']['amount_mode'], 'date_format' => $preset['parser_config']['date_format']]);

        if ($preset['file_format']->isTabular()) {
            expect($config->columnMappings)->toHaveKey('booking_date');
        } else {
            expect($preset['file_format'])->toBe(FileFormat::MT940)->and($config->columnMappings)->toBe([]);
        }
    }
});

test('a file written with the first header names of a CSV preset is read by that preset', function (): void {
    foreach (PresetCatalog::all() as $preset) {
        if (! $preset['file_format']->isTabular()) {
            continue;
        }

        $config = ParserConfig::fromArray($preset['parser_config']);
        $phpFormat = $config->dateFormat === 'auto' ? 'Y-m-d' : DateParser::toPhpFormat($config->dateFormat);
        $decimal = $config->decimalSeparator ?? '.';
        $cells = [];

        foreach ($config->columnMappings as $field => $header) {
            $title = trim(explode('|', (string) $header)[0]);
            $cells[$title] ??= match (true) {
                in_array($field, ['booking_date', 'value_date'], true) => (new DateTimeImmutable('2026-01-15'))->format($phpFormat),
                in_array($field, ['amount', 'debit_amount', 'original_amount'], true) => '1250'.$decimal.'50',
                $field === 'credit_amount' => '',
                $field === 'fee_amount' => '1'.$decimal.'50',
                $field === 'exchange_rate' => '1.081',
                in_array($field, ['currency', 'original_currency'], true) => 'EUR',
                default => 'Text '.$field,
            };
        }

        $csv = implode($config->delimiter, array_keys($cells))."\n".implode($config->delimiter, array_values($cells))."\n";
        [$statement] = (new TabularStatementParser(new TabularGridReader))->parse($csv, new ParserContext($config, 'EUR', null));

        expect($statement->lines)->toHaveCount(1, $preset['code'])
            ->and($statement->lines[0]->errors)->toBe([], $preset['code'])
            ->and($statement->lines[0]->bookingDate)->toBe('2026-01-15', $preset['code'])
            ->and(bccomp($statement->lines[0]->amount, '0', 4))->not->toBe(0, $preset['code']);
    }
});

test('the merchant and fintech presets keep the provider fee apart from the booked amount', function (): void {
    $byCode = array_column(PresetCatalog::all(), null, 'code');

    expect($byCode['TWINT_ACQUIRING']['parser_config']['column_mappings'])->toHaveKeys(['amount', 'fee_amount'])
        ->and($byCode['PAYPAL']['parser_config']['column_mappings'])->toHaveKeys(['amount', 'fee_amount'])
        ->and($byCode['STRIPE']['parser_config']['column_mappings'])->toHaveKeys(['amount', 'fee_amount'])
        ->and($byCode['WISE_BUSINESS']['parser_config']['column_mappings'])->toHaveKeys(['amount', 'fee_amount', 'exchange_rate'])
        ->and($byCode['REVOLUT_BUSINESS']['parser_config']['fee_mode'])->toBe('gross_in_amount')
        ->and($byCode['SWISSCARD']['parser_config']['amount_mode'])->toBe('separate_debit_credit')
        ->and($byCode['VISECA']['parser_config']['invert_sign'])->toBeTrue();
});
