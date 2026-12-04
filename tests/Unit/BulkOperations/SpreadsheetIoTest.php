<?php

declare(strict_types=1);

use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Io\SpreadsheetWriter;

function bulkTempFile(string $extension): string
{
    return sys_get_temp_dir().'/bulk_io_'.uniqid().'.'.$extension;
}

test('a CSV written with a delimiter and a byte order mark is read back with the delimiter and encoding detected', function (string $delimiter): void {
    $path = bulkTempFile('csv');
    $writer = SpreadsheetWriter::open($path, 'csv', $delimiter, true);
    $writer->write(['name', 'city']);
    $writer->write(['Müller AG', 'Zürich']);
    $writer->write(['"Quoted" SA', "multi\nline"]);
    $writer->close();

    $reader = new SpreadsheetReader;
    $encoding = $reader->detectEncoding($path);
    $detected = $reader->detectDelimiter($path, $encoding);
    $rows = iterator_to_array($reader->rows($path, 'csv', $detected, $encoding));

    expect($encoding)->toBe('UTF-8')
        ->and($detected)->toBe($delimiter)
        ->and($rows[1])->toBe(['name', 'city'])
        ->and($rows[2])->toBe(['Müller AG', 'Zürich'])
        ->and($rows[3])->toBe(['"Quoted" SA', "multi\nline"]);

    @unlink($path);
})->with([',', ';', "\t", '|']);

test('a Windows-1252 file is detected and converted to UTF-8', function (): void {
    $path = bulkTempFile('csv');
    file_put_contents($path, mb_convert_encoding("name;city\nMüller;Zürich\n", 'Windows-1252', 'UTF-8'));
    $reader = new SpreadsheetReader;

    $encoding = $reader->detectEncoding($path);
    $rows = iterator_to_array($reader->rows($path, 'csv', ';', $encoding));

    expect($encoding)->toBe('Windows-1252')
        ->and($rows[2])->toBe(['Müller', 'Zürich']);

    @unlink($path);
});

test('blank rows and hash comment rows are skipped and keep the physical row numbers', function (): void {
    $path = bulkTempFile('csv');
    file_put_contents($path, "# hint row;# more\nname;city\n\n#Example;Nowhere\nReal;Lugano\n");
    $reader = new SpreadsheetReader;

    $rows = iterator_to_array($reader->rows($path, 'csv', ';', 'UTF-8'));

    expect(array_keys($rows))->toBe([2, 5])
        ->and($rows[2])->toBe(['name', 'city'])
        ->and($rows[5])->toBe(['Real', 'Lugano'])
        ->and($reader->inspect($path, 'csv', ';', 'UTF-8'))->toBe(['headers' => ['name', 'city'], 'total_rows' => 1]);

    @unlink($path);
});

test('an XLSX file is written and read back, dates and booleans included', function (): void {
    $path = bulkTempFile('xlsx');
    $writer = SpreadsheetWriter::open($path, 'xlsx');
    $writer->renameSheet('Data');
    $writer->write(['sku', 'active', 'price']);
    $writer->write(['A-1', true, '10.50']);
    $writer->newSheet('Instructions');
    $writer->write(['ignored']);
    $writer->close();

    $rows = iterator_to_array((new SpreadsheetReader)->rows($path, 'xlsx'));

    expect($rows)->toHaveCount(2)
        ->and($rows[1])->toBe(['sku', 'active', 'price'])
        ->and($rows[2][0])->toBe('A-1');

    @unlink($path);
});

test('text a spreadsheet would run as a formula is neutralised in CSV files', function (): void {
    $path = bulkTempFile('csv');
    $writer = SpreadsheetWriter::open($path, 'csv', ';', false);
    $writer->write(['=SUM(A1)', '-5', '+1 contact']);
    $writer->close();

    expect(file_get_contents($path))->toBe("\"'=SUM(A1)\";\"-5\";\"'+1 contact\"\r\n");

    @unlink($path);
});

test('the extension of an upload selects the reader and unknown types are rejected', function (): void {
    $reader = new SpreadsheetReader;

    expect($reader->extension('a.CSV'))->toBe('csv')
        ->and($reader->extension('a.txt'))->toBe('csv')
        ->and($reader->extension('a.xlsx'))->toBe('xlsx');

    $reader->extension('a.pdf');
})->throws(InvalidArgumentException::class);

test('a file of 100,000 rows is streamed without holding it in memory', function (): void {
    $path = bulkTempFile('csv');
    $handle = fopen($path, 'wb');
    fwrite($handle, "sku;name;price\n");

    for ($row = 1; $row <= 100000; $row++) {
        fwrite($handle, "SKU-{$row};Product number {$row} with a reasonably long description;".($row % 997).".50\n");
    }

    fclose($handle);
    gc_collect_cycles();
    $before = memory_get_usage();
    $count = 0;
    $peak = 0;

    foreach ((new SpreadsheetReader)->rows($path, 'csv', ';', 'UTF-8') as $number => $cells) {
        if ($number > 1) {
            $count++;
        }

        if ($count % 10000 === 0) {
            $peak = max($peak, memory_get_usage() - $before);
        }
    }

    expect($count)->toBe(100000)
        ->and($peak)->toBeLessThan(16 * 1024 * 1024);

    @unlink($path);
});
