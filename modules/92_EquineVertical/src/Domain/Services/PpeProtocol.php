<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Domain\Services;

use Modules\EquineVertical\Domain\Enums\Limb;
use Modules\EquineVertical\Domain\Enums\PpeStage;

/**
 * Standardized 5 stage pre-purchase examination: the radiographic projection catalogue (24 core to 42 projections) and the completeness
 * rules of each stage, so a report can only be signed when the whole protocol was performed.
 *
 * @phpstan-type Projection array{code: string, region: string, limb: string|null, view: string, core: bool}
 */
final class PpeProtocol
{
    /**
     * @return list<Projection>
     */
    public function projections(): array
    {
        $list = [];

        foreach ((array) config('equine_vertical.ppe.projections') as $region) {
            $limbs = $region['limbs'] === [] ? [null] : $region['limbs'];

            foreach ($limbs as $limb) {
                foreach (['core' => true, 'extra' => false] as $set => $core) {
                    foreach ($region[$set] as $view) {
                        $list[] = [
                            'code' => implode('_', array_filter([$region['region'], $limb, $view])),
                            'region' => $region['region'],
                            'limb' => $limb,
                            'view' => $view,
                            'core' => $core,
                        ];
                    }
                }
            }
        }

        return $list;
    }

    /**
     * @return list<string>
     */
    public function projectionCodes(): array
    {
        return array_column($this->projections(), 'code');
    }

    /**
     * @return list<string> codes of the core protocol
     */
    public function coreProjectionCodes(): array
    {
        return array_column(array_filter($this->projections(), static fn (array $projection): bool => $projection['core']), 'code');
    }

    /**
     * @param  array<string, mixed>  $stages  the stage_* objects of the examination
     * @return list<string> keys of the stages that are not complete
     */
    public function incompleteStages(array $stages): array
    {
        $missing = [];

        foreach (PpeStage::cases() as $stage) {
            $data = $stages[$stage->value] ?? null;

            if (! is_array($data) || ! $this->isComplete($stage, $data)) {
                $missing[] = $stage->value;
            }
        }

        return $missing;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function isComplete(PpeStage $stage, array $data): bool
    {
        return match ($stage) {
            PpeStage::STAGE_1_REST => $this->filled($data, ['cardiovascular', 'respiratory', 'ophthalmic', 'musculoskeletal']),
            PpeStage::STAGE_2_MOVEMENT => is_array($data['hard_ground'] ?? null) && $data['hard_ground'] !== [] && is_array($data['soft_ground'] ?? null) && $data['soft_ground'] !== [],
            PpeStage::STAGE_3_FLEXION => $this->flexionComplete($data),
            PpeStage::STAGE_4_EXERCISE => in_array($data['mode'] ?? null, ['LUNGE', 'RIDDEN'], true)
                && is_bool($data['respiratory_noise'] ?? null)
                && is_numeric($data['recovery_heart_rate_bpm'] ?? null) && (int) $data['recovery_heart_rate_bpm'] > 0,
            PpeStage::STAGE_5_RADIOGRAPHY => $this->radiographyComplete($data),
        };
    }

    /**
     * @param  array<string, mixed>  $data
     * @param  list<string>  $keys
     */
    private function filled(array $data, array $keys): bool
    {
        foreach ($keys as $key) {
            if (! isset($data[$key]) || (is_string($data[$key]) && trim($data[$key]) === '')) {
                return false;
            }
        }

        return true;
    }

    /**
     * Every flexion test of the matrix needs a baseline and a post-flexion AAEP grade; all four limbs are examined.
     *
     * @param  array<string, mixed>  $data
     */
    private function flexionComplete(array $data): bool
    {
        $tests = $data['tests'] ?? null;

        if (! is_array($tests) || $tests === []) {
            return false;
        }

        $limbs = [];
        $max = (int) config('equine_vertical.lameness.max');

        foreach ($tests as $test) {
            if (! is_array($test) || Limb::tryFrom((string) ($test['limb'] ?? '')) === null || ($test['test'] ?? '') === '') {
                return false;
            }

            foreach (['baseline_aaep', 'post_flexion_aaep'] as $grade) {
                if (! is_numeric($test[$grade] ?? null) || (int) $test[$grade] < 0 || (int) $test[$grade] > $max) {
                    return false;
                }
            }

            $limbs[(string) $test['limb']] = true;
        }

        return count($limbs) === count(Limb::cases());
    }

    /**
     * At least the minimum number of valid projections taken (24 to 42) and the laryngeal grade of the upper airway endoscopy (I to IV).
     *
     * @param  array<string, mixed>  $data
     */
    private function radiographyComplete(array $data): bool
    {
        $valid = array_flip($this->projectionCodes());
        $done = 0;

        foreach ((array) ($data['projections'] ?? []) as $projection) {
            if (is_array($projection) && isset($valid[(string) ($projection['code'] ?? '')]) && ($projection['done'] ?? false) === true) {
                $done++;
            }
        }

        $grade = $data['endoscopy']['laryngeal_grade'] ?? null;

        return $done >= (int) config('equine_vertical.ppe.min_radiographic_projections')
            && $done <= (int) config('equine_vertical.ppe.max_radiographic_projections')
            && in_array($grade, (array) config('equine_vertical.ppe.laryngeal_grades'), true);
    }
}
