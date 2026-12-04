<?php

declare(strict_types=1);

namespace Modules\Observability\Domain\Enums;

/**
 * The core service components of the public status page and the SLO report.
 */
enum StatusComponent: string
{
    case CoreApi = 'core_api';
    case ElectronicInvoicing = 'electronic_invoicing';
    case Authentication = 'authentication';
    case BackgroundWorkers = 'background_workers';
    case Database = 'database';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
