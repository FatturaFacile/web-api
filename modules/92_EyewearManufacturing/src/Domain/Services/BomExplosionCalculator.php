<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Services;

use Modules\EyewearManufacturing\Domain\Enums\BomComponentType;

/**
 * Explodes the parametric bill of materials of a frame. A rule may be neutral (every colorway and caliber of the model) or mapped to a
 * colorway and / or a caliber; the most specific rule wins for the components a frame has only once (the front sheet and the galvanic
 * finish), and per component code for the others. The sheet material is divided by the nesting / blanking yield.
 *
 * @phpstan-type Rule array{id?: string, colorway_id: string|null, caliber_id: string|null, component_type: string, component_code: string, description?: string|null, thickness_mm: float|string|null, quantity_per_unit: float|string, yield_factor: float|string, unit: string, galvanic_finish?: string|null, stock_on_hand: int|null}
 */
final class BomExplosionCalculator
{
    /** @var list<string> */
    private const array SINGLE = ['ACETATE_SHEET', 'GALVANIC_FINISH'];

    /**
     * The rules that apply to one colorway and caliber.
     *
     * @param  list<Rule>  $rules
     * @return list<Rule>
     */
    public function applicable(array $rules, string $colorwayId, string $caliberId): array
    {
        $best = [];

        foreach ($rules as $rule) {
            if (($rule['colorway_id'] !== null && $rule['colorway_id'] !== $colorwayId) || ($rule['caliber_id'] !== null && $rule['caliber_id'] !== $caliberId)) {
                continue;
            }

            $specificity = ($rule['colorway_id'] !== null ? 2 : 0) + ($rule['caliber_id'] !== null ? 1 : 0);
            $key = in_array($rule['component_type'], self::SINGLE, true) ? $rule['component_type'] : $rule['component_type'].'|'.$rule['component_code'];

            if (! isset($best[$key]) || $specificity > $best[$key]['specificity']) {
                $best[$key] = ['specificity' => $specificity, 'rules' => [$rule]];
            } elseif ($specificity === $best[$key]['specificity'] && in_array($rule['component_type'], self::SINGLE, true) === false) {
                $best[$key]['rules'][] = $rule;
            }
        }

        return array_merge(...array_map(static fn (array $entry): array => $entry['rules'], array_values($best)) ?: [[]]);
    }

    /**
     * Requirements of the production of a quantity of finished frames.
     *
     * @param  list<Rule>  $rules  the applicable rules
     * @return list<array{component_type: string, component_code: string, description: string|null, thickness_mm: float|null, unit: string, galvanic_finish: string|null, required: int, available: int|null, shortfall: int}>
     */
    public function requirements(array $rules, int $quantity): array
    {
        $rows = [];

        foreach ($rules as $rule) {
            $yield = max(0.01, min(1.0, (float) $rule['yield_factor']));
            $perUnit = (float) $rule['quantity_per_unit'];
            $required = (int) ceil(round($quantity * $perUnit / $yield, 6));
            $available = $rule['stock_on_hand'];

            $rows[] = [
                'component_type' => (string) $rule['component_type'],
                'component_code' => (string) $rule['component_code'],
                'description' => $rule['description'] ?? null,
                'thickness_mm' => $rule['thickness_mm'] === null ? null : (float) $rule['thickness_mm'],
                'unit' => (string) $rule['unit'],
                'galvanic_finish' => $rule['galvanic_finish'] ?? null,
                'required' => $required,
                'available' => $available,
                'shortfall' => $available === null ? 0 : max(0, $required - $available),
            ];
        }

        return $rows;
    }

    public function isSheet(string $componentType): bool
    {
        return BomComponentType::tryFrom($componentType)?->isSheet() === true;
    }
}
