<?php

declare(strict_types=1);

use Illuminate\Support\Carbon;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use Modules\OpenApiInvoice\Domain\Support\FatturaXmlInspector;
use Modules\OpenApiInvoice\Domain\Support\PayloadRedactor;
use Modules\OpenApiInvoice\Domain\Support\ReceiptQueueWindow;
use Modules\OpenApiInvoice\Infrastructure\Webhook\WebhookPayloadParser;

function oaiFatturaXml(string $extra = ''): string
{
    return <<<XML
<?xml version="1.0" encoding="UTF-8"?>
<p:FatturaElettronica xmlns:p="http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2" versione="FPR12">
  <FatturaElettronicaHeader>
    <DatiTrasmissione><CodiceDestinatario>ABCDEFG</CodiceDestinatario></DatiTrasmissione>
    <CedentePrestatore><DatiAnagrafici><IdFiscaleIVA><IdPaese>IT</IdPaese><IdCodice>01234567890</IdCodice></IdFiscaleIVA><Anagrafica><Denominazione>Acme SRL</Denominazione></Anagrafica></DatiAnagrafici></CedentePrestatore>
    <CessionarioCommittente><DatiAnagrafici><Anagrafica><Denominazione>Cliente SPA</Denominazione></Anagrafica></DatiAnagrafici></CessionarioCommittente>
  </FatturaElettronicaHeader>
  <FatturaElettronicaBody>
    <DatiGenerali><DatiGeneraliDocumento><TipoDocumento>TD01</TipoDocumento><Divisa>EUR</Divisa><Data>2026-03-01</Data><Numero>42/A</Numero><ImportoTotaleDocumento>122.00</ImportoTotaleDocumento></DatiGeneraliDocumento></DatiGenerali>
  </FatturaElettronicaBody>
</p:FatturaElettronica>
{$extra}
XML;
}

it('reads the header facts of a FatturaPA regardless of the namespace prefix', function (): void {
    $facts = (new FatturaXmlInspector)->inspect(oaiFatturaXml());

    expect($facts)->toMatchArray([
        'document_type' => 'TD01',
        'document_number' => '42/A',
        'issue_date' => '2026-03-01',
        'currency' => 'EUR',
        'total' => 122.0,
        'issuer_vat' => 'IT01234567890',
        'issuer_name' => 'Acme SRL',
        'recipient_name' => 'Cliente SPA',
        'recipient_code' => 'ABCDEFG',
    ]);
});

it('refuses a DOCTYPE, malformed XML and a document that is not a FatturaPA', function (string $xml, string $code): void {
    expect(fn () => (new FatturaXmlInspector)->inspect($xml))
        ->toThrow(fn (OpenApiInvoiceException $e) => expect($e->errorCode())->toBe($code));
})->with([
    'doctype' => ['<?xml version="1.0"?><!DOCTYPE x [<!ENTITY a SYSTEM "file:///etc/passwd">]><FatturaElettronica/>', 'xml_forbidden_doctype'],
    'malformed' => ['<FatturaElettronica><oops></FatturaElettronica>', 'xml_not_well_formed'],
    'other root' => ['<Invoice/>', 'xml_not_fattura'],
]);

it('redacts credentials at every depth and shortens bulky strings', function (): void {
    $redacted = PayloadRedactor::redact([
        'name' => 'Acme',
        'fisconline_password' => 'p4ss',
        'authentication' => ['pin' => '1234', 'user' => 'u'],
        'headers' => ['X-Webhook-Secret' => 's3cret', 'Accept' => 'json'],
        'proof_of_authority' => 'BASE64==',
        'note' => str_repeat('x', 900),
    ]);

    expect($redacted['name'])->toBe('Acme')
        ->and($redacted['fisconline_password'])->toBe('[redacted]')
        ->and($redacted['authentication']['pin'])->toBe('[redacted]')
        ->and($redacted['authentication']['user'])->toBe('u')
        ->and($redacted['headers']['X-Webhook-Secret'])->toBe('[redacted]')
        ->and($redacted['headers']['Accept'])->toBe('json')
        ->and($redacted['proof_of_authority'])->toBe('[redacted]')
        ->and(strlen($redacted['note']))->toBeLessThan(500);
});

it('opens the receipt queue window at 23:55 Rome time only', function (string $utc, bool $active): void {
    expect(ReceiptQueueWindow::isActive(Carbon::parse($utc, 'UTC')))->toBe($active);
})->with([
    'noon' => ['2026-03-05 11:00:00', false],
    'just before' => ['2026-03-05 22:54:00', false],
    'at 23:55 Rome (winter)' => ['2026-03-05 22:55:00', true],
    'at 23:59 Rome (winter)' => ['2026-03-05 22:59:59', true],
    'midnight Rome' => ['2026-03-05 23:00:00', false],
    'at 23:55 Rome (summer)' => ['2026-07-05 21:55:00', true],
]);

it('infers the callback event from its body, the bound custom echo, a header or the document shape', function (): void {
    $parser = new WebhookPayloadParser;

    expect($parser->parse(['event' => 'customer-invoice', 'data' => ['id' => 'i1']]))
        ->toMatchArray(['event' => 'customer-invoice', 'resource' => 'invoice', 'remote_id' => 'i1']);
    expect($parser->parse(['id' => 'r1', 'custom' => '{"event":"receipt-retry","country":"IT"}']))
        ->toMatchArray(['event' => 'receipt-retry', 'resource' => 'receipt', 'country' => 'IT']);
    expect($parser->parse(['id' => 'x'], 'formal-agreement'))->toMatchArray(['event' => 'formal-agreement', 'resource' => 'configuration']);
    expect($parser->parse(['_id' => 'r2', 'items' => [], 'status' => 'failed'])['event'])->toBe('receipt-error');
    expect($parser->parse(['id' => 'i2', 'state' => 'SENT', 'direction' => 'incoming'])['event'])->toBe('supplier-invoice');
    expect($parser->parse(['id' => 'i3', 'details' => ['sdi_status' => 'x'], 'state' => 'NEW']))->toMatchArray(['country' => 'IT']);
    expect($parser->parse(['foo' => 'bar'])['event'])->toBe('unknown');
});

it('fingerprints a delivery independently of key order', function (): void {
    $parser = new WebhookPayloadParser;

    expect($parser->fingerprint('receipt', ['a' => 1, 'b' => ['y' => 2, 'x' => 3]]))
        ->toBe($parser->fingerprint('receipt', ['b' => ['x' => 3, 'y' => 2], 'a' => 1]))
        ->not->toBe($parser->fingerprint('receipt', ['a' => 2, 'b' => ['x' => 3, 'y' => 2]]))
        ->not->toBe($parser->fingerprint('receipt-retry', ['a' => 1, 'b' => ['y' => 2, 'x' => 3]]));
});

it('lists the callback events of each country and only configurable countries have a configuration', function (): void {
    expect(OpenApiCountry::Italy->callbackEvents())->toContain('receipt', 'customer-invoice', 'supplier-invoice')
        ->and(OpenApiCountry::France->callbackEvents())->toContain('formal-agreement')
        ->and(OpenApiCountry::Worldwide->callbackEvents())->toBe([])
        ->and(OpenApiCountry::configurable())->toBe(['IT', 'FR', 'DE', 'BE'])
        ->and(OpenApiCountry::Germany->invoicesPath())->toBe('/DE-invoices')
        ->and(OpenApiCountry::Belgium->configurationsPath())->toBe('/BE-configurations');
});
