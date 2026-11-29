<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Category of the deed. It decides the repertory series and whether the deed has a value that is taxed.
 */
enum DeedCategory: string
{
    use HasValues;

    case REAL_ESTATE_CONVEYANCE = 'real_estate_conveyance';
    case MORTGAGE_DEED = 'mortgage_deed';
    case CORPORATE_INCORPORATION = 'corporate_incorporation';
    case CORPORATE_MINUTES = 'corporate_minutes';
    case SHARE_TRANSFER = 'share_transfer';
    case SUCCESSION_WILL = 'succession_will';
    case DONATION = 'donation';
    case DIVISION = 'division';
    case PROTEST = 'protest';

    public function series(): RepertorySeries
    {
        return match ($this) {
            self::SUCCESSION_WILL => RepertorySeries::ULTIMA_VOLONTA,
            self::PROTEST => RepertorySeries::PROTESTI,
            default => RepertorySeries::ATTI_TRA_VIVI,
        };
    }

    /** A deed over real estate is taxed with the registration, mortgage and cadastral taxes. */
    public function isRealEstate(): bool
    {
        return in_array($this, [self::REAL_ESTATE_CONVEYANCE, self::DONATION, self::DIVISION], true);
    }

    /** A deed without a value of its own (will, protest, minutes) is paid a fixed fee. */
    public function isValueless(): bool
    {
        return in_array($this, [self::SUCCESSION_WILL, self::PROTEST, self::CORPORATE_MINUTES], true);
    }
}
