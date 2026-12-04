<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Enums;

enum MessageCategory: string
{
    case Utility = 'utility';
    case Authentication = 'authentication';
    case Marketing = 'marketing';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /** Utility and authentication messages are transactional: they need no marketing opt-in. */
    public function isTransactional(): bool
    {
        return $this !== self::Marketing;
    }
}
