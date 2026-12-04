<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum ContractAgreementStatus: string
{
    case Draft = 'Draft';
    case InNegotiation = 'InNegotiation';
    case PendingSignature = 'PendingSignature';
    case Active = 'Active';
    case NoticeGiven = 'NoticeGiven';
    case Expired = 'Expired';
    case Terminated = 'Terminated';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.STATUS.'.$this->value;
    }

    public function isInForce(): bool
    {
        return $this === self::Active;
    }
}
