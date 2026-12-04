<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\Enums;

enum BudgetCurrency: string
{
    case CHF = 'CHF';
    case EUR = 'EUR';
    case USD = 'USD';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
