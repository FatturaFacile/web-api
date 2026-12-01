<?php

declare(strict_types=1);

namespace Modules\Projects\Services\Timesheets;

use Modules\Projects\Contracts\LineManagerResolverInterface;

/**
 * Default binding without an organisation chart: the managers of the company approve weekly timesheets.
 */
final class NullLineManagerResolver implements LineManagerResolverInterface
{
    public function lineManagerUserId(string $employeeUserId): ?string
    {
        return null;
    }
}
