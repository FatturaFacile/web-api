<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Enums;

use Modules\SupplierCatalog\Domain\Enums\Concerns\HasValues;

/**
 * File format of a supplier price list. `auto` is resolved by the format detector before the parsing starts.
 */
enum ImportFormat: string
{
    use HasValues;

    case AUTO = 'auto';
    case BMECAT_12 = 'bmecat_12';
    case BMECAT_2005 = 'bmecat_2005';
    case METEL = 'metel';
    case METEL_DISCOUNT = 'metel_discount';
    case ELDAS = 'eldas';
    case DATANORM_4 = 'datanorm_4';
    case DATANORM_5 = 'datanorm_5';
    case CSV_CUSTOM = 'csv_custom';

    public function isDiscountFile(): bool
    {
        return $this === self::METEL_DISCOUNT;
    }

    /**
     * Charset assumed when the file is not valid UTF-8 and the request does not name one.
     */
    public function legacyCharset(): string
    {
        return match ($this) {
            self::DATANORM_4, self::DATANORM_5 => 'CP850',
            default => 'Windows-1252',
        };
    }
}
