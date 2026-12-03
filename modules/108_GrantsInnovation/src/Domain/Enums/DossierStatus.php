<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Domain\Enums;

/**
 * Lifecycle of a Transizione 5.0 dossier.
 */
enum DossierStatus: string
{
    case Draft = 'draft';
    case ExAnte = 'ex_ante';
    case Active = 'active';
    case Closed = 'closed';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
