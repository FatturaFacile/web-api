<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Domain\Services;

use InvalidArgumentException;

/**
 * Pure arithmetic of the meal plans: nutrients of a quantity of food, aggregation per meal, per day and per week, the isocaloric substitution (the
 * grams of an alternative food that give the same energy, or the same amount of the dominant macronutrient) and the weekly shopping list.
 * Energy factors: protein and carbohydrate 4 kcal/g, fat 9 kcal/g.
 */
final class MealPlanMath
{
    private const array NUTRIENTS = ['kcal', 'proteins_g', 'carbs_g', 'fats_g', 'fiber_g'];

    /**
     * Nutrients of a quantity of a food described per 100 g.
     *
     * @param  array{kcal_per_100g: float|int|string, proteins_per_100g?: float|int|string, carbs_per_100g?: float|int|string, fats_per_100g?: float|int|string, fiber_per_100g?: float|int|string}  $per100
     * @return array{kcal: float, proteins_g: float, carbs_g: float, fats_g: float, fiber_g: float}
     */
    public function nutrients(array $per100, float $grams): array
    {
        $factor = $grams / 100;

        return [
            'kcal' => round((float) $per100['kcal_per_100g'] * $factor, 1),
            'proteins_g' => round((float) ($per100['proteins_per_100g'] ?? 0) * $factor, 1),
            'carbs_g' => round((float) ($per100['carbs_per_100g'] ?? 0) * $factor, 1),
            'fats_g' => round((float) ($per100['fats_per_100g'] ?? 0) * $factor, 1),
            'fiber_g' => round((float) ($per100['fiber_per_100g'] ?? 0) * $factor, 1),
        ];
    }

    /**
     * Totals per meal slot and per day (1 = Monday ... 7 = Sunday), the weekly total and the daily average over the days that have at least one item.
     *
     * @param  list<array<string, mixed>>  $items  day_of_week, meal_slot and the five nutrients
     * @return array{days: array<int, array{slots: array<string, array<string, float>>, totals: array<string, float>}>, weekly_total: array<string, float>, daily_average: array<string, float>, days_with_items: int}
     */
    public function aggregate(array $items): array
    {
        $days = [];
        $weekly = $this->zero();

        foreach ($items as $item) {
            $day = (int) $item['day_of_week'];
            $slot = (string) $item['meal_slot'];
            $days[$day]['slots'][$slot] = $this->add($days[$day]['slots'][$slot] ?? $this->zero(), $item);
            $days[$day]['totals'] = $this->add($days[$day]['totals'] ?? $this->zero(), $item);
            $weekly = $this->add($weekly, $item);
        }

        ksort($days);
        $count = count($days);
        $average = $this->zero();

        foreach (self::NUTRIENTS as $key) {
            $average[$key] = $count === 0 ? 0.0 : round($weekly[$key] / $count, 1);
        }

        return ['days' => $days, 'weekly_total' => $weekly, 'daily_average' => $average, 'days_with_items' => $count];
    }

    /**
     * Energy share of protein, carbohydrate and fat of a total (percent of the energy of the three macronutrients).
     *
     * @param  array<string, float>  $totals
     * @return array{proteins_pct: float, carbs_pct: float, fats_pct: float}
     */
    public function macroSplit(array $totals): array
    {
        $protein = ($totals['proteins_g'] ?? 0) * 4;
        $carbs = ($totals['carbs_g'] ?? 0) * 4;
        $fats = ($totals['fats_g'] ?? 0) * 9;
        $sum = $protein + $carbs + $fats;

        if ($sum <= 0) {
            return ['proteins_pct' => 0.0, 'carbs_pct' => 0.0, 'fats_pct' => 0.0];
        }

        return ['proteins_pct' => round($protein / $sum * 100, 1), 'carbs_pct' => round($carbs / $sum * 100, 1), 'fats_pct' => round($fats / $sum * 100, 1)];
    }

    /**
     * The macronutrient that gives most of the energy of a food item.
     *
     * @param  array<string, mixed>  $item
     */
    public function dominantMacro(array $item): string
    {
        $energy = ['proteins_g' => (float) ($item['proteins_g'] ?? 0) * 4, 'carbs_g' => (float) ($item['carbs_g'] ?? 0) * 4, 'fats_g' => (float) ($item['fats_g'] ?? 0) * 9];
        arsort($energy);

        return (string) array_key_first($energy);
    }

