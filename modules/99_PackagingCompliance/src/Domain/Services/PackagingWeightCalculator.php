<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Services;

use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\LevelWeight;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;

/**
 * Counts the packages of every level for a quantity of product and weighs them. The units per package of a level are the units of the level below it: the
 * sale units of a primary package, the primary packages of a carton, the cartons of a pallet. Packages are whole: a partly filled one counts as one.
 */
final class PackagingWeightCalculator
{
    /**
     * @return list<LevelWeight> one entry per level of the profile, primary first
     */
    public function breakdown(PackagingProfile $profile, string $quantity): array
    {
        $result = [];
        $below = Dec::isPositive($quantity) ? $quantity : '0';

        foreach ($profile->ordered() as $spec) {
            $perPackage = (string) max(1, $spec->unitsPerPackage);
            $packages = Dec::isPositive($below) ? Dec::ceil(Dec::div($below, $perPackage)) : '0';

            $result[] = new LevelWeight(
                $spec->level,
                $spec->material,
                $packages,
                Dec::mul($packages, $spec->unitWeightKg),
                $spec,
            );

            $below = $packages;
        }

        return $result;
    }

    /**
     * The total weight of the packaging of a quantity of product, by material value.
     *
     * @return array<string, string> material => kg
     */
    public function weightByMaterial(PackagingProfile $profile, string $quantity): array
    {
        $weights = [];

        foreach ($this->breakdown($profile, $quantity) as $level) {
            $weights[$level->material->value] = Dec::add($weights[$level->material->value] ?? '0', $level->weightKg);
        }

        return $weights;
    }
}
