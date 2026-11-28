<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Services;

use Modules\EquineVertical\Domain\Enums\AiType;
use Modules\EquineVertical\Domain\Enums\Limb;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\PpeProtocol;
use Modules\EquineVertical\Models\Substance;

/**
 * Catalogues of the vertical (codes only: the labels come from the translation dictionary): antidoping substances, PPE stages and
 * radiographic projections, flexion tests, grades, shoeing cycles and the pregnancy check days.
 */
final class EquineCatalog
{
    public function __construct(private readonly PpeProtocol $protocol) {}

    /**
     * @throws EquineException substance_not_found
     */
    public function substance(string $code): Substance
    {
        // A company row overrides the shared reference row of the same code.
        return Substance::query()->where('code', $code)->orderByRaw('tenant_id IS NULL')->first()
            ?? throw EquineException::because('substance_not_found', ['code' => $code], 404);
    }

    /**
     * @return array{detection_time_hours: int, ia_detection_time_hours: int|null, withdrawal_time_hours: int, banned_for_dpa: bool, essential_substance: bool, meat_withdrawal_days: int}
     */
    public function rules(Substance $substance): array
    {
        return [
            'detection_time_hours' => $substance->detection_time_hours,
            'ia_detection_time_hours' => $substance->ia_detection_time_hours,
            'withdrawal_time_hours' => $substance->withdrawal_time_hours,
            'banned_for_dpa' => $substance->banned_for_dpa,
            'essential_substance' => $substance->essential_substance,
            'meat_withdrawal_days' => $substance->meat_withdrawal_days,
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function substances(?string $category = null): array
    {
        $query = Substance::query()->orderBy('code');

        if ($category !== null) {
            $query->where('category', $category);
        }

        $seen = [];
        $list = [];

        foreach ($query->orderByRaw('tenant_id IS NULL')->get() as $substance) {
            if (isset($seen[$substance->code])) {
                continue;
            }

            $seen[$substance->code] = true;
            $list[] = [
                'code' => $substance->code,
                'category' => $substance->category->value,
                'detection_hours' => $substance->detection_time_hours,
                'ia_detection_hours' => $substance->ia_detection_time_hours,
                'withdrawal_hours' => $substance->withdrawal_time_hours,
                'meat_withdrawal_days' => $substance->meat_withdrawal_days,
                'banned_for_dpa' => $substance->banned_for_dpa,
                'essential_substance' => $substance->essential_substance,
            ];
        }

        usort($list, static fn (array $a, array $b): int => strcmp($a['code'], $b['code']));

        return $list;
    }

    /**
     * @return array<string, mixed>
     */
    public function catalogs(): array
    {
        $projections = $this->protocol->projections();

        return [
            'substances' => $this->substances(),
            'ppe_stages' => [
                ['key' => 'stage_1_rest', 'order' => 1],
                ['key' => 'stage_2_movement', 'order' => 2],
                ['key' => 'stage_3_flexion', 'order' => 3],
                ['key' => 'stage_4_exercise', 'order' => 4],
                ['key' => 'stage_5_radiography', 'order' => 5, 'projections' => array_map(static fn (array $projection): array => ['code' => $projection['code']], $projections)],
            ],
            'radiographic_projections' => array_map(static fn (array $projection): array => ['code' => $projection['code'], 'region' => $projection['region'], 'core' => $projection['core']], $projections),
            'flexion_tests' => array_map(static fn (array $test): array => ['code' => $test['code'], 'limbs' => $test['limbs']], (array) config('equine_vertical.ppe.flexion_tests')),
            'lameness_grades' => range((int) config('equine_vertical.lameness.min'), (int) config('equine_vertical.lameness.max')),
            'uterine_edema_grades' => range(0, (int) config('equine_vertical.reproduction.uterine_edema_max')),
            'laryngeal_grades' => array_values((array) config('equine_vertical.ppe.laryngeal_grades')),
            'shoeing_types' => array_map(
                static fn (string $code, int $weeks): array => ['code' => $code, 'default_interval_weeks' => $weeks],
                array_keys((array) config('equine_vertical.farrier.intervals')),
                array_map('intval', array_values((array) config('equine_vertical.farrier.intervals'))),
            ),
            'pregnancy_check_days' => array_map('intval', (array) config('equine_vertical.reproduction.pregnancy_check_days')),
            'limbs' => Limb::values(),
            'ai_types' => AiType::values(),
        ];
    }
}
