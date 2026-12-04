<?php

declare(strict_types=1);

use Illuminate\Support\Collection;
use Modules\FiscalPrinters\Application\Services\ClosureXmlBuilder;
use Modules\FiscalPrinters\Application\Services\ZClosureCalculator;
use Modules\FiscalPrinters\Domain\Contracts\FiscalProtocolBuilder;
use Modules\FiscalPrinters\Domain\Enums\DeviceStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;
use Modules\FiscalPrinters\Domain\Strategies\ItalianRegistratoreTelematicoStrategy;
use Modules\FiscalPrinters\Domain\Strategies\SwissPosReceiptStrategy;
use Modules\FiscalPrinters\Domain\ValueObjects\DeviceStatusReport;
use Modules\FiscalPrinters\Domain\ValueObjects\OriginalReceiptReference;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptLine;
use Modules\FiscalPrinters\Infrastructure\Protocols\AdeCloudDocumentoCommercialeBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\CustomProtocolBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\EpsonFiscalXmlBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\RchProtocolBuilder;
use Modules\FiscalPrinters\Infrastructure\Protocols\SwissEscPosBuilder;
use Modules\FiscalPrinters\Infrastructure\Terminals\TwintQrGenerator;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

function fpItDevice(): FiscalPrinterDevice
{
    return new FiscalPrinterDevice(['name' => 'RT Cassa 1', 'country_code' => 'IT', 'matricola_rt' => '99IEC000123']);
}

/**
 * @param  list<ReceiptLine>|null  $lines
 */
function fpItReceipt(ReceiptDocumentType $type = ReceiptDocumentType::SaleReceipt, ?string $lottery = null, ?OriginalReceiptReference $original = null, ?array $lines = null): PreparedReceipt
{
    $lines ??= [new ReceiptLine('Caffè "espresso" & brioche', '1', '10.00', '22'), new ReceiptLine('Pane', '2', '2.00', '4')];

    return (new ItalianRegistratoreTelematicoStrategy)->prepare(new ReceiptDraft($type, $lines, null, '16.36', $lottery, '01234567897', $original), fpItDevice());
}

function fpChReceipt(): PreparedReceipt
{
    return (new SwissPosReceiptStrategy)->prepare(
        new ReceiptDraft(ReceiptDocumentType::SaleReceipt, [new ReceiptLine('Käse', '1', '12.34', '8.1')], null, '5.00'),
        new FiscalPrinterDevice(['name' => 'Kasse Zürich', 'country_code' => 'CH', 'uid_mwst' => 'CHE-109.322.551 MWST']),
    );
}

/**
 * @return list<FiscalProtocolBuilder>
 */
function fpRoundTripBuilders(): array
{
    return [new EpsonFiscalXmlBuilder, new CustomProtocolBuilder, new RchProtocolBuilder, new AdeCloudDocumentoCommercialeBuilder, new SwissEscPosBuilder];
}

test('the Epson XML carries gross cents, departments, both payment forms and the lottery barcode', function (): void {
    $xml = (new EpsonFiscalXmlBuilder)->buildReceipt(fpItReceipt(lottery: 'ABCD1234'), fpItDevice());

    expect($xml)->toContain('<s:Envelope')->toContain('<beginFiscalReceipt')->toContain('<endFiscalReceipt')
        ->toContain('unitPrice="1220" department="1"')
        ->toContain('x2')->toContain('unitPrice="416" department="4"')
        ->toContain('paymentType="2"')->toContain('payment="1636"')
        ->toContain('printRecLotteryID')->toContain('codeType="CODE128" code="ABCD1234"')
        ->toContain('CF/PIVA 01234567897')
        ->toContain('&quot;espresso&quot; &amp; brioche');

    expect(simplexml_load_string($xml))->not->toBeFalse();
});

