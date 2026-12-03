<?php

declare(strict_types=1);

namespace Modules\HumanResources\Exceptions;

/**
 * The payroll month cannot be locked: blocking anomalies remain and no acknowledged override reason was given. Rendered as 422.
 */
final class ReconciliationBlockedException extends HumanResourcesException
{
    /**
     * @param  int  $blocking  the number of blocking anomalies
     * @param  int  $minimumReasonLength  the shortest accepted override reason
     */
    public static function forAnomalies(int $blocking, int $minimumReasonLength): self
    {
        return new self(__('hr_reconciliation.blocked', ['count' => $blocking, 'min' => $minimumReasonLength]));
    }
}
