<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Enums;

use Modules\NutritionPractice\Domain\Enums\Concerns\HasValues;

/**
 * Kind of billing document.
 */
enum BillingDocumentKind: string
{
    use HasValues;

    case QUOTE = 'quote';
    case INVOICE = 'invoice';
}
