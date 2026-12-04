<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Domain\Enums;

enum BulkFieldType: string
{
    case String = 'string';
    case Integer = 'integer';
    case Decimal = 'decimal';
    case Boolean = 'boolean';
    case Date = 'date';
    case Enum = 'enum';
    case Email = 'email';
    case Iban = 'iban';
    case Vat = 'vat';
    case FiscalCode = 'fiscal_code';
    case Phone = 'phone';
    case PostalCode = 'postal_code';
    case Lookup = 'lookup';

    public function isNumeric(): bool
    {
        return $this === self::Integer || $this === self::Decimal;
    }
}
