<?php

declare(strict_types=1);

use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\FdrParser;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\RtParser;

function rtXml(): string
{
    return <<<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<pay_i:RT xmlns:pay_i="http://www.digitpa.gov.it/schemas/2011/Pagamenti/">
  <pay_i:dominio><pay_i:identificativoDominio>00000000019</pay_i:identificativoDominio></pay_i:dominio>
  <pay_i:identificativoUnivocoVersamento>000000000000123</pay_i:identificativoUnivocoVersamento>
  <pay_i:codiceContestoPagamento>CCP-77</pay_i:codiceContestoPagamento>
  <pay_i:istitutoAttestante>
    <pay_i:identificativoUnivocoAttestante><pay_i:codiceIdentificativoUnivoco>PSP01</pay_i:codiceIdentificativoUnivoco></pay_i:identificativoUnivocoAttestante>
    <pay_i:denominazioneAttestante>Banca Esempio</pay_i:denominazioneAttestante>
  </pay_i:istitutoAttestante>
  <pay_i:datiPagamento>
    <pay_i:importoTotalePagato>125.50</pay_i:importoTotalePagato>
    <pay_i:dataEsitoSingoloPagamento>2028-02-10</pay_i:dataEsitoSingoloPagamento>
  </pay_i:datiPagamento>
</pay_i:RT>
XML;
}

function fdrXml(): string
{
    return <<<'XML'
<?xml version="1.0" encoding="UTF-8"?>
<FlussoRiversamento xmlns="http://www.digitpa.gov.it/schemas/2011/Pagamenti/">
  <identificativoFlusso>2028-02-11PSP01-0001</identificativoFlusso>
  <dataOraFlusso>2028-02-11T03:00:00</dataOraFlusso>
  <identificativoUnivocoRegolamento>IUR-2028-0001</identificativoUnivocoRegolamento>
  <dataRegolamento>2028-02-12</dataRegolamento>
  <istitutoMittente>
    <identificativoUnivocoMittente><codiceIdentificativoUnivoco>PSP01</codiceIdentificativoUnivoco></identificativoUnivocoMittente>
    <denominazioneMittente>Banca Esempio</denominazioneMittente>
  </istitutoMittente>
  <numeroTotalePagamenti>2</numeroTotalePagamenti>
  <importoTotalePagamenti>175.50</importoTotalePagamenti>
  <datiSingoliPagamenti>
    <identificativoUnivocoVersamento>000000000000123</identificativoUnivocoVersamento>
    <identificativoUnivocoRiscossione>IUR-2028-0001</identificativoUnivocoRiscossione>
    <singoloImportoPagato>125.50</singoloImportoPagato>
    <codiceEsitoSingoloPagamento>0</codiceEsitoSingoloPagamento>
    <dataEsitoSingoloPagamento>2028-02-10</dataEsitoSingoloPagamento>
  </datiSingoliPagamenti>
  <datiSingoliPagamenti>
    <identificativoUnivocoVersamento>000000000000456</identificativoUnivocoVersamento>
    <identificativoUnivocoRiscossione>IUR-2028-0001</identificativoUnivocoRiscossione>
    <singoloImportoPagato>50.00</singoloImportoPagato>
    <codiceEsitoSingoloPagamento>9</codiceEsitoSingoloPagamento>
    <dataEsitoSingoloPagamento>2028-02-10</dataEsitoSingoloPagamento>
  </datiSingoliPagamenti>
</FlussoRiversamento>
XML;
}

it('reads a telematic receipt in XML, whatever the namespace prefix', function (): void {
    $rt = (new RtParser)->parse(rtXml(), 'xml');

    expect($rt['iuv'])->toBe('000000000000123')
        ->and($rt['ccp'])->toBe('CCP-77')
        ->and($rt['psp_id'])->toBe('PSP01')
        ->and($rt['psp_name'])->toBe('Banca Esempio')
        ->and($rt['paid_amount_cents'])->toBe(12550)
        ->and($rt['fee_cents'])->toBe(0)
        ->and($rt['payment_timestamp']->toDateString())->toBe('2028-02-10');
});

