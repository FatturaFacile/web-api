<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * What a missing, rejected or expired document of a requirement means: BLOCKING stops purchase orders and supplier
 * payments, WARNING only shows in the dossier and in the alerts.
 */
enum Criticality: string
{
    case Blocking = 'BLOCKING';
    case Warning = 'WARNING';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
