<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Enums;

use Modules\TaxPaymentCompliance\Domain\Enums\Concerns\HasValues;

enum F24Status: string
{
    use HasValues;

    case Draft = 'draft';
    case Validated = 'validated';
    case Exported = 'exported';
    case PaidReconciled = 'paid_reconciled';

    public function isEditable(): bool
    {
        return $this === self::Draft || $this === self::Validated;
    }
}
