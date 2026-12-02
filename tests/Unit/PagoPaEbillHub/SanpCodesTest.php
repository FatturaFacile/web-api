<?php

declare(strict_types=1);

use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;
use Modules\PagoPaEbillHub\Domain\Services\SanpCodes;

/**
 * The payment identifiers of the national node (SANP v3.x): IUV, 18-digit notice number, ISO 7064 modulo 93 check digits, QR payload and codeline.
 */
it('computes the two check digits as the remainder modulo 93 digit by digit', function (string $digits): void {
    $expected = str_pad((string) ((int) $digits % 93), 2, '0', STR_PAD_LEFT);

    expect(SanpCodes::mod93($digits))->toBe($expected);
})->with(['1', '93', '94', '123456789', '1234567890123456', '0000000000000007']);

it('refuses check digits of something that is not a digit string', function (string $value): void {
    SanpCodes::mod93($value);
})->with(['', 'abc', '12 34', '12a'])->throws(InvalidArgumentException::class);

it('builds the 15-digit IUV and the 18-digit notice of the auxiliary digit 0', function (): void {
    $codes = SanpCodes::build(AuxDigit::Aux0, '02', null, 1);
    $body = '0000000000001';

    expect($codes['iuv'])->toBe($body.SanpCodes::mod93('02'.$body))
        ->and(strlen($codes['iuv']))->toBe(15)
        ->and($codes['notice_number'])->toBe('0'.'02'.$codes['iuv'])
        ->and(strlen($codes['notice_number']))->toBe(18)
        ->and(SanpCodes::isValidNotice($codes['notice_number'], '02'))->toBeTrue();
});

it('builds the 17-digit IUV of the auxiliary digit 1 without check digits', function (): void {
    $codes = SanpCodes::build(AuxDigit::Aux1, '02', null, 12345);

    expect($codes['iuv'])->toBe('00000000000012345')
        ->and($codes['notice_number'])->toBe('100000000000012345')
        ->and(SanpCodes::isValidNotice($codes['notice_number']))->toBeTrue();
});

it('puts the check digits of the auxiliary digit 2 at the end of the notice', function (): void {
    $codes = SanpCodes::build(AuxDigit::Aux2, '02', null, 77);

    expect($codes['iuv'])->toBe('000000000000077')
        ->and($codes['notice_number'])->toBe('2'.$codes['iuv'].SanpCodes::mod93($codes['iuv']))
        ->and(strlen($codes['notice_number']))->toBe(18)
        ->and(SanpCodes::isValidNotice($codes['notice_number']))->toBeTrue();
});

it('prefixes the notice of the auxiliary digit 3 with the segregation code', function (): void {
    $codes = SanpCodes::build(AuxDigit::Aux3, '02', '07', 5);
    $body = '0000000000005';

    expect($codes['iuv'])->toBe($body.SanpCodes::mod93('07'.$body))
        ->and($codes['notice_number'])->toBe('3'.'07'.$codes['iuv'])
        ->and(SanpCodes::isValidNotice($codes['notice_number'], null, '07'))->toBeTrue()
        ->and(SanpCodes::isValidNotice($codes['notice_number'], null, '08'))->toBeFalse();
});

it('detects a notice with a wrong check digit, a wrong length or letters', function (): void {
    $notice = SanpCodes::build(AuxDigit::Aux3, '02', '01', 9)['notice_number'];
    $broken = substr($notice, 0, 17).(((int) $notice[17] + 1) % 10);

    expect(SanpCodes::isValidNotice($broken))->toBeFalse()
        ->and(SanpCodes::isValidNotice(substr($notice, 1)))->toBeFalse()
        ->and(SanpCodes::isValidNotice('3'.str_repeat('A', 17)))->toBeFalse()
        ->and(SanpCodes::isValidNotice('9'.str_repeat('0', 17)))->toBeFalse();
});

it('never repeats a notice for different progressive numbers', function (): void {
    $seen = [];

    foreach (range(1, 500) as $progressive) {
        $notice = SanpCodes::build(AuxDigit::Aux3, '02', '01', $progressive)['notice_number'];
        expect($seen)->not->toHaveKey($notice);
        $seen[$notice] = true;
    }
});

it('rejects a malformed application code, a missing segregation code and an overflowing progressive', function (): void {
    expect(fn () => SanpCodes::build(AuxDigit::Aux0, '2', null, 1))->toThrow(InvalidArgumentException::class)
        ->and(fn () => SanpCodes::build(AuxDigit::Aux3, '02', null, 1))->toThrow(InvalidArgumentException::class)
        ->and(fn () => SanpCodes::build(AuxDigit::Aux1, '02', null, 0))->toThrow(InvalidArgumentException::class)
        ->and(fn () => SanpCodes::build(AuxDigit::Aux2, '02', null, 10 ** 15))->toThrow(InvalidArgumentException::class);
});

it('writes the QR payload and the codeline of a notice', function (): void {
    $notice = '302'.'0000000000'.'00123'; // 18 digits

    expect(SanpCodes::qrPayload($notice, '00000000019', 12550))->toBe('PAGOPA|002|'.$notice.'|00000000019|12550')
        ->and(SanpCodes::codeline($notice, '00000000019', 12550))->toBe('18'.$notice.'12'.'00000000019'.'10'.'0000012550'.'3896');
});

it('groups the notice number the way the paper notice prints it', function (): void {
    expect(SanpCodes::formatNotice('302000000000000123'))->toBe('3020 0000 0000 0001 23');
});
