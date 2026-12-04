<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services\Views;

use Modules\AssetManagement\Models\FixedAsset;
use Modules\AssetManagement\Models\MaintenancePlan;
use Modules\QualityMaintenance\Models\PlanExtension;

/**
 * A maintenance plan of the asset module merged with its extension, the asset it belongs to and the latest reading of its meter.
 */
final readonly class MaintenancePlanView
{
    public function __construct(
        public MaintenancePlan $plan,
        public ?PlanExtension $extension,
        public ?FixedAsset $asset,
        public ?string $currentMeter,
        public bool $hasOpenWorkOrder,
    ) {}
}
