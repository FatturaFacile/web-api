<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Enums;

use Modules\AiGovernance\Domain\Enums\Concerns\HasValues;

/**
 * Kinds of personal data the gateway detects. The value is the prefix of the placeholder ([IBAN_1], [AVS_1], [PER_2]).
 */
enum PiiEntityType: string
{
    use HasValues;

    case IBAN = 'IBAN';
    case AVS = 'AVS';
    case UID = 'UID';
    case CF = 'CF';
    case PIVA = 'PIVA';
    case EMAIL = 'EMAIL';
    case PHONE = 'PHONE';
    case CARD = 'CARD';
    case DOB = 'DOB';
    case IP = 'IP';
    case ADDR = 'ADDR';
    case PER = 'PER';
    case ORG = 'ORG';

    /** Higher wins when two detections overlap. */
    public function priority(): int
    {
        return match ($this) {
            self::IBAN => 100,
            self::AVS, self::UID => 95,
            self::CF, self::EMAIL => 90,
            self::PIVA => 85,
            self::CARD => 80,
            self::PER, self::ORG => 70,
            self::IP, self::DOB => 60,
            self::PHONE => 50,
            self::ADDR => 40,
        };
    }

    /** Kept readable by the balanced mode: organisations, addresses, dates of birth and IP addresses are redacted only by the strict mode. */
    public function isRedactedWhenBalanced(): bool
    {
        return ! in_array($this, [self::ORG, self::ADDR, self::DOB, self::IP], true);
    }
}
