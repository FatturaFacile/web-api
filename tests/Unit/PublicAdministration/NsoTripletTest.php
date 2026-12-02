<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\ValueObjects\NsoTriplet;

it('uses the commessa of the order between hashes as the agreement code', function (): void {
    expect((new NsoTriplet('ORD-1', '2027-01-15', '0201:ABC123', 'COM-1'))->agreementCode())->toBe('#COM-1#');
});

it('does not delimit a commessa twice', function (): void {
    expect((new NsoTriplet('ORD-1', '2027-01-15', null, '#COM-1#'))->agreementCode())->toBe('#COM-1#');
});

it('falls back to the endpoint of the buyer when the order states no commessa', function (?string $commessa): void {
    expect((new NsoTriplet('ORD-1', '2027-01-15', '0201:ABC123', $commessa))->agreementCode())->toBe('#0201:ABC123#');
})->with([
    'null' => [null],
    'empty' => [''],
    'blank' => ['   '],
]);

it('has no agreement code when the order states neither a commessa nor an endpoint', function (): void {
    expect((new NsoTriplet('ORD-1', '2027-01-15', null))->agreementCode())->toBeNull()
        ->and((new NsoTriplet('ORD-1', '2027-01-15', ' '))->agreementCode())->toBeNull();
});

it('caps the agreement code at the 100 characters of the schema', function (): void {
    $code = (new NsoTriplet('ORD-1', '2027-01-15', null, str_repeat('X', 150)))->agreementCode();

    expect(mb_strlen((string) $code))->toBe(100)->and($code)->toStartWith('#X');
});

it('writes the compact form stored on the order', function (): void {
    expect((new NsoTriplet('ORD-1', '2027-01-15', '0201:ABC123', 'COM-1'))->toString())->toBe('ORD-1|2027-01-15|#COM-1#')
        ->and((new NsoTriplet('ORD-1', '2027-01-15', null))->toString())->toBe('ORD-1|2027-01-15|');
});
