<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Services;

use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\RegionCode;

/**
 * The sovereignty rules of a route. Confidential and restricted (HR, health, legal) data may only go to a model that runs on infrastructure of the
 * company, or to a Swiss or EU deployment with zero data retention. Every other class still has to respect the regions the tenant allows and, when the
 * tenant enforces it, zero data retention on cloud routes.
 */
final class SovereigntyRule
{
    /**
     * @param  list<string>  $allowedRegions  tenant policy list: CH, EU and/or GLOBAL (GLOBAL also opens the US region)
     */
    public static function allows(
        DataSensitivityClass $class,
        bool $sovereignLocal,
        RegionCode $region,
        bool $zeroDataRetention,
        array $allowedRegions = ['CH', 'EU'],
        bool $zeroDataRetentionEnforced = false,
    ): bool {
        if ($sovereignLocal) {
            return true;
        }

        if ($class->requiresSovereignRoute() && (! in_array($region, [RegionCode::CH, RegionCode::EU], true) || ! $zeroDataRetention)) {
            return false;
        }

        if ($zeroDataRetentionEnforced && ! $zeroDataRetention) {
            return false;
        }

        return in_array($region->policyKey(), $allowedRegions, true) || in_array('GLOBAL', $allowedRegions, true);
    }
}
