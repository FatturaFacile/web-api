<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Domain\Enums;

/** What happens to the physical goods once the warehouse has inspected them. */
enum InspectionDisposition: string
{
    case RestockSellable = 'restock_sellable';
    case QuarantineRepair = 'quarantine_repair';
    case ScrapWriteOff = 'scrap_write_off';
    case ReturnToSupplier = 'return_to_supplier';

    /** Goods that physically enter a warehouse bay (sellable, quarantine or the supplier shipping bay). */
    public function entersStock(): bool
    {
        return $this !== self::ScrapWriteOff;
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
