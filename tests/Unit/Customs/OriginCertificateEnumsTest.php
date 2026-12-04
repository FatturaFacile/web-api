<?php

declare(strict_types=1);

use Modules\Customs\Enums\OriginCertificateStatus;
use Modules\Customs\Enums\OriginCertificateType;
use Modules\Customs\Enums\OriginCriterion;
use Modules\Customs\Models\CustomsOriginCertificate;
use Modules\Customs\Services\OriginCertificateService;

it('maps every certificate type to the proof code of the agreement catalog', function (): void {
    expect(OriginCertificateType::Eur1->proofCode())->toBe('EUR1')
        ->and(OriginCertificateType::EurMed->proofCode())->toBe('EUR_MED')
        ->and(OriginCertificateType::Atr->proofCode())->toBe('ATR')
        ->and(OriginCertificateType::values())->toBe(['eur1', 'eur_med', 'atr']);
});

it('prefixes the numbers of the certificates by type', function (): void {
    expect(OriginCertificateType::Eur1->numberPrefix())->toBe('EUR1')
        ->and(OriginCertificateType::EurMed->numberPrefix())->toBe('EURMED')
        ->and(OriginCertificateType::Atr->numberPrefix())->toBe('ATR');
});

it('covers the A.TR by the customs union with Turkey only', function (): void {
    expect(OriginCertificateType::Atr->coveredByCustomsUnion('TR'))->toBeTrue()
        ->and(OriginCertificateType::Atr->coveredByCustomsUnion('IT'))->toBeFalse()
        ->and(OriginCertificateType::Eur1->coveredByCustomsUnion('TR'))->toBeFalse()
        ->and(OriginCertificateType::EurMed->coveredByCustomsUnion('TR'))->toBeFalse();
});

it('lists the statuses and the origin criteria of the movement certificate', function (): void {
    expect(OriginCertificateStatus::values())->toBe(['issued', 'cancelled', 'replaced'])
        ->and(OriginCriterion::values())->toBe(['P', 'W', 'Q', 'Y', 'X']);
});

it('keeps the validity of a certificate at four months', function (): void {
    expect(OriginCertificateService::ValidityMonths)->toBe(4);
});

it('tells a valid certificate from a cancelled or an expired one', function (): void {
    $this->travelTo('2028-12-10 10:00:00');
    $make = static fn (string $status, string $until): CustomsOriginCertificate => new CustomsOriginCertificate(['status' => $status, 'valid_until' => $until]);

    expect($make('issued', '2028-12-10')->isIssued())->toBeTrue()
        ->and($make('issued', '2028-12-10')->isExpired())->toBeFalse()
        ->and($make('issued', '2028-12-09')->isExpired())->toBeTrue()
        ->and($make('cancelled', '2028-12-09')->isExpired())->toBeFalse()
        ->and($make('replaced', '2030-01-01')->isIssued())->toBeFalse();
});
