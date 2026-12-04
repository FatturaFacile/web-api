<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a tire set in the hotel:
 * checked_in -> picking_requested -> prepared_for_bay -> checked_out, with a way back to the rack (a cancelled picking) and the disposal of a set that is
 * not collected. Checked out and disposed are final. The transitions are enforced here, never in a controller.
 */
enum DepositStatus: string
{
    use HasValues;

    case CHECKED_IN = 'checked_in';
    case PICKING_REQUESTED = 'picking_requested';
    case PREPARED_FOR_BAY = 'prepared_for_bay';
    case CHECKED_OUT = 'checked_out';
    case DISPOSED = 'disposed';

    /**
     * @return list<self>
     */
    public function allowedTransitions(): array
    {
        return match ($this) {
            self::CHECKED_IN => [self::PICKING_REQUESTED, self::DISPOSED],
            self::PICKING_REQUESTED => [self::PREPARED_FOR_BAY, self::CHECKED_IN],
            self::PREPARED_FOR_BAY => [self::CHECKED_OUT, self::CHECKED_IN],
            self::CHECKED_OUT, self::DISPOSED => [],
        };
    }

    public function canTransitionTo(self $target): bool
    {
        return in_array($target, $this->allowedTransitions(), true);
    }

    /**
     * Whether the set is physically in the warehouse and occupies a bin.
     */
    public function occupiesBin(): bool
    {
        return in_array($this, [self::CHECKED_IN, self::PICKING_REQUESTED, self::PREPARED_FOR_BAY], true);
    }

    /**
     * @return list<string>
     */
    public static function occupyingValues(): array
    {
        return array_map(static fn (self $case): string => $case->value, array_values(array_filter(self::cases(), static fn (self $case): bool => $case->occupiesBin())));
    }
}
