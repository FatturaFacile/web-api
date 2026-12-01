<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Enums;

use Modules\SupplierCatalog\Domain\Enums\Concerns\HasValues;

enum ImportStatus: string
{
    use HasValues;

    case PENDING = 'pending';
    case VALIDATING = 'validating';
    case PARSING = 'parsing';
    case DIFF_ANALYZING = 'diff_analyzing';
    case COMPLETED = 'completed';
    case FAILED = 'failed';

    public function isFinal(): bool
    {
        return $this === self::COMPLETED || $this === self::FAILED;
    }
}
