<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Services\Views;

use Modules\AssetManagement\Models\FixedAsset;
use Modules\QualityMaintenance\Models\PlantAssetProfile;

/**
 * A fixed asset with its plant profile (defaults when it has none) and, in the tree view, its children.
 */
final class PlantAssetView
{
    /**
     * @param  list<self>  $children
     */
    public function __construct(
        public readonly FixedAsset $asset,
        public readonly ?PlantAssetProfile $profile,
        public readonly int $openWorkOrders = 0,
        public array $children = [],
    ) {}
}
