<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Domain\Enums;

/** Where the return request came from: customer portal (Mod 042), e-commerce (Mod 087), POS (Mod 085) or the B2B back office. */
enum ReturnChannel: string
{
    case Portal = 'portal';
    case Ecommerce = 'ecommerce';
    case Pos = 'pos';
    case B2BCall = 'b2b_call';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
