<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Application\Services\PackageParser;
use Modules\GroupConsolidation\Domain\Enums\PackageSource;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;

test('a semicolon separated file with Swiss number formats is read', function (): void {
    $csv = "account_code;account_name;nature;debit;credit;opening_balance;counterparty;ic_tag\n"
        ."1000;Cash;asset;1'234,50;0;1000;;\n"
        ."2010;IC payable;liability;0;1.000,00;;HOLD;ic_payable\n";

    $rows = (new PackageParser)->parse($csv, PackageSource::Csv);

    expect($rows)->toHaveCount(2)
        ->and($rows[0]['debit'])->toBe('1234.5000')
        ->and($rows[0]['opening_balance'])->toBe('1000.0000')
        ->and($rows[0]['counterparty'])->toBeNull()
        ->and($rows[1]['credit'])->toBe('1000.0000')
        ->and($rows[1]['counterparty'])->toBe('HOLD')
        ->and($rows[1]['ic_tag'])->toBe('ic_payable')
        ->and($rows[1]['nature'])->toBe('liability');
});

test('a balance column replaces debit and credit', function (): void {
    $rows = (new PackageParser)->parse("Account Code,Balance\n1000,125.5\n3000,-125.5\n", PackageSource::Csv);

    expect($rows[0]['debit'])->toBe('125.5000')
        ->and($rows[0]['credit'])->toBe('0.0000')
        ->and($rows[1]['debit'])->toBe('0.0000')
        ->and($rows[1]['credit'])->toBe('125.5000')
        ->and($rows[1]['account_name'])->toBe('3000');
});

test('a JSON package is read from a lines key or a plain list', function (): void {
    $parser = new PackageParser;

    $keyed = $parser->parse((string) json_encode(['lines' => [['account_code' => '1000', 'debit' => 10, 'credit' => 0, 'nature' => 'asset']]]), PackageSource::Json);
    $plain = $parser->parse((string) json_encode([['account_code' => '3000', 'credit' => '10.00']]), PackageSource::Json);

    expect($keyed[0]['debit'])->toBe('10.0000')
        ->and($keyed[0]['nature'])->toBe('asset')
        ->and($plain[0]['credit'])->toBe('10.0000');
});

test('an Excel workbook is read from its first sheet', function (): void {
    $path = tempnam(sys_get_temp_dir(), 'pkg');
    $writer = new Writer;
    $writer->openToFile($path);
    $writer->addRow(Row::fromValues(['account_code', 'account_name', 'debit', 'credit']));
    $writer->addRow(Row::fromValues(['1000', 'Cash', 500.25, 0]));
    $writer->addRow(Row::fromValues(['3000', 'Capital', 0, 500.25]));
    $writer->close();
    $content = (string) file_get_contents($path);
    unlink($path);

    $parser = new PackageParser;
    $source = $parser->sourceOf('package.xlsx', $content);
    $rows = $parser->parse($content, $source);

    expect($source)->toBe(PackageSource::Xlsx)
        ->and($rows)->toHaveCount(2)
        ->and($rows[0]['debit'])->toBe('500.2500')
        ->and($rows[1]['credit'])->toBe('500.2500')
        ->and($rows[1]['account_name'])->toBe('Capital');
});

test('the source of a file follows its content and extension', function (): void {
    $parser = new PackageParser;

    expect($parser->sourceOf('a.json', '{"lines": []}'))->toBe(PackageSource::Json)
        ->and($parser->sourceOf('a.txt', '[]'))->toBe(PackageSource::Json)
        ->and($parser->sourceOf('a.csv', "account_code;debit\n"))->toBe(PackageSource::Csv);
});

test('a file without the account code column, an empty file and a bad amount are refused', function (): void {
    $parser = new PackageParser;
    $code = static function (Closure $closure): ?string {
        try {
            $closure();
        } catch (GroupConsolidationException $exception) {
            return $exception->errorCode();
        }

        return null;
    };

    expect($code(fn () => $parser->parse("code;debit\n1;1\n", PackageSource::Csv)))->toBe('package_header_missing')
        ->and($code(fn () => $parser->parse("account_code;debit\n", PackageSource::Csv)))->toBe('package_empty')
        ->and($code(fn () => $parser->parse("account_code;debit\n1000;abc\n", PackageSource::Csv)))->toBe('package_number_invalid')
        ->and($code(fn () => $parser->parse('not json', PackageSource::Json)))->toBe('package_json_invalid')
        ->and($code(fn () => $parser->parse("account_code;debit\n;5\n", PackageSource::Csv)))->toBe('package_row_invalid');
});
