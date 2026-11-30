<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Carbon\CarbonInterface;
use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Coverage state of a hardware warranty or a software maintenance date, as of a day: none (no date), valid, expiring (inside the alert window) or expired.
 */
enum WarrantyState: string
{
    use HasValues;

    case NONE = 'none';
    case VALID = 'valid';
    case EXPIRING = 'expiring';
    case EXPIRED = 'expired';

    public static function of(?CarbonInterface $expiresOn, CarbonInterface $today, int $windowDays): self
    {
        if ($expiresOn === null) {
            return self::NONE;
        }

        $day = $today->startOfDay();
        $end = $expiresOn->startOfDay();

        return match (true) {
            $end->lessThan($day) => self::EXPIRED,
            $end->lessThanOrEqualTo($day->addDays($windowDays)) => self::EXPIRING,
            default => self::VALID,
        };
    }

    /**
     * The worse of two states (expired > expiring > valid > none), for an asset with both a warranty and a maintenance date.
     */
    public function worst(self $other): self
    {
        $rank = static fn (self $state): int => match ($state) {
            self::EXPIRED => 3,
            self::EXPIRING => 2,
            self::VALID => 1,
            self::NONE => 0,
        };

        return $rank($other) > $rank($this) ? $other : $this;
    }
}
