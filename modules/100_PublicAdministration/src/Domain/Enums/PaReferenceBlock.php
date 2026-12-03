<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * FatturaPA reference block (section 2.1.2 - 2.1.6) that carries the CIG / CUP and the order data of a public administration invoice.
 */
enum PaReferenceBlock: string
{
    case Order = 'order';
    case Contract = 'contract';
    case Convention = 'convention';
    case Receipt = 'receipt';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
