<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Services;

use Modules\MasterProductionSchedule\Domain\Enums\TimeFenceZone;
use Modules\MasterProductionSchedule\Domain\Exceptions\TimeFenceViolationException;

/**
 * Rules of a manual edit against the time fences. A frozen bucket (inside the frozen fence, locked by management or already
 * released to MRP) only accepts an edit that carries the explicit management override and an audit note; a slushy bucket
 * accepts the edit but returns a warning that capacity and material need a check; a liquid bucket is free.
 */
final class TimeFenceGovernance
{
    public const string WarningSlushyZone = 'slushy_zone_capacity_check';

    public const string WarningManagementOverride = 'frozen_zone_management_override';

    /**
     * @return list<string> the warning codes of an allowed edit
     *
     * @throws TimeFenceViolationException
     */
    public function assertEditable(TimeFenceZone $zone, bool $locked, bool $released, bool $managementOverride, ?string $note): array
    {
        $frozen = $zone === TimeFenceZone::Frozen || $locked || $released;
        if ($frozen) {
            if (! $managementOverride) {
                throw new TimeFenceViolationException($released ? 'The bucket was released to MRP; a management override is required to change it.' : 'The bucket is frozen; a management override is required to change it.');
            }
            if ($note === null || trim($note) === '') {
                throw new TimeFenceViolationException('A management override needs an audit note explaining the change.');
            }

            return [self::WarningManagementOverride];
        }

        return $zone === TimeFenceZone::Slushy ? [self::WarningSlushyZone] : [];
    }
}