test('a void or a return is an Epson refund that names the original receipt', function (): void {
    $reference = new OriginalReceiptReference('e1', '99IEC000123', '2027-01-18', 12, 23);
    $xml = (new EpsonFiscalXmlBuilder)->buildReceipt(fpItReceipt(ReceiptDocumentType::VoidReceipt, original: $reference), fpItDevice());

    expect($xml)->toContain('messageType="4"')->toContain('message="VOID 0012 0023 18012027 99IEC000123"')->toContain('<printRecRefund')->not->toContain('<printRecItem');
});

test('the Custom and RCH payloads follow their dialects', function (): void {
    $reference = new OriginalReceiptReference('e1', '99IEC000123', '2027-01-18', 12, 23);
    $custom = (new CustomProtocolBuilder)->buildReceipt(fpItReceipt(ReceiptDocumentType::ReturnReceipt, original: $reference), fpItDevice());
    $rch = (new RchProtocolBuilder)->buildReceipt(fpItReceipt(lottery: 'ABCD1234'), fpItDevice());

    expect($custom)->toContain('<Receipt type="return"')->toContain('<Reference rtSerial="99IEC000123" date="2027-01-18" zNumber="12" receiptNumber="23"/>')->toContain('<Payment type="electronic" amount="16.36"/>');
    expect($rch)->toStartWith(RchProtocolBuilder::Xon)->toEndWith(RchProtocolBuilder::Xoff)->toContain('<Row type="lottery" code="ABCD1234"/>')->toContain('method="electronic"');
});

test('the AdE cloud document is JSON with the reference of a void or a return', function (): void {
    $builder = new AdeCloudDocumentoCommercialeBuilder;
    $sale = json_decode($builder->buildReceipt(fpItReceipt(lottery: 'ABCD1234'), fpItDevice()), true, flags: JSON_THROW_ON_ERROR);
    $return = json_decode($builder->buildReceipt(fpItReceipt(ReceiptDocumentType::ReturnReceipt, original: new OriginalReceiptReference('e1', '99IEC000123', '2027-01-18', 12, 23)), fpItDevice()), true, flags: JSON_THROW_ON_ERROR);

    expect($sale['tipo_documento'])->toBe('VENDITA')->and($sale['documento_riferimento'])->toBeNull()->and($sale['lotteria'])->toBe('ABCD1234')
        ->and($sale['pagamenti'])->toBe(['contanti' => '0.00', 'elettronico' => '16.36'])->and($sale['righe'])->toHaveCount(2)->and($sale['totale'])->toBe('16.36')
        ->and($return['tipo_documento'])->toBe('RESO')->and($return['documento_riferimento'])->toBe(['matricola_rt' => '99IEC000123', 'data' => '2027-01-18', 'numero_chiusura' => 12, 'numero_documento' => 23]);
});

test('the Swiss Kassenbon is an ESC/POS stream with the UID, the MWST summary and the rounding line', function (): void {
    $receipt = fpChReceipt();
    $bytes = (string) base64_decode((new SwissEscPosBuilder)->buildReceipt($receipt, new FiscalPrinterDevice(['name' => 'Kasse Zürich', 'country_code' => 'CH'])), true);

    expect($bytes)->toStartWith("\x1B@")->toEndWith("\x1DV\x42\x00")->toContain('KASSENBON')->toContain('CHE-109.322.551 MWST')->toContain('MWST 8.10% / NETTO 12.34')
        ->toContain('TOTAL CHF')->toContain('13.34')->toContain('RUNDUNG 0.05')->toContain('0.01')->toContain('BAR')->toContain('8.35')->toContain('KARTE / TWINT')->toContain('5.00');
});

