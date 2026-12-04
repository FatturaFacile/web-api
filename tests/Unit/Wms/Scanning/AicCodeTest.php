<?php

declare(strict_types=1);

use Modules\Wms\Picking\Support\Gs1;
use Modules\Wms\Scanning\Gs1\AicCode;
use Modules\Wms\Scanning\Gs1\EpcDecoder;
use Modules\Wms\Scanning\Gs1\Gs1Parser;
use Modules\Wms\Scanning\Services\ScanDecoder;

/** Valid AIC: 01274513 + check 9. The GTIN-13 / GTIN-14 forms are worked out by hand (GS1 check digit 9). */
const AIC_VALID = '012745139';
const AIC_GTIN13 = '3800127451399';
const AIC_GTIN14 = '03800127451399';

function aicDecoder(): ScanDecoder
{
    return new ScanDecoder(new Gs1Parser, new EpcDecoder);
}

test('the check character of the first eight digits is modulus 10 with weights 2 and 1', function (): void {
    expect(AicCode::checkDigit('01274513'))->toBe(9)
        ->and(AicCode::checkDigit('04567890'))->toBe(1)
        ->and(AicCode::checkDigit('00000000'))->toBe(0);
});

test('an AIC is valid only with nine digits and the right check character', function (): void {
    expect(AicCode::isValid(AIC_VALID))->toBeTrue()
        ->and(AicCode::isValid('045678901'))->toBeTrue()
        ->and(AicCode::isValid('012745138'))->toBeFalse()
        ->and(AicCode::isValid('01274513'))->toBeFalse()
        ->and(AicCode::isValid('0127451390'))->toBeFalse()
        ->and(AicCode::isValid('01274513X'))->toBeFalse();
});

test('every single digit error is caught by the check character', function (): void {
    foreach (range(0, 7) as $position) {
        foreach (range(0, 9) as $digit) {
            if ((string) $digit === AIC_VALID[$position]) {
                continue;
            }

            $broken = substr_replace(AIC_VALID, (string) $digit, $position, 1);

            expect(AicCode::isValid($broken))->toBeFalse("position {$position} digit {$digit}");
        }
    }
});

test('the GTIN forms are built with the GS1 check digit and read back to the same AIC', function (): void {
    expect(AicCode::toGtin13(AIC_VALID))->toBe(AIC_GTIN13)
        ->and(AicCode::toGtin14(AIC_VALID))->toBe(AIC_GTIN14)
        ->and(AicCode::fromGtin(AIC_GTIN13))->toBe(AIC_VALID)
        ->and(AicCode::fromGtin(AIC_GTIN14))->toBe(AIC_VALID)
        ->and(AicCode::variants(AIC_VALID))->toBe([AIC_VALID, 'A'.AIC_VALID, AIC_GTIN13, AIC_GTIN14]);
});

test('a GTIN that is not pharmaceutical or has a wrong check digit gives no AIC', function (): void {
    expect(AicCode::fromGtin('09506000134352'))->toBeNull()
        ->and(AicCode::fromGtin('03800127451398'))->toBeNull()
        ->and(AicCode::fromGtin('1380012745139'))->toBeNull()
        ->and(AicCode::fromGtin('13800127451398'))->toBeNull()
        ->and(AicCode::fromGtin('abc'))->toBeNull();

    // A GTIN whose GS1 check is right but whose AIC check character is wrong.
    $badAic = '380012745138';
    $gtin = $badAic.Gs1::checkDigit($badAic);

    expect(AicCode::fromGtin($gtin))->toBeNull();
});

test('the Code 39 form is "A" followed by nine digits', function (): void {
    expect(AicCode::fromCode39('A'.AIC_VALID))->toBe(AIC_VALID)
        ->and(AicCode::fromCode39('a'.AIC_VALID))->toBeNull()
        ->and(AicCode::fromCode39('A01274513'))->toBeNull()
        ->and(AicCode::fromCode39('B'.AIC_VALID))->toBeNull();
});

test('a Code 39 bollino with a valid check character decodes to the AIC and its GTIN-14', function (): void {
    $plain = aicDecoder()->decode('A'.AIC_VALID);
    $identified = aicDecoder()->decode(']A0A'.AIC_VALID);

    expect($plain->kind)->toBe('aic')
        ->and($plain->symbology)->toBe('code39')
        ->and($plain->attribute('aic'))->toBe(AIC_VALID)
        ->and($plain->attribute('gtin'))->toBe(AIC_GTIN14)
        ->and($plain->isValid())->toBeTrue()
        ->and($identified->kind)->toBe('aic')
        ->and($identified->symbologyIdentifier)->toBe(']A0')
        ->and($identified->attribute('aic'))->toBe(AIC_VALID);
});

test('a Code 39 bollino with a wrong check character is refused only when the scanner said Code 39', function (): void {
    $refused = aicDecoder()->decode(']A0A012745138');
    $internal = aicDecoder()->decode('A012745138');

    expect($refused->kind)->toBe('aic')
        ->and($refused->errors)->toBe(['check_digit:aic'])
        ->and($refused->attributes)->toBe([])
        ->and($refused->isValid())->toBeFalse()
        ->and($internal->kind)->toBe('code')
        ->and($internal->attribute('aic'))->toBeNull();
});

test('the GS1 DataMatrix of a medicine pack gains the aic attribute from its 0380 GTIN', function (): void {
    $scan = aicDecoder()->decode(']d201'.AIC_GTIN14.'17271231'."10LOT9\x1D21SN77");

    expect($scan->kind)->toBe('gs1')
        ->and($scan->symbology)->toBe('gs1_datamatrix')
        ->and($scan->attribute('gtin'))->toBe(AIC_GTIN14)
        ->and($scan->attribute('aic'))->toBe(AIC_VALID)
        ->and($scan->attribute('lot'))->toBe('LOT9')
        ->and($scan->attribute('serial'))->toBe('SN77')
        ->and($scan->expiry())->toBe('2027-12-31');
});

test('the EAN-13 and GTIN-14 retail forms carry the AIC, other GTINs do not', function (): void {
    expect(aicDecoder()->decode(AIC_GTIN13)->attribute('aic'))->toBe(AIC_VALID)
        ->and(aicDecoder()->decode(AIC_GTIN14)->attribute('aic'))->toBe(AIC_VALID)
        ->and(aicDecoder()->decode(AIC_GTIN14)->kind)->toBe('gtin14')
        ->and(aicDecoder()->decode('9506000134352')->attribute('aic'))->toBeNull()
        ->and(aicDecoder()->decode('(01)09506000134352(10)L1')->attribute('aic'))->toBeNull();
});

test('the AIC attribute is serialised for the API', function (): void {
    $payload = aicDecoder()->decode('A'.AIC_VALID)->toArray();

    expect($payload['kind'])->toBe('aic')
        ->and($payload['attributes']['aic'])->toBe(AIC_VALID)
        ->and($payload['valid'])->toBeTrue();
});
