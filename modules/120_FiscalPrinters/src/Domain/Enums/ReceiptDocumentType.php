<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Enums;

enum ReceiptDocumentType: string
{
    case SaleReceipt = 'SaleReceipt';
    case VoidReceipt = 'VoidReceipt';
    case ReturnReceipt = 'ReturnReceipt';

    public function isReversal(): bool
    {
        return $this !== self::SaleReceipt;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
