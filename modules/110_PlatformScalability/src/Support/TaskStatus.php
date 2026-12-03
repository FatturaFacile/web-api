<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support;

/**
 * Lifecycle of a background task. The labels shown to the user are the PLATFORM_SCALE.STATUS.* keys of the translation store.
 */
enum TaskStatus: string
{
    case Pending = 'pending';
    case Processing = 'processing';
    case Completed = 'completed';
    case Failed = 'failed';
    case Cancelled = 'cancelled';

    public function isFinal(): bool
    {
        return in_array($this, [self::Completed, self::Failed, self::Cancelled], true);
    }

    /**
     * @return list<string>
     */
    public static function activeValues(): array
    {
        return [self::Pending->value, self::Processing->value];
    }
}
