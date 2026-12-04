<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Enums;

enum InvocationStatus: string
{
    case Success = 'Success';
    case DegradedLocal = 'DegradedLocal';
    case FallbackSuccess = 'FallbackSuccess';
    case BlockedBudget = 'BlockedBudget';
    case BlockedResidency = 'BlockedResidency';
    case Failed = 'Failed';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
