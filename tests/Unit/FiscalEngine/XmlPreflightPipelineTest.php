<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\FiscalEngine\Exceptions\FiscalEngineException;
use Modules\FiscalEngine\Xml\Validators\PagoPaReceiptValidator;
use Modules\FiscalEngine\Xml\Validators\PagoPaReportingFlowValidator;
use Modules\FiscalEngine\Xml\Validators\XbrlInstanceValidator;
use Modules\FiscalEngine\Xml\XmlPreflightException;
use Modules\FiscalEngine\Xml\XmlPreflightPipeline;
use Modules\FiscalEngine\Xml\XmlSchemaValidatorRegistry;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\FdrParser;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\RtParser;

uses(RefreshDatabase::class);

function fiscalRtXml(array $override = []): string
{
    $values = $override + ['iuv' => '01234567890123456', 'ccp' => 'CCP-0001', 'amount' => '122.00'];
    $iuv = $values['iuv'] === null ? '' : "<identificativoUnivocoVersamento>{$values['iuv']}</identificativoUnivocoVersamento>";

    return <<<XML
<?xml version="1.0" encoding="UTF-8"?>
<ns2:RT xmlns:ns2="http://www.digitpa.gov.it/schemas/2011/Pagamenti/">
  <datiPagamento>
    {$iuv}
    <codiceContestoPagamento>{$values['ccp']}</codiceContestoPagamento>
    <importoTotalePagato>{$values['amount']}</importoTotalePagato>
    <dataOraMessaggioRicevuta>2026-03-05T10:15:00</dataOraMessaggioRicevuta>
  </datiPagamento>
  <istitutoAttestante><denominazioneAttestante>Banca Esempio</denominazioneAttestante></istitutoAttestante>
</ns2:RT>
XML;
}

function fiscalFdrXml(string $outcome = '0', string $iuv = '01234567890123456'): string
{
    return <<<XML
<?xml version="1.0" encoding="UTF-8"?>
<FlussoRiversamento xmlns="http://www.digitpa.gov.it/schemas/2011/Pagamenti/">
  <identificativoFlusso>2026-03-05PSPEXAMPLE-0001</identificativoFlusso>
  <dataOraFlusso>2026-03-05T06:00:00</dataOraFlusso>
  <identificativoUnivocoRegolamento>IUR-9001</identificativoUnivocoRegolamento>
  <dataRegolamento>2026-03-06</dataRegolamento>
  <numeroTotalePagamenti>1</numeroTotalePagamenti>
  <importoTotalePagamenti>122.00</importoTotalePagamenti>
  <datiSingoliPagamenti>
    <identificativoUnivocoVersamento>{$iuv}</identificativoUnivocoVersamento>
    <singoloImportoPagato>122.00</singoloImportoPagato>
    <codiceEsitoSingoloPagamento>{$outcome}</codiceEsitoSingoloPagamento>
    <dataEsitoSingoloPagamento>2026-03-05</dataEsitoSingoloPagamento>
  </datiSingoliPagamenti>
</FlussoRiversamento>
XML;
}

function fiscalXbrlXml(string $contextRef = 'ctx1'): string
{
    return <<<XML
<?xml version="1.0" encoding="UTF-8"?>
<xbrli:xbrl xmlns:xbrli="http://www.xbrl.org/2003/instance" xmlns:link="http://www.xbrl.org/2003/linkbase" xmlns:xlink="http://www.w3.org/1999/xlink" xmlns:iso4217="http://www.xbrl.org/2003/iso4217" xmlns:ff="urn:example:taxonomy">
  <link:schemaRef xlink:type="simple" xlink:href="taxonomy/entry.xsd"/>
  <xbrli:context id="ctx1">
    <xbrli:entity><xbrli:identifier scheme="urn:uid">CHE123456789</xbrli:identifier></xbrli:entity>
    <xbrli:period><xbrli:instant>2025-12-31</xbrli:instant></xbrli:period>
  </xbrli:context>
  <xbrli:unit id="u_money"><xbrli:measure>iso4217:CHF</xbrli:measure></xbrli:unit>
  <ff:TotalAssets contextRef="{$contextRef}" unitRef="u_money" decimals="2">1000.00</ff:TotalAssets>
</xbrli:xbrl>
XML;
}

