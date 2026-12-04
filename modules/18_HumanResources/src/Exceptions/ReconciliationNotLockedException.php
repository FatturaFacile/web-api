<?php

declare(strict_types=1);

namespace Modules\HumanResources\Exceptions;

use Symfony\Component\HttpFoundation\Response;

/**
 * The reconciliation export needs a locked month. Rendered as 409.
 */
final class ReconciliationNotLockedException extends HumanResourcesException
{
    public static function forMonth(int $year, int $month): self
    {
        return new self(__('hr_reconciliation.not_locked', ['month' => sprintf('%02d/%d', $month, $year)]));
    }

    protected function status(): int
    {
        return Response::HTTP_CONFLICT;
    }
}
