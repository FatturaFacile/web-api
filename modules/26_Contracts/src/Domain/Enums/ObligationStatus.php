<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum ObligationStatus: string
{
    case Pending = 'Pending';
    case InProgress = 'InProgress';
    case Completed = 'Completed';
    case Overdue = 'Overdue';
    case Waived = 'Waived';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.OBLIGATION_STATUS.'.$this->value;
    }
}
