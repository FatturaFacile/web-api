<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a configuration item: commissioned, in repair, stored as a spare, retired (final).
 */
enum AssetStatus: string
{
    use HasValues;

    case ACTIVE = 'active';
    case IN_REPAIR = 'in_repair';
    case STORED = 'stored';
    case RETIRED = 'retired';

    public function canTransitionTo(self $target): bool
    {
        if ($target === $this) {
            return false;
        }

        return match ($this) {
            self::ACTIVE => true,
            self::IN_REPAIR => in_array($target, [self::ACTIVE, self::STORED, self::RETIRED], true),
            self::STORED => in_array($target, [self::ACTIVE, self::RETIRED], true),
            self::RETIRED => false,
        };
    }
}
