<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use Modules\PackagingCompliance\Domain\Enums\PackagingLevel;
use Modules\PackagingCompliance\Domain\Enums\PackagingMaterial;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingLevelSpec;
use Modules\PackagingCompliance\Domain\ValueObjects\PackagingProfile;
use Modules\PackagingCompliance\Models\ProductPackagingSpec;

/**
 * Loads the packaging profiles of products as domain value objects.
 */
final class PackagingProfileLoader
{
    /**
     * @param  list<string>  $productIds
     * @return array<string, PackagingProfile> profile by product id (products without a profile are absent)
     */
    public function forProducts(array $productIds): array
    {
        $productIds = array_values(array_unique(array_filter($productIds)));

        if ($productIds === []) {
            return [];
        }

        $profiles = [];

        foreach (ProductPackagingSpec::query()->whereIn('product_id', $productIds)->get()->groupBy('product_id') as $productId => $specs) {
            $profiles[(string) $productId] = $this->profileOf($specs->all());
        }

        return $profiles;
    }

    /**
     * @param  list<ProductPackagingSpec>  $specs
     */
    public function profileOf(array $specs): PackagingProfile
    {
        return new PackagingProfile(array_map(fn (ProductPackagingSpec $spec): PackagingLevelSpec => $this->specOf($spec), $specs));
    }

    /**
     * Builds a level spec from a raw payload (an unsaved level of the product screen).
     *
     * @param  array<string, mixed>  $data
     */
    public function specFromArray(array $data): PackagingLevelSpec
    {
        return new PackagingLevelSpec(
            PackagingLevel::from((string) $data['level']),
            PackagingMaterial::tryFrom((string) ($data['material'] ?? 'NONE')) ?? PackagingMaterial::None,
            max(1, (int) ($data['units_per_package'] ?? 1)),
            (string) ($data['packaging_unit_weight_kg'] ?? '0'),
            isset($data['returnable_container_type_id']) ? (string) $data['returnable_container_type_id'] : null,
            isset($data['swico_sens_tariff_code_ch']) ? (string) $data['swico_sens_tariff_code_ch'] : null,
            isset($data['inobat_battery_category_ch']) ? (string) $data['inobat_battery_category_ch'] : null,
            isset($data['vetroswiss_prs_code_ch']) ? (string) $data['vetroswiss_prs_code_ch'] : null,
            isset($data['battery_weight_kg']) ? (string) $data['battery_weight_kg'] : null,
            isset($data['units_subject_to_vrg']) ? (int) $data['units_subject_to_vrg'] : null,
            (bool) ($data['conai_paid_upstream'] ?? false),
        );
    }

    private function specOf(ProductPackagingSpec $spec): PackagingLevelSpec
    {
        return new PackagingLevelSpec(
            PackagingLevel::from($spec->level),
            PackagingMaterial::tryFrom($spec->material) ?? PackagingMaterial::None,
            max(1, $spec->units_per_package),
            (string) $spec->packaging_unit_weight_kg,
            $spec->returnable_container_type_id,
            $spec->swico_sens_tariff_code_ch,
            $spec->inobat_battery_category_ch,
            $spec->vetroswiss_prs_code_ch,
            $spec->battery_weight_kg === null ? null : (string) $spec->battery_weight_kg,
            $spec->units_subject_to_vrg,
            $spec->conai_paid_upstream,
        );
    }
}
