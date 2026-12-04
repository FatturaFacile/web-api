<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\Services\IpaRegistryFileParser;

it('reads a tab separated file with the column names of the IPA open data', function (): void {
    $rows = (new IpaRegistryFileParser)->parse([
        "Cod_uni_ou\tDes_ou\tcod_amm\tDes_amm\tCf\tComune\tProvincia\tMail1",
        "UFABCD\tServizio fatturazione\tc_h501\tComune di Roma\t02438750586\tRoma\trm\tfatture@pec.comune.roma.it",
    ]);

    expect($rows)->toBe([[
        'office_code' => 'UFABCD',
        'office_name' => 'Servizio fatturazione',
        'administration_code' => 'c_h501',
        'administration_name' => 'Comune di Roma',
        'fiscal_code' => '02438750586',
        'city' => 'Roma',
        'province' => 'RM',
        'pec' => 'fatture@pec.comune.roma.it',
        'status' => 'active',
        'e_invoicing_active' => true,
        'split_payment_applicable' => null,
        'is_healthcare' => false,
    ]]);
});

it('reads semicolon and comma separated files the same way', function (string $delimiter): void {
    $line = static fn (array $cells): string => implode($delimiter, $cells);
    $rows = (new IpaRegistryFileParser)->parse([
        $line(['Codice Univoco Ufficio', 'Denominazione Ufficio', 'Codice Fiscale']),
        $line(['UF0001', 'Ufficio uno', 'rssmra85t10a562s']),
        $line(['UF0002', 'Ufficio due', '']),
    ]);

    expect($rows)->toHaveCount(2)
        ->and($rows[0]['office_code'])->toBe('UF0001')
        ->and($rows[0]['office_name'])->toBe('Ufficio uno')
        ->and($rows[0]['fiscal_code'])->toBe('RSSMRA85T10A562S')
        ->and($rows[1]['office_code'])->toBe('UF0002')
        ->and($rows[1]['fiscal_code'])->toBeNull();
})->with([
    'semicolon' => [';'],
    'comma' => [','],
    'tab' => ["\t"],
]);

it('recognises the columns whatever their case, spacing or underscores', function (): void {
    $rows = (new IpaRegistryFileParser)->parse([
        'COD UNI OU;DES_OU;Cod-Amm;DES AMM;Servizio Attivo;Scissione Pagamenti;Sanitario',
        'ufabcd;Ufficio;AMM1;ASL Roma;SI;no;sì',
    ]);

    expect($rows[0])->toMatchArray([
        'office_code' => 'UFABCD',
        'office_name' => 'Ufficio',
        'administration_code' => 'AMM1',
        'administration_name' => 'ASL Roma',
        'e_invoicing_active' => true,
        'split_payment_applicable' => false,
        'is_healthcare' => true,
    ]);
});

it('reads the office code under the names the IPA exports have used', function (string $column): void {
    $rows = (new IpaRegistryFileParser)->parse(["{$column};Des_ou", 'UF0001;Ufficio']);

    expect($rows)->toHaveCount(1)->and($rows[0]['office_code'])->toBe('UF0001');
})->with(['Cod_uni_ou', 'Codice_uni_uo', 'Codice_uni_ou', 'Codice Univoco Ufficio', 'Codice_ufficio']);

it('marks an office with a termination date as inactive', function (): void {
    $rows = (new IpaRegistryFileParser)->parse([
        "Cod_uni_ou\tDt_cessazione",
        "UF0001\t2024-12-31",
        "UF0002\t",
    ]);

    expect($rows[0]['status'])->toBe('inactive')->and($rows[1]['status'])->toBe('active');
});

it('reads the e-invoicing service flag', function (string $flag, bool $active): void {
    $rows = (new IpaRegistryFileParser)->parse(['Cod_uni_ou;Servizio_attivo', "UF0001;{$flag}"]);

    expect($rows[0]['e_invoicing_active'])->toBe($active);
})->with([
    'no' => ['No', false],
    'n' => ['N', false],
    'zero' => ['0', false],
    'false' => ['false', false],
    'yes' => ['Si', true],
    'one' => ['1', true],
]);

it('skips a row whose office code is not a valid six character code', function (): void {
    $rows = (new IpaRegistryFileParser)->parse([
        'Cod_uni_ou;Des_ou',
        'UF0001;valid',
        'TOOLONG1;seven chars',
        'UF-001;hyphen',
        ';empty',
        'UF0002;valid too',
    ]);

    expect(array_column($rows, 'office_code'))->toBe(['UF0001', 'UF0002']);
});

it('keeps the last row of an office that appears twice', function (): void {
    $rows = (new IpaRegistryFileParser)->parse(['Cod_uni_ou;Des_ou', 'UF0001;first', 'UF0001;second']);

    expect($rows)->toHaveCount(1)->and($rows[0]['office_name'])->toBe('second');
});

it('returns nothing for a file without the office code column or without rows', function (): void {
    $parser = new IpaRegistryFileParser;

    expect($parser->parse(['Des_ou;Cod_amm', 'Ufficio;AMM1']))->toBe([])
        ->and($parser->parse([]))->toBe([])
        ->and($parser->parse(['', '  ']))->toBe([])
        ->and($parser->parse(['Cod_uni_ou;Des_ou']))->toBe([]);
});

it('ignores blank lines, the byte order mark and line endings', function (): void {
    $rows = (new IpaRegistryFileParser)->parse([
        "\xEF\xBB\xBFCod_uni_ou;Des_ou\r\n",
        "\r\n",
        "UF0001;Ufficio\r\n",
    ]);

    expect($rows)->toHaveCount(1)->and($rows[0]['office_name'])->toBe('Ufficio');
});

it('reads a quoted value that contains the delimiter', function (): void {
    $rows = (new IpaRegistryFileParser)->parse(['Cod_uni_ou;Des_ou', 'UF0001;"Ufficio; fatture"']);

    expect($rows[0]['office_name'])->toBe('Ufficio; fatture');
});