it('reads a telematic receipt in JSON with the amount in cents or in euros', function (): void {
    $cents = (new RtParser)->parse((string) json_encode(['iuv' => '1', 'ccp' => 'C', 'paid_amount_cents' => 990, 'fee_cents' => 150, 'payment_timestamp' => '2028-03-01T10:00:00+01:00']), 'json');
    $euros = (new RtParser)->parse((string) json_encode(['iuv' => '1', 'ccp' => 'C', 'paid_amount' => '9,90']), 'json');

    expect($cents['paid_amount_cents'])->toBe(990)->and($cents['fee_cents'])->toBe(150)
        ->and($euros['paid_amount_cents'])->toBe(990);
});

it('refuses a receipt without IUV, payment context or amount', function (array $payload): void {
    (new RtParser)->parse((string) json_encode($payload), 'json');
})->with([
    'no iuv' => [['ccp' => 'C', 'paid_amount_cents' => 100]],
    'no ccp' => [['iuv' => '1', 'paid_amount_cents' => 100]],
    'no amount' => [['iuv' => '1', 'ccp' => 'C']],
])->throws(HubException::class);

it('reads the header and the payment lines of a reporting flow in XML', function (): void {
    $flow = (new FdrParser)->parse(fdrXml(), 'xml');

    expect($flow['flow_id'])->toBe('2028-02-11PSP01-0001')
        ->and($flow['iur'])->toBe('IUR-2028-0001')
        ->and($flow['psp_name'])->toBe('Banca Esempio')
        ->and($flow['regulation_date']->toDateString())->toBe('2028-02-12')
        ->and($flow['total_payments_count'])->toBe(2)
        ->and($flow['total_amount_cents'])->toBe(17550)
        ->and($flow['items'])->toHaveCount(2)
        ->and($flow['items'][0]['paid_amount_cents'])->toBe(12550)
        ->and($flow['items'][0]['outcome_code'])->toBe('0')
        ->and($flow['items'][1]['outcome_code'])->toBe('9');
});

it('reads a reporting flow in JSON and computes the totals when they are missing', function (): void {
    $flow = (new FdrParser)->parse((string) json_encode([
        'flow_id' => 'F1', 'iur' => 'IUR-1', 'flow_date' => '2028-02-11',
        'items' => [
            ['iuv' => 'A', 'paid_amount_cents' => 1000, 'outcome_code' => '0'],
            ['iuv' => 'B', 'paid_amount_cents' => 500, 'outcome_code' => '9'],
        ],
    ]), 'json');

    expect($flow['total_payments_count'])->toBe(2)
        ->and($flow['total_amount_cents'])->toBe(1000)
        ->and($flow['items'][0]['iur'])->toBe('IUR-1');
});

it('refuses a flow without identifier or cumulative reference, and a line without IUV', function (array $payload): void {
    (new FdrParser)->parse((string) json_encode($payload), 'json');
})->with([
    'no flow id' => [['iur' => 'I']],
    'no iur' => [['flow_id' => 'F']],
    'line without iuv' => [['flow_id' => 'F', 'iur' => 'I', 'items' => [['paid_amount_cents' => 1]]]],
])->throws(HubException::class);

it('refuses documents that declare entities or are not well formed', function (string $payload): void {
    (new RtParser)->parse($payload, 'xml');
})->with([
    'doctype' => ['<?xml version="1.0"?><!DOCTYPE foo [<!ENTITY x SYSTEM "file:///etc/passwd">]><r><iuv>&x;</iuv></r>'],
    'broken' => ['<a><b></a>'],
    'empty' => ['   '],
])->throws(HubException::class);

it('refuses JSON that is not an object', function (): void {
    (new RtParser)->parse('"text"', 'json');
})->throws(HubException::class);
