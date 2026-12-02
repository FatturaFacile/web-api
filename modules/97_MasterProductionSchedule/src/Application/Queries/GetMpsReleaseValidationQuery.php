<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Application\Queries;

/**
 * Pre-release check of a horizon: negative PAB, safety stock breaches, RCCP overloads and the buckets that would be released.
 */
final readonly class GetMpsReleaseValidationQuery
{
    /**
     * @param  list<string>  $scheduleIds  limits the check to some items (all of the horizon when empty)
     */
    public function __construct(public string $tenantId, public string $horizonId, public array $scheduleIds = []) {}
}
