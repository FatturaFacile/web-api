<?php

declare(strict_types=1);

use Modules\ArubaEInvoicing\Domain\Enums\ArubaEnvironment;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaInvoiceStatus;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaNotificationType;

test('every numeric status code of Aruba maps back to its status', function (): void {
    foreach (ArubaInvoiceStatus::cases() as $status) {
        if ($status->code() !== null) {
            expect(ArubaInvoiceStatus::fromCode($status->code()))->toBe($status);
        }
    }

    expect(ArubaInvoiceStatus::fromCode(null))->toBe(ArubaInvoiceStatus::Processing)->and(ArubaInvoiceStatus::fromCode(99))->toBe(ArubaInvoiceStatus::Processing);
});

test('the status text of Aruba is mapped regardless of case and spaces', function (string $text, ArubaInvoiceStatus $expected): void {
    expect(ArubaInvoiceStatus::fromAruba('  '.strtoupper($text).' '))->toBe($expected);
})->with([
    ['Presa in carico', ArubaInvoiceStatus::Processing],
    ['Errore elaborazione', ArubaInvoiceStatus::ProcessingError],
    ['Inviata', ArubaInvoiceStatus::Sent],
    ['Scartata', ArubaInvoiceStatus::Rejected],
    ['Non consegnata', ArubaInvoiceStatus::NotDelivered],
    ['Recapito impossibile', ArubaInvoiceStatus::UndeliverableAddress],
    ['Consegnata', ArubaInvoiceStatus::Delivered],
    ['Accettata', ArubaInvoiceStatus::Accepted],
    ['Rifiutata', ArubaInvoiceStatus::Refused],
    ['Decorrenza termini', ArubaInvoiceStatus::DeadlineExpired],
    ['Ricevuta', ArubaInvoiceStatus::Received],
]);

test('the numeric code wins over the text and an unknown text falls back to processing', function (): void {
    expect(ArubaInvoiceStatus::fromAruba('Inviata', 7))->toBe(ArubaInvoiceStatus::Delivered)->and(ArubaInvoiceStatus::fromAruba('???'))->toBe(ArubaInvoiceStatus::Processing);
});

test('the states that the invoice engine knows are translated to its events', function (): void {
    expect(ArubaInvoiceStatus::Delivered->engineEvent())->toBe('RC')
        ->and(ArubaInvoiceStatus::Rejected->engineEvent())->toBe('NS')
        ->and(ArubaInvoiceStatus::Accepted->engineEvent())->toBe('NEC1')
        ->and(ArubaInvoiceStatus::Refused->engineEvent())->toBe('NEC2')
        ->and(ArubaInvoiceStatus::Sent->engineEvent())->toBeNull();
});

test('final states are the ones where no further notification is expected', function (): void {
    expect(ArubaInvoiceStatus::Accepted->isFinal())->toBeTrue()
        ->and(ArubaInvoiceStatus::Rejected->isFinal())->toBeTrue()
        ->and(ArubaInvoiceStatus::Processing->isFinal())->toBeFalse()
        ->and(ArubaInvoiceStatus::Delivered->isFinal())->toBeFalse();
});

test('the buyer outcome notifications are recognised under their different names', function (string $raw, ?string $outcome): void {
    [$type, $code] = ArubaNotificationType::parse($raw);

    expect($type)->toBe(ArubaNotificationType::NE)->and($code)->toBe($outcome);
})->with([['NE_EC01', 'EC01'], ['nec1', 'EC01'], ['NE_EC02', 'EC02'], ['NEC2', 'EC02']]);

test('the other notification types are parsed as they are and an unknown one gives null', function (): void {
    expect(ArubaNotificationType::parse('rc'))->toBe([ArubaNotificationType::RC, null])
        ->and(ArubaNotificationType::parse('XX'))->toBe([null, null])
        ->and(ArubaNotificationType::parse(null))->toBe([null, null]);
});

test('the demo and production environments point to the documented hosts', function (): void {
    expect(ArubaEnvironment::Demo->authUrl())->toBe('https://demoauth.fatturazioneelettronica.aruba.it')
        ->and(ArubaEnvironment::Demo->wsUrl())->toBe('https://demows.fatturazioneelettronica.aruba.it')
        ->and(ArubaEnvironment::Production->authUrl())->toBe('https://auth.fatturazioneelettronica.aruba.it')
        ->and(ArubaEnvironment::Production->wsUrl())->toBe('https://ws.fatturazioneelettronica.aruba.it')
        ->and(ArubaEnvironment::Demo->hasSimulator())->toBeTrue()
        ->and(ArubaEnvironment::Production->hasSimulator())->toBeFalse();
});
