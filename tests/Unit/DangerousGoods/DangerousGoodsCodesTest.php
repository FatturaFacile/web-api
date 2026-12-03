<?php

declare(strict_types=1);

use Modules\DangerousGoods\Domain\Services\QuantityUnits;
use Modules\DangerousGoods\Domain\Services\TunnelCodeResolver;
use Modules\DangerousGoods\Domain\Services\UfiCode;

test('a UFI code is normalised to the four groups of four characters', function (): void {
    $ufi = new UfiCode;

    expect($ufi->normalize('ab12cd34ef56gh78'))->toBe('AB12-CD34-EF56-GH78')
        ->and($ufi->normalize('AB12-CD34-EF56-GH78'))->toBe('AB12-CD34-EF56-GH78')
        ->and($ufi->normalize(' ab12 cd34 ef56 gh78 '))->toBe('AB12-CD34-EF56-GH78');
});

test('a UFI code with the wrong length or characters is rejected', function (): void {
    $ufi = new UfiCode;

    expect($ufi->normalize('AB12-CD34-EF56'))->toBeNull()
        ->and($ufi->normalize('AB12-CD34-EF56-GH78-JK90'))->toBeNull()
        ->and($ufi->normalize('AB12-CD34-EF56-GH7!'))->toBeNull()
        ->and($ufi->normalize(''))->toBeNull()
        ->and($ufi->normalize(null))->toBeNull();
});

test('only the canonical UFI format is valid as stored', function (): void {
    $ufi = new UfiCode;

    expect($ufi->isValid('AB12-CD34-EF56-GH78'))->toBeTrue()
        ->and($ufi->isValid('ab12-cd34-ef56-gh78'))->toBeFalse()
        ->and($ufi->isValid('AB12CD34EF56GH78'))->toBeFalse()
        ->and($ufi->isValid(null))->toBeFalse();
});

test('the tunnel code notation of the catalogue is normalised', function (): void {
    $resolver = new TunnelCodeResolver;

    expect($resolver->normalize('(B/D)'))->toBe('B/D')
        ->and($resolver->normalize('(-)'))->toBe('-')
        ->and($resolver->normalize(' c/e '))->toBe('C/E')
        ->and($resolver->normalize('(X/Y)'))->toBeNull()
        ->and($resolver->normalize(''))->toBeNull()
        ->and($resolver->normalize(null))->toBeNull();
});

test('the most restrictive code of a set is the first of the hierarchy', function (): void {
    $resolver = new TunnelCodeResolver;

    expect($resolver->mostRestrictive(['(E)', '(D/E)', '(C/E)']))->toBe('C/E')
        ->and($resolver->mostRestrictive(['-', 'E']))->toBe('E')
        ->and($resolver->mostRestrictive(['-']))->toBe('-')
        ->and($resolver->mostRestrictive([null, 'bogus']))->toBeNull()
        ->and($resolver->mostRestrictive([]))->toBeNull();
});

test('the letter of the packages decides which tunnel categories a load may pass', function (): void {
    $resolver = new TunnelCodeResolver;

    // D/E: packages are forbidden in category E tunnels only; B/D: category D and E.
    expect($resolver->mayPass('D/E', 'D'))->toBeTrue()
        ->and($resolver->mayPass('D/E', 'E'))->toBeFalse()
        ->and($resolver->mayPass('B/D', 'C'))->toBeTrue()
        ->and($resolver->mayPass('B/D', 'D'))->toBeFalse()
        ->and($resolver->mayPass('B', 'A'))->toBeTrue()
        ->and($resolver->mayPass('B', 'B'))->toBeFalse()
        ->and($resolver->mayPass('-', 'E'))->toBeTrue()
        ->and($resolver->mayPass(null, 'E'))->toBeTrue();
});

test('units that are a mass or a volume convert to the basis and counted units do not', function (): void {
    $units = new QuantityUnits;

    expect($units->resolve('kg')['factor'])->toBe(1.0)
        ->and($units->resolve('G')['factor'])->toBe(0.001)
        ->and($units->resolve('t')['factor'])->toBe(1000.0)
        ->and($units->resolve('LT')['basis']->value)->toBe('l')
        ->and($units->resolve('ml')['factor'])->toBe(0.001)
        ->and($units->resolve('PZ'))->toBeNull()
        ->and($units->resolve(null))->toBeNull();
});