test('every protocol reads back the answers it writes for a receipt, a Z report and a status', function (): void {
    $totals = (new ZClosureCalculator)->totals(collect(), 3);
    $report = new DeviceStatusReport(DeviceStatus::Online, 'FW-9.1', 12, true, false);

    foreach (fpRoundTripBuilders() as $builder) {
        $receipt = $builder->parseReceiptResponse($builder->simulateReceiptResponse(3, 7));
        expect($receipt->accepted)->toBeTrue()->and($receipt->progressiveNumber)->toBe(7)->and($receipt->zClosureNumber)->toBe(3);

        $status = $builder->parseStatus($builder->simulateStatusResponse($report));
        expect($status->status)->toBe(DeviceStatus::Online)->and($status->firmwareVersion)->toBe('FW-9.1')->and($status->paperOk)->toBeTrue()->and($status->zClosureRequired)->toBeFalse();

        $paper = $builder->parseStatus($builder->simulateStatusResponse(new DeviceStatusReport(DeviceStatus::PaperOut, null, 99, false, true)));
        expect($paper->status)->toBe(DeviceStatus::PaperOut)->and($paper->zClosureRequired)->toBeTrue();

        if (! $builder instanceof AdeCloudDocumentoCommercialeBuilder) {
            expect($paper->paperOk)->toBeFalse();
        }

        if ($builder->reportsZClosure()) {
            expect($builder->parseZReport($builder->simulateZResponse($totals))->zReportNumber)->toBe(3);
        }
    }
});

test('a refused or unreadable answer is not an accepted receipt', function (): void {
    foreach ([new EpsonFiscalXmlBuilder, new CustomProtocolBuilder, new RchProtocolBuilder] as $builder) {
        expect($builder->parseReceiptResponse('<response success="false" status="99"><addInfo><message>paper</message></addInfo></response>')->accepted)->toBeFalse()
            ->and($builder->parseReceiptResponse('not xml at all')->accepted)->toBeFalse()
            ->and($builder->parseReceiptResponse('')->accepted)->toBeFalse()
            ->and($builder->parseStatus('garbage')->status)->toBe(DeviceStatus::Error);
    }

    $ade = new AdeCloudDocumentoCommercialeBuilder;
    expect($ade->parseReceiptResponse('{"esito":"KO","messaggio":"scartato"}')->accepted)->toBeFalse()->and($ade->parseReceiptResponse('{"esito":"KO","messaggio":"scartato"}')->message)->toBe('scartato');

    $swiss = new SwissEscPosBuilder;
    expect($swiss->parseReceiptResponse('')->accepted)->toBeTrue()->and($swiss->parseReceiptResponse('')->progressiveNumber)->toBeNull()
        ->and($swiss->parseReceiptResponse('ERR;paper out')->accepted)->toBeFalse()->and($swiss->reportsZClosure())->toBeFalse();
});

test('the Z report carries the closure totals and the VAT rows through every XML dialect', function (): void {
    $sale = fpEmission(ReceiptDocumentType::SaleReceipt, '24.40', '0.00', '24.40', [['rate' => '22.00', 'nature' => null, 'department' => 1, 'net' => '20.00', 'vat' => '4.40', 'gross' => '24.40']]);
    $totals = (new ZClosureCalculator)->totals(collect([$sale]), 5);

    foreach ([new EpsonFiscalXmlBuilder, new CustomProtocolBuilder, new RchProtocolBuilder, new AdeCloudDocumentoCommercialeBuilder] as $builder) {
        $parsed = $builder->parseZReport($builder->simulateZResponse($totals));

        expect($parsed->zReportNumber)->toBe(5)->and($parsed->receiptsCount)->toBe(1)->and($parsed->totalCash)->toBe('24.40')->and($parsed->totalAmount)->toBe('24.40')
            ->and($parsed->vatBreakdown)->toHaveCount(1)->and($parsed->vatBreakdown[0]['rate'])->toBe('22.00')->and($parsed->vatBreakdown[0]['vat'])->toBe('4.40');
    }
});

/**
 * @param  list<array<string, mixed>>  $vat
 */
function fpEmission(ReceiptDocumentType $type, string $cash, string $electronic, string $total, array $vat, string $delta = '0.00'): FiscalReceiptEmission
{
    return new FiscalReceiptEmission([
        'document_type' => $type, 'cash_amount' => $cash, 'electronic_amount' => $electronic, 'total_amount' => $total, 'cash_rounding_delta' => $delta, 'vat_breakdown_json' => $vat,
    ]);
}

