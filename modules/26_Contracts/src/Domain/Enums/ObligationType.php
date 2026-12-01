<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum ObligationType: string
{
    case Deliverable = 'Deliverable';
    case InsuranceCertificateRenewal = 'InsuranceCertificateRenewal';
    case PriceReview = 'PriceReview';
    case AuditRight = 'AuditRight';
    case MinimumVolumeCommitment = 'MinimumVolumeCommitment';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.OBLIGATION_TYPE.'.$this->value;
    }
}
