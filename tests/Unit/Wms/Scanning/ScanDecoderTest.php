<?php

declare(strict_types=1);

use Modules\Wms\Scanning\Gs1\EpcDecoder;
use Modules\Wms\Scanning\Gs1\Gs1Catalog;
use Modules\Wms\Scanning\Gs1\Gs1Parser;
use Modules\Wms\Scanning\Services\ScanDecoder;

function scanDecoder(): ScanDecoder
{
    return new ScanDecoder(new Gs1Parser, new EpcDecoder);
}

test('a GS1-128 code with its symbology identifier is decoded', function (): void {
    $scan = scanDecoder()->decode(']C101095060001343521719050010ABC123');

    expect($scan->symbology)->toBe('gs1_128')
        ->and($scan->kind)->toBe('gs1')
        ->and($scan->isGs1)->toBeTrue()
        ->and($scan->attribute('gtin'))->toBe('09506000134352')
        ->and($scan->attribute('lot'))->toBe('ABC123')
        ->and($scan->expiry())->toBe('2019-05-31')
        ->and($scan->isValid())->toBeTrue();
});

test('FNC1 separators, wedge suffixes and group separator markers are handled', function (): void {
    $scan = scanDecoder()->decode("]C1010950600013435210LOT1\x1D21SER-1\r\n");
    $marked = scanDecoder()->decode(']C1010950600013435210LOT1<GS>21SER-1');

    expect($scan->attribute('lot'))->toBe('LOT1')
        ->and($scan->attribute('serial'))->toBe('SER-1')
        ->and($marked->attribute('serial'))->toBe('SER-1');
});

test('a GS1 DataMatrix and a GS1 QR code carry their own symbology', function (): void {
    expect(scanDecoder()->decode(']d2010950600013435217270630')->symbology)->toBe('gs1_datamatrix')
        ->and(scanDecoder()->decode(']Q3010950600013435217270630')->symbology)->toBe('gs1_qr')
        ->and(scanDecoder()->decode(']e0010950600013435217270630')->symbology)->toBe('gs1_databar');
});

test('weights, count and internal identifiers become attributes', function (): void {
    $scan = scanDecoder()->decode('(01)09506000134352(3103)000750(3303)012500(37)12(91)RACK-A1(92)INT-7');

    expect($scan->attribute('net_weight_kg'))->toBe('0.750')
        ->and($scan->attribute('gross_weight_kg'))->toBe('12.500')
        ->and($scan->count())->toBe('12')
        ->and($scan->attribute('location'))->toBe('RACK-A1')
        ->and($scan->attribute('internal_sku'))->toBe('INT-7');
});

test('plain EAN, UPC and GTIN-14 codes carry a GTIN and a check digit verdict', function (): void {
    $ean13 = scanDecoder()->decode('5901234123457');
    $upc = scanDecoder()->decode('036000291452');
    $ean8 = scanDecoder()->decode('96385074');
    $gtin14 = scanDecoder()->decode('09506000134352');
    $bad = scanDecoder()->decode('5901234123458');

    expect($ean13->kind)->toBe('ean13')
        ->and($ean13->attribute('gtin'))->toBe('5901234123457')
        ->and($ean13->warnings)->toBe([])
        ->and($upc->kind)->toBe('upca')
        ->and($ean8->kind)->toBe('ean8')
        ->and($gtin14->kind)->toBe('gtin14')
        ->and($bad->warnings)->toBe(['check_digit']);
});

test('an 18 digit code is a bare SSCC and 20 digits starting with 00 a GS1 SSCC', function (): void {
    $bare = scanDecoder()->decode('106141412345678908');
    $gs1 = scanDecoder()->decode('00106141412345678908');

    expect($bare->kind)->toBe('sscc')
        ->and($bare->attribute('sscc'))->toBe('106141412345678908')
        ->and($gs1->kind)->toBe('gs1')
        ->and($gs1->attribute('sscc'))->toBe('106141412345678908');
});

test('a GS1 Digital Link URL is read as an element string', function (): void {
    $scan = scanDecoder()->decode('https://id.gs1.org/01/09506000134352/10/LOT%2F7/21/S1?17=270630');

    expect($scan->symbology)->toBe('gs1_digital_link')
        ->and($scan->attribute('gtin'))->toBe('09506000134352')
        ->and($scan->attribute('lot'))->toBe('LOT/7')
        ->and($scan->attribute('serial'))->toBe('S1')
        ->and($scan->expiry())->toBe('2027-06-30');
});

test('a QR code with a JSON payload maps its fields to attributes', function (): void {
    $scan = scanDecoder()->decode('{"sku":"A-1","lot":"L9","serial":"S5","bin":"RACK-1","qty":4,"expiry":"2027-01-31"}');

    expect($scan->kind)->toBe('json')
        ->and($scan->attributes)->toBe(['sku' => 'A-1', 'lot' => 'L9', 'serial' => 'S5', 'location' => 'RACK-1', 'expiry_date' => '2027-01-31', 'count' => '4'])
        ->and(scanDecoder()->decode('{broken')->errors)->toBe(['malformed_json']);
});

test('an RFID EPC in hexadecimal or as a URI is decoded', function (): void {
    $sgtin = scanDecoder()->decode('3074257BF7194E4000001A85');
    $sscc = scanDecoder()->decode('3174257BF4499602D2000000');
    $uri = scanDecoder()->decode('urn:epc:tag:sgtin-96:3.0614141.812345.6789');

    expect($sgtin->kind)->toBe('epc')
        ->and($sgtin->symbology)->toBe('epc_rfid')
        ->and($sgtin->attribute('gtin'))->toBe('80614141123458')
        ->and($sgtin->attribute('serial'))->toBe('6789')
        ->and($sgtin->epc['uri'])->toBe('urn:epc:id:sgtin:0614141.812345.6789')
        ->and($sscc->attribute('sscc'))->toBe('106141412345678908')
        ->and($uri->attribute('gtin'))->toBe('80614141123458');
});

test('an internal code stays a plain code and an empty scan is refused', function (): void {
    $bin = scanDecoder()->decode('BIN-A-01-02');

    expect($bin->kind)->toBe('code')
        ->and($bin->normalized)->toBe('BIN-A-01-02')
        ->and($bin->attributes)->toBe([])
        ->and(scanDecoder()->decode("  \r\n")->errors)->toBe(['empty']);
});

test('the decoded scan is serialised for the API', function (): void {
    app()->setLocale('en');
    $payload = scanDecoder()->decode('(01)09506000134352(10)LOT7')->toArray();

    expect($payload['kind'])->toBe('gs1')
        ->and($payload['valid'])->toBeTrue()
        ->and($payload['elements'][0]['label'])->toBe('GTIN')
        ->and($payload['elements'][1]['label'])->toBe('Batch / lot number');
});

test('the group separator is ASCII 29', function (): void {
    expect(ord(Gs1Catalog::GROUP_SEPARATOR))->toBe(29);
});
