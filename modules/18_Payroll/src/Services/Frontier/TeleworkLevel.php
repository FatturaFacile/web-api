<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

/**
 * How close a worker is to the 25 % teleworking threshold of the IT-CH agreement.
 */
enum TeleworkLevel: string
{
    case Ok = 'ok';
    case Warning = 'warning';
    case Critical = 'critical';
    case Breach = 'breach';

    public function severity(): int
    {
        return match ($this) {
            self::Ok => 0,
            self::Warning => 1,
            self::Critical => 2,
            self::Breach => 3,
        };
    }
}
