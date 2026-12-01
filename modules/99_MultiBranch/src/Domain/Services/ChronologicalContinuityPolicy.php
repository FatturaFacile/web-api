<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Services;

use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;

/**
 * Strict chronological continuity of a sectional register: a document may not be dated before the last one issued in the same sequence (Art. 21 DPR 633/72:
 * the numbering is progressive and the dates follow it). Dates are ISO strings (Y-m-d), which compare correctly as text.
 */
final class ChronologicalContinuityPolicy
{
    /**
     * @throws MultiBranchRuleViolation
     */
    public static function assert(bool $strict, ?string $lastIssuedDate, string $documentDate, string $lastNumber, int $fiscalYear): void
    {
        if ((int) substr($documentDate, 0, 4) !== $fiscalYear) {
            throw MultiBranchRuleViolation::because('document_date_outside_fiscal_year', ['date' => $documentDate, 'year' => $fiscalYear]);
        }

        if ($strict && $lastIssuedDate !== null && $documentDate < $lastIssuedDate) {
            throw MultiBranchRuleViolation::because('chronological_order_violated', ['date' => $documentDate, 'last_date' => $lastIssuedDate, 'last_number' => $lastNumber], 409);
        }
    }
}
