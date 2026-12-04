<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Services;

/**
 * Chemical / allergen compatibility between the residue of the previous load of a container and the product it is going to carry.
 * A container with residue may only carry the same hazard class again, and a product must declare every allergen that the residue can carry over.
 * A container without residue (never used, or decontaminated by a completed cycle) is compatible with everything.
 */
final class ContaminationPolicy
{
    public const string HAZARD_CLASS = 'HAZARD_CLASS_INCOMPATIBLE';

    public const string ALLERGEN_RESIDUE = 'ALLERGEN_RESIDUE';

    public const string FOOD_AFTER_NON_FOOD = 'FOOD_AFTER_NON_FOOD';

    /**
     * @param  list<string>  $residueAllergens
     * @param  list<string>  $newAllergens
     * @return string|null the code of the incompatibility, null when the container can carry the product
     */
    public function incompatibility(?string $residueHazard, array $residueAllergens, ?string $newHazard, array $newAllergens, bool $newIsFoodContact = false): ?string
    {
        $residueHazard = $this->normalize($residueHazard);
        $newHazard = $this->normalize($newHazard);
        $residueAllergens = $this->normalizeList($residueAllergens);
        $newAllergens = $this->normalizeList($newAllergens);

        if ($residueHazard === null && $residueAllergens === []) {
            return null;
        }

        if ($residueHazard !== null && $residueHazard !== 'FOOD' && $newIsFoodContact) {
            return self::FOOD_AFTER_NON_FOOD;
        }

        if ($residueHazard !== null && $newHazard !== $residueHazard) {
            return self::HAZARD_CLASS;
        }

        if (array_diff($residueAllergens, $newAllergens) !== []) {
            return self::ALLERGEN_RESIDUE;
        }

        return null;
    }

    private function normalize(?string $value): ?string
    {
        $value = $value === null ? '' : strtoupper(trim($value));

        return $value === '' ? null : $value;
    }

    /**
     * @param  list<string>  $values
     * @return list<string>
     */
    private function normalizeList(array $values): array
    {
        return array_values(array_unique(array_filter(array_map(fn (string $v): string => (string) $this->normalize($v), $values), static fn (string $v): bool => $v !== '')));
    }
}
