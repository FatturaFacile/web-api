<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * State of the electronic fulfilment (Adempimento Unico MUI in Italy, Grundbuch and ZEFIX notification in Switzerland).
 */
enum MuiStatus: string
{
    use HasValues;

    case PENDING_GENERATION = 'pending_generation';
    case GENERATED = 'generated';
    case TRANSMITTED = 'transmitted';
    case REGISTERED = 'registered';
    case TRANSCRIBED_CLEAN = 'transcribed_clean';
    case REJECTED = 'rejected';

    /**
     * @return list<self>
     */
    public function next(): array
    {
        return match ($this) {
            self::PENDING_GENERATION => [self::GENERATED],
            self::GENERATED => [self::TRANSMITTED, self::GENERATED],
            self::TRANSMITTED => [self::REGISTERED, self::REJECTED],
            self::REGISTERED => [self::TRANSCRIBED_CLEAN, self::REJECTED],
            self::REJECTED => [self::GENERATED],
            self::TRANSCRIBED_CLEAN => [],
        };
    }

    public function canMoveTo(self $target): bool
    {
        return in_array($target, $this->next(), true);
    }
}
