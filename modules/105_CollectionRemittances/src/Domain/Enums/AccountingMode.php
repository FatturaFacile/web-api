<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * How a remittance is booked: after collection, subject to collection (SBF), or factoring without / with recourse.
 */
enum AccountingMode: string
{
    use HasValues;

    case AFTER_COLLECTION = 'AFTER_COLLECTION';
    case SUBJECT_TO_COLLECTION = 'SUBJECT_TO_COLLECTION';
    case PRO_SOLUTO = 'PRO_SOLUTO';
    case PRO_SOLVENDO = 'PRO_SOLVENDO';

    /** Whether the bank advances money against the batch, so that a credit line is drawn. */
    public function drawsCreditLine(): bool
    {
        return $this !== self::AFTER_COLLECTION;
    }

    /** Whether the bank can return the receivable to the company (recourse). */
    public function hasRecourse(): bool
    {
        return $this !== self::PRO_SOLUTO;
    }
}
