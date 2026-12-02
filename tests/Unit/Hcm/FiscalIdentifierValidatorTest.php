<?php

declare(strict_types=1);

use Modules\HumanResources\Services\FiscalIdentifierValidator;

it('validates Swiss AHV/AVS EAN-13 numbers', function (): void {
    $validator = new FiscalIdentifierValidator;

    expect($validator->isValidSwissAhv('756.1234.5678.97'))->toBeTrue()
        ->and($validator->isValidSwissAhv('756.1234.5678.90'))->toBeFalse()
        ->and($validator->isValidSwissAhv('123.1234.5678.97'))->toBeFalse();
});

it('validates Italian Codice Fiscale format and check digit', function (): void {
    $validator = new FiscalIdentifierValidator;

    expect($validator->isValidItalianCodiceFiscale('RSSMRA85M01H501Q'))->toBeTrue()
        ->and($validator->isValidItalianCodiceFiscale('RSSMRA85M01H501A'))->toBeFalse()
        ->and($validator->isValidItalianCodiceFiscale('INVALID'))->toBeFalse();
});

it('validates IBAN mod-97 checksum', function (): void {
    $validator = new FiscalIdentifierValidator;

    expect($validator->isValidIban('CH9300762011623852957'))->toBeTrue()
        ->and($validator->isValidIban('IT60X0542811101000000123456'))->toBeTrue()
        ->and($validator->isValidIban('CH0000762011623852957'))->toBeFalse();
});