    /**
     * Equivalent quantity of an alternative food. `kcal` matches the energy of the original item, `macro` matches the grams of its dominant macronutrient.
     *
     * @param  array<string, mixed>  $original  quantity_grams and the five nutrients of the planned item
     * @param  array{kcal_per_100g: float|int|string, proteins_per_100g?: float|int|string, carbs_per_100g?: float|int|string, fats_per_100g?: float|int|string, fiber_per_100g?: float|int|string}  $candidate
     * @return array{basis: string, grams: float, factor: float, nutrients: array{kcal: float, proteins_g: float, carbs_g: float, fats_g: float, fiber_g: float}}
     *
     * @throws InvalidArgumentException when the alternative cannot supply the basis (no energy, or none of the dominant macronutrient)
     */
    public function substitution(array $original, array $candidate, string $basis = 'kcal'): array
    {
        $originalGrams = (float) $original['quantity_grams'];

        if ($basis === 'macro') {
            $macro = $this->dominantMacro($original);
            $perGram = (float) ($candidate[match ($macro) {
                'proteins_g' => 'proteins_per_100g',
                'carbs_g' => 'carbs_per_100g',
                default => 'fats_per_100g',
            }] ?? 0) / 100;
            $target = (float) ($original[$macro] ?? 0);
        } else {
            $basis = 'kcal';
            $perGram = (float) $candidate['kcal_per_100g'] / 100;
            $target = (float) ($original['kcal'] ?? 0);
        }

        if ($perGram <= 0) {
            throw new InvalidArgumentException('The alternative food cannot supply the requested basis.');
        }

        $grams = round($target / $perGram, 1);

        return [
            'basis' => $basis,
            'grams' => $grams,
            'factor' => $originalGrams > 0 ? round($grams / $originalGrams, 3) : 0.0,
            'nutrients' => $this->nutrients($candidate, $grams),
        ];
    }

    /**
     * Weekly shopping list: the quantities of the plan summed by food, grouped by category, minus the pantry exclusions (matched by name, case
     * insensitive). Units are the whole packs/pieces needed when the food has a unit weight.
     *
     * @param  list<array{food_name: string, food_category: string, quantity_grams: float|int|string, unit_grams?: float|int|string|null}>  $items
     * @param  list<string>  $pantryExclusions
     * @return array{items: list<array{food_name: string, category: string, grams: float, units: int|null, checked: bool}>, groups: array<string, list<string>>, total_weight_grams: float, total_units: int}
     */
    public function shoppingList(array $items, array $pantryExclusions = []): array
    {
        $excluded = array_map(static fn (string $name): string => mb_strtolower(trim($name)), $pantryExclusions);
        $lines = [];

        foreach ($items as $item) {
            $name = trim((string) $item['food_name']);

            if (in_array(mb_strtolower($name), $excluded, true)) {
                continue;
            }

            $key = mb_strtolower($name).'|'.$item['food_category'];
            $lines[$key] ??= ['food_name' => $name, 'category' => (string) $item['food_category'], 'grams' => 0.0, 'unit_grams' => null];
            $lines[$key]['grams'] += (float) $item['quantity_grams'];
            $unit = isset($item['unit_grams']) && is_numeric($item['unit_grams']) && (float) $item['unit_grams'] > 0 ? (float) $item['unit_grams'] : null;
            $lines[$key]['unit_grams'] ??= $unit;
        }

        uasort($lines, static fn (array $a, array $b): int => [$a['category'], $a['food_name']] <=> [$b['category'], $b['food_name']]);

        $result = [];
        $groups = [];
        $weight = 0.0;
        $units = 0;

        foreach ($lines as $line) {
            $unitCount = $line['unit_grams'] === null ? null : (int) ceil($line['grams'] / $line['unit_grams']);
            $result[] = ['food_name' => $line['food_name'], 'category' => $line['category'], 'grams' => round($line['grams'], 1), 'units' => $unitCount, 'checked' => false];
            $groups[$line['category']][] = $line['food_name'];
            $weight += $line['grams'];
            $units += $unitCount ?? 0;
        }

        return ['items' => $result, 'groups' => $groups, 'total_weight_grams' => round($weight, 1), 'total_units' => $units];
    }

    /**
     * @return array<string, float>
     */
    private function zero(): array
    {
        return array_fill_keys(self::NUTRIENTS, 0.0);
    }

    /**
     * @param  array<string, float>  $sum
     * @param  array<string, mixed>  $item
     * @return array<string, float>
     */
    private function add(array $sum, array $item): array
    {
        foreach (self::NUTRIENTS as $key) {
            $sum[$key] = round($sum[$key] + (float) ($item[$key] ?? 0), 1);
        }

        return $sum;
    }
}
