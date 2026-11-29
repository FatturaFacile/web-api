<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use Modules\PoolWellness\Domain\Enums\StandardProfile;

/**
 * Limits of the normative profiles (UNI 10637 classes, SIA 385/9) read from the vertical configuration.
 *
 * @phpstan-type Range array{min: float|null, max: float|null, ideal_min: float|null, ideal_max: float|null, critical_min: float|null, critical_max: float|null}
 */
final class StandardCatalog
{
    /**
     * @return array<string, Range>
     */
    public function ranges(StandardProfile $profile): array
    {
        /** @var array<string, Range> $ranges */
        $ranges = (array) config('pool_wellness.standards.'.$profile->value.'.ranges');

        return $ranges;
    }

    public function region(StandardProfile $profile): ?string
    {
        $region = config('pool_wellness.standards.'.$profile->value.'.region');

        return is_string($region) ? $region : null;
    }

    /**
     * @return array<string, array{region: string|null, ranges: array<string, Range>}>
     */
    public function all(): array
    {
        $all = [];

        foreach (StandardProfile::cases() as $profile) {
            $all[$profile->value] = ['region' => $this->region($profile), 'ranges' => $this->ranges($profile)];
        }

        return $all;
    }
}