test('the registry holds every validator behind one interface', function (): void {
    expect(app(XmlSchemaValidatorRegistry::class)->schemas())->toBe(['ebill', 'fatturapa', 'lipe', 'pagopa-fdr', 'pagopa-rt', 'pain.001', 'pain.008', 'suissetax', 'xbrl']);
});

test('a document that breaks its schema is stopped by the pipeline before signing', function (): void {
    $pipeline = app(XmlPreflightPipeline::class);

    $report = $pipeline->check('lipe', '<Fornitura xmlns="urn:www.agenziaentrate.gov.it:specificheTecniche:sco:ivp"><Wrong/></Fornitura>');

    expect($report->valid())->toBeFalse()->and($report->checked)->toBeTrue()->and($report->errors)->not->toBeEmpty();

    $pipeline->assertValid('lipe', '<not-closed');
})->throws(XmlPreflightException::class);

test('a malformed FatturaPA is reported through the existing validator adapter', function (): void {
    $report = app(XmlPreflightPipeline::class)->check('fatturapa', '<FatturaElettronica versione="FPR12"/>');

    expect($report->schema)->toBe('fatturapa')->and($report->valid())->toBeFalse();
});

test('the pipeline can be switched off per schema', function (): void {
    config(['fiscal_engine.preflight.disabled_schemas' => ['lipe']]);

    $report = app(XmlPreflightPipeline::class)->check('lipe', '<broken');

    expect($report->checked)->toBeFalse()->and($report->valid())->toBeTrue();
});

test('an unknown schema is a business error', function (): void {
    app(XmlPreflightPipeline::class)->check('nope', '<a/>');
})->throws(FiscalEngineException::class);

test('the schema is detected from the root element and namespace', function (): void {
    $pipeline = app(XmlPreflightPipeline::class);

    expect($pipeline->detect(fiscalXbrlXml()))->toBe('xbrl')
        ->and($pipeline->detect(fiscalFdrXml()))->toBe('pagopa-fdr')
        ->and($pipeline->detect(fiscalRtXml()))->toBe('pagopa-rt')
        ->and($pipeline->detect('<FatturaElettronica versione="FPR12"/>'))->toBe('fatturapa')
        ->and($pipeline->detect('<other/>'))->toBeNull();
});

test('a pagoPA receipt that the hub can read passes the profile, in both parsers and validators', function (): void {
    $xml = fiscalRtXml();

    expect((new PagoPaReceiptValidator)->errors($xml))->toBe([])
        ->and((new RtParser)->parse($xml, 'xml')['iuv'])->toBe('01234567890123456');
});

test('a pagoPA receipt without IUV or with a bad amount fails the profile', function (): void {
    $validator = new PagoPaReceiptValidator;

    expect($validator->errors(fiscalRtXml(['iuv' => null])))->not->toBeEmpty()
        ->and($validator->errors(fiscalRtXml(['amount' => 'twelve'])))->not->toBeEmpty()
        ->and($validator->errors('<RT><broken'))->not->toBeEmpty();
});

test('a pagoPA reporting flow that the hub can read passes the profile', function (): void {
    $xml = fiscalFdrXml();

    expect((new PagoPaReportingFlowValidator)->errors($xml))->toBe([])
        ->and((new FdrParser)->parse($xml, 'xml')['items'])->toHaveCount(1);
});

test('a reporting flow with an unknown outcome code or a missing payment IUV fails the profile', function (): void {
    $validator = new PagoPaReportingFlowValidator;

    expect($validator->errors(fiscalFdrXml('5')))->not->toBeEmpty()
        ->and($validator->errors(fiscalFdrXml('0', 'bad iuv!')))->not->toBeEmpty();
});

test('documents with a DOCTYPE are refused', function (): void {
    expect((new XbrlInstanceValidator)->errors('<!DOCTYPE x [<!ENTITY a "b">]><x/>'))->not->toBeEmpty();
});

test('an XBRL instance passes the profile and a fact with an unknown context fails it', function (): void {
    $validator = new XbrlInstanceValidator;

    expect($validator->errors(fiscalXbrlXml()))->toBe([])
        ->and($validator->errors(fiscalXbrlXml('missing')))->not->toBeEmpty()
        ->and($validator->errors('<xbrli:xbrl xmlns:xbrli="http://www.xbrl.org/2003/instance"/>'))->not->toBeEmpty();
});
