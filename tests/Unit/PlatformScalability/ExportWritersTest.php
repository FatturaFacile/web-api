<?php

declare(strict_types=1);

use Modules\PlatformScalability\Support\Export\RowWriters;
use Modules\PlatformScalability\Support\Percentile;
use Modules\PlatformScalability\Support\ScalabilityException;

/**
 * Writes the rows with the writer of the format and returns what a client would receive.
 *
 * @param  list<array<string, scalar|null>>  $rows
 */
function psWritten(string $format, array $columns, array $rows): string
{
    $stream = fopen('php://memory', 'w+b');
    $writer = RowWriters::make($format);
    $writer->begin($stream, $columns);

    foreach ($rows as $row) {
        $writer->row($stream, $row);
    }

    $writer->end($stream);
    rewind($stream);
    $body = (string) stream_get_contents($stream);
    fclose($stream);

    return $body;
}

test('csv has a byte order mark, a header and quotes what needs quoting', function (): void {
    $csv = psWritten('csv', ['name', 'note'], [['name' => 'Rossi, Mario', 'note' => 'dice "ciao"'], ['name' => 'Bianchi', 'note' => null]]);

    expect($csv)->toStartWith("\xEF\xBB\xBFname,note\n")->toContain('"Rossi, Mario","dice ""ciao"""')->toContain("Bianchi,\n");
});

test('csv never lets a spreadsheet evaluate exported text as a formula', function (): void {
    $csv = psWritten('csv', ['v'], [['v' => '=HYPERLINK("http://evil")'], ['v' => '+39 333 1234567'], ['v' => '@SUM(A1)'], ['v' => '-5'], ['v' => 'safe']]);

    expect($csv)->toContain("'=HYPERLINK")->toContain("'+39 333 1234567")->toContain("'@SUM(A1)")->toContain("\n-5\n")->toContain("\nsafe\n");
});

test('json is one valid array, also when it is empty', function (): void {
    expect(json_decode(psWritten('json', ['a'], [['a' => 1], ['a' => 'due']]), true, 512, JSON_THROW_ON_ERROR))->toBe([['a' => 1], ['a' => 'due']])
        ->and(json_decode(psWritten('json', ['a'], []), true, 512, JSON_THROW_ON_ERROR))->toBe([]);
});

test('ndjson is one object per line and keeps unicode readable', function (): void {
    $body = psWritten('ndjson', ['a'], [['a' => 'città'], ['a' => 'Zürich']]);

    expect(explode("\n", trim($body)))->toBe(['{"a":"città"}', '{"a":"Zürich"}']);
});

test('xml escapes markup, drops illegal control characters and names every column', function (): void {
    $xml = simplexml_load_string(psWritten('xml', ['name', 'bad col'], [['name' => "A & <B>\x01", 'bad col' => null]]));

    expect((string) $xml->row[0]->name)->toBe('A & <B>')->and(isset($xml->row[0]->bad_col))->toBeTrue();
});

test('an unknown format is a 422 problem', function (): void {
    expect(fn () => RowWriters::make('pdf'))->toThrow(ScalabilityException::class);
    expect(ScalabilityException::unknownFormat('pdf')->status)->toBe(422);
});

test('the writers keep memory flat: ten thousand rows do not grow the heap with the row count', function (): void {
    $stream = fopen('php://temp/maxmemory:65536', 'w+b');
    $writer = RowWriters::make('csv');
    $writer->begin($stream, ['a', 'b']);

    $before = memory_get_usage();

    foreach (range(1, 10_000) as $i) {
        $writer->row($stream, ['a' => $i, 'b' => str_repeat('x', 100)]);
    }

    expect(memory_get_usage() - $before)->toBeLessThan(2 * 1024 * 1024);
    fclose($stream);
});

test('the nearest rank percentile', function (): void {
    $values = range(1, 100);

    expect(Percentile::of($values, 95))->toBe(95.0)
        ->and(Percentile::of($values, 50))->toBe(50.0)
        ->and(Percentile::of([7], 95))->toBe(7.0)
        ->and(Percentile::of([3.0, 1.0, 2.0], 100))->toBe(3.0)
        ->and(fn () => Percentile::of([], 95))->toThrow(InvalidArgumentException::class);
});
