<?php

declare(strict_types=1);

use Modules\Fleet\Exceptions\FleetCsvException;
use Modules\Fleet\Services\Import\FleetCsvParser;

it('reads numbers written in the Italian, Swiss, German and English style', function (string $text, ?string $expected): void {
    expect(FleetCsvParser::decimal($text))->toBe($expected);
})->with([
    ['1.234,56', '1234.56'],
    ['1,234.56', '1234.56'],
    ['45.123', '45.123'],
    ['45,12', '45.12'],
    ['1.234.567', '1234567'],
    ["1'234.50", '1234.50'],
    ['-12,5', '-12.5'],
    ['€ 50,00', '50.00'],
    ['CHF 80.40', '80.40'],
    ['abc', null],
    ['', null],
]);

it('reads the dates of the card statements', function (string $text, ?string $expected): void {
    expect(FleetCsvParser::date($text)?->format('Y-m-d H:i'))->toBe($expected);
})->with([
    ['15/03/2027 08:30:00', '2027-03-15 08:30'],
    ['15.03.2027', '2027-03-15 00:00'],
    ['2027-03-15', '2027-03-15 00:00'],
    ['2027-03-15T10:05:00', '2027-03-15 10:05'],
    ['31/02/2027', null],
    ['not a date', null],
]);

it('recognizes the fuel of a product text', function (string $product, ?string $expected): void {
    expect(FleetCsvParser::fuelType($product))->toBe($expected);
})->with([
    ['GASOLIO AUTOTRAZIONE', 'diesel'],
    ['Diesel Premium', 'diesel'],
    ['BENZINA SUPER 95', 'petrol'],
    ['Eurosuper 95', 'petrol'],
    ['GPL', 'lpg'],
    ['Metano', 'cng'],
    ['Ricarica elettrica 22 kW', 'electricity_kwh'],
    ['Lavaggio auto', null],
]);

it('finds the columns by the names of the providers and detects the delimiter', function (): void {
    $csv = "Data;Targa;Prodotto;Litri;Importo;Km;Numero transazione;Località\n15/03/2027;ab123cd;Gasolio;45,5;80,00;12500;T-1;Milano\n16/03/2027;AB123CD;Benzina;30,0;60,00;12900;T-2;Como\n";
    $parsed = (new FleetCsvParser)->parse($csv);

    expect($parsed->delimiter)->toBe(';')
        ->and($parsed->provider)->toBe('generic')
        ->and($parsed->rows)->toHaveCount(2)
        ->and($parsed->columns)->toMatchArray(['date' => 'Data', 'plate' => 'Targa', 'product' => 'Prodotto', 'quantity' => 'Litri', 'gross' => 'Importo', 'odometer' => 'Km', 'reference' => 'Numero transazione', 'station' => 'Località'])
        ->and($parsed->rows[0]['values']['plate'])->toBe('ab123cd')
        ->and($parsed->rows[0]['line'])->toBe(2);
});

it('detects a Telepass file and accepts a mapping by header name or position', function (): void {
    $csv = "Data uscita,Targa,Casello uscita,Importo totale,Codice\n15/03/2027,AB123CD,Milano Nord,12.50,X1\n";
    $parsed = (new FleetCsvParser)->parse($csv, 'auto', ['reference' => 'Codice']);
    $byIndex = (new FleetCsvParser)->parse("a,b,c,d\n15/03/2027,AB123CD,Milano,9.90\n", 'telepass', ['date' => 0, 'plate' => 1, 'station' => 2, 'gross' => 3]);

    expect($parsed->provider)->toBe('telepass')
        ->and($parsed->rows[0]['values']['reference'])->toBe('X1')
        ->and($byIndex->rows[0]['values']['gross'])->toBe('9.90');
});

it('refuses files it cannot read as a whole', function (string $content, string $provider, array $mapping): void {
    expect(fn () => (new FleetCsvParser)->parse($content, $provider, $mapping))->toThrow(FleetCsvException::class);
})->with([
    'empty' => ['', 'auto', []],
    'header only' => ["Data;Targa;Importo\n", 'auto', []],
    'no plate column' => ["Data;Importo\n15/03/2027;10\n", 'auto', []],
    'no amount column' => ["Data;Targa\n15/03/2027;AB123CD\n", 'auto', []],
    'unknown provider' => ["Data;Targa;Importo\n15/03/2027;AB123CD;10\n", 'shell', []],
    'mapped column missing' => ["Data;Targa;Importo\n15/03/2027;AB123CD;10\n", 'auto', ['gross' => 'Totale lordo']],
]);

it('reads ISO-8859-1 files', function (): void {
    $csv = mb_convert_encoding("Data;Targa;Importo;Località\n15/03/2027;AB123CD;10,00;Forlì\n", 'ISO-8859-1', 'UTF-8');
    $parsed = (new FleetCsvParser)->parse($csv);

    expect($parsed->rows[0]['values']['station'])->toBe('Forlì');
});