test('the closure totals are net of voids and returns, in the amounts and in every VAT row', function (): void {
    $vat22 = static fn (string $net, string $vat): array => [['rate' => '22.00', 'nature' => null, 'department' => 1, 'net' => $net, 'vat' => $vat, 'gross' => bcadd($net, $vat, 2)]];
    $emissions = new Collection([
        fpEmission(ReceiptDocumentType::SaleReceipt, '12.20', '0.00', '12.20', $vat22('10.00', '2.20')),
        fpEmission(ReceiptDocumentType::SaleReceipt, '0.00', '24.40', '24.40', $vat22('20.00', '4.40')),
        fpEmission(ReceiptDocumentType::VoidReceipt, '12.20', '0.00', '12.20', $vat22('10.00', '2.20')),
        fpEmission(ReceiptDocumentType::ReturnReceipt, '0.00', '6.10', '6.10', $vat22('5.00', '1.10')),
    ]);

    $totals = (new ZClosureCalculator)->totals($emissions, 9);

    expect($totals->zReportNumber)->toBe(9)->and($totals->receiptsCount)->toBe(2)->and($totals->voidsCount)->toBe(1)->and($totals->returnsCount)->toBe(1)
        ->and($totals->totalCash)->toBe('0.00')->and($totals->totalElectronic)->toBe('18.30')->and($totals->totalAmount)->toBe('18.30')
        ->and($totals->vatBreakdown)->toHaveCount(1)->and($totals->vatBreakdown[0])->toMatchArray(['net' => '15.00', 'vat' => '3.30', 'gross' => '18.30']);
});

test('the closure XML is the corrispettivi message for Italy and the daily closure report for Switzerland', function (): void {
    $sale = fpEmission(ReceiptDocumentType::SaleReceipt, '24.40', '0.00', '24.40', [['rate' => '22.00', 'nature' => null, 'department' => 1, 'net' => '20.00', 'vat' => '4.40', 'gross' => '24.40']]);
    $totals = (new ZClosureCalculator)->totals(collect([$sale]), 5);
    $builder = new ClosureXmlBuilder;

    $italian = $builder->build(fpItDevice(), '2027-01-18', $totals);
    $swiss = $builder->build(new FiscalPrinterDevice(['country_code' => 'CH', 'uid_mwst' => 'CHE-109.322.551 MWST']), '2027-01-18', $totals);

    expect($italian)->toContain('<DatiCorrispettivi versione="COR10">')->toContain('<Matricola>99IEC000123</Matricola>')->toContain('<NumeroZ>5</NumeroZ>')->toContain('<AliquotaIVA>22.00</AliquotaIVA>')
        ->toContain('<Imposta>4.40</Imposta>')->toContain('<NumeroDocCommerciali>1</NumeroDocCommerciali>')->toContain('<PagatoContanti>24.40</PagatoContanti>');
    expect($swiss)->toContain('<DailyClosure country="CH">')->toContain('<UidMwst>CHE-109.322.551 MWST</UidMwst>')->toContain('<MwstSummary rate="22.00">')->toContain('<Cash>24.40</Cash>');
    expect(simplexml_load_string($italian))->not->toBeFalse()->and(simplexml_load_string($swiss))->not->toBeFalse();
});

test('the TWINT payload is signed and any change of the amount breaks the signature', function (): void {
    $generator = new TwintQrGenerator;
    $payload = $generator->generate('MERCH-1', '12.5', 'chf', 'TW-ABC');

    expect($payload)->toStartWith('twint://pay?')->toContain('merchant=MERCH-1')->toContain('amount=12.50')->toContain('currency=CHF')->toContain('ref=TW-ABC')
        ->and($generator->isValid($payload))->toBeTrue()
        ->and($generator->isValid(str_replace('amount=12.50', 'amount=1.50', $payload)))->toBeFalse()
        ->and($generator->isValid('twint://pay?merchant=X'))->toBeFalse();
});
