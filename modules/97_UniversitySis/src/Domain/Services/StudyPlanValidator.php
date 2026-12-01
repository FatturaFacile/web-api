<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\Enums\PrerequisiteRule;

/**
 * Validates an individual study plan against its degree program: the total credits (CFU / ECTS) against the required credits, the minimum and maximum of
 * every rule group (TAF A-F in Italy, Core/Major/Minor/Elective in Switzerland), the mandatory courses and the prerequisites of the selected courses.
 * The credits already earned (passed courses and validated transfers) count together with the selected ones.
 *
 * Course: `['id', 'code', 'credits', 'category', 'mandatory', 'year']`. Rule: `['category', 'min', 'max']` (max may be null).
 * Diagnostic: `['code', 'severity' => 'error'|'warning', 'params']`; the code is translated by the client (UNI.DIAG.<code>).
 */
final class StudyPlanValidator
{
    /**
     * @param  list<array{id: string, code: string, credits: int, category: string, mandatory: bool, year: int}>  $catalog
     * @param  list<array{category: string, min: int, max: int|null}>  $rules
     * @param  list<array{course: string, prerequisite: string, rule: PrerequisiteRule}>  $edges
     * @param  list<string>  $selected
     * @param  array<string, true>  $passed
     * @return array{valid: bool, total_credits: int, categories: list<array{category: string, credits: int, min: int, max: int|null, status: string}>, diagnostics: list<array{code: string, severity: string, params: array<string, scalar>}>}
     */
    public function validate(array $catalog, array $rules, array $edges, int $requiredCredits, float $maxOverRequired, array $selected, array $passed): array
    {
        $byId = [];

        foreach ($catalog as $course) {
            $byId[$course['id']] = $course;
        }

        $diagnostics = [];
        $planned = [];

        foreach ($selected as $id) {
            if (! isset($byId[$id])) {
                $diagnostics[] = $this->diagnostic('unknown_course', 'error', ['course' => $id]);

                continue;
            }

            $planned[$id] = true;
        }

        $counted = $planned + $passed;
        $counted = array_intersect_key($counted, $byId);
        $credits = 0;
        $perCategory = [];

        foreach (array_keys($counted) as $id) {
            $credits += $byId[$id]['credits'];
            $perCategory[$byId[$id]['category']] = ($perCategory[$byId[$id]['category']] ?? 0) + $byId[$id]['credits'];
        }

        if ($credits < $requiredCredits) {
            $diagnostics[] = $this->diagnostic('total_credits_below_required', 'error', ['credits' => $credits, 'required' => $requiredCredits]);
        }

        $limit = (int) floor($requiredCredits * (1 + $maxOverRequired));

        if ($credits > $limit) {
            $diagnostics[] = $this->diagnostic('total_credits_exceeds_limit', 'error', ['credits' => $credits, 'limit' => $limit]);
        }

        $categories = [];

        foreach ($rules as $rule) {
            $earned = $perCategory[$rule['category']] ?? 0;
            $status = 'ok';

            if ($earned < $rule['min']) {
                $status = 'below_minimum';
                $diagnostics[] = $this->diagnostic('category_below_minimum', 'error', ['category' => $rule['category'], 'credits' => $earned, 'min' => $rule['min']]);
            } elseif ($rule['max'] !== null && $earned > $rule['max']) {
                $status = 'above_maximum';
                $diagnostics[] = $this->diagnostic('category_above_maximum', 'error', ['category' => $rule['category'], 'credits' => $earned, 'max' => $rule['max']]);
            }

            $categories[] = ['category' => $rule['category'], 'credits' => $earned, 'min' => $rule['min'], 'max' => $rule['max'], 'status' => $status];
        }

        foreach ($catalog as $course) {
            if ($course['mandatory'] && ! isset($counted[$course['id']])) {
                $diagnostics[] = $this->diagnostic('mandatory_course_missing', 'error', ['code' => $course['code']]);
            }
        }

        foreach ($edges as $edge) {
            if (! isset($planned[$edge['course']]) || ! isset($byId[$edge['prerequisite']])) {
                continue;
            }

            if (! isset($counted[$edge['prerequisite']])) {
                $diagnostics[] = $this->diagnostic('prerequisite_not_in_plan', 'error', ['code' => $byId[$edge['course']]['code'], 'prerequisite' => $byId[$edge['prerequisite']]['code']]);
            } elseif (! isset($passed[$edge['prerequisite']]) && $byId[$edge['prerequisite']]['year'] > $byId[$edge['course']]['year']) {
                $diagnostics[] = $this->diagnostic('prerequisite_scheduled_later', 'warning', ['code' => $byId[$edge['course']]['code'], 'prerequisite' => $byId[$edge['prerequisite']]['code']]);
            }
        }

        $errors = array_filter($diagnostics, static fn (array $d): bool => $d['severity'] === 'error');

        return ['valid' => $errors === [], 'total_credits' => $credits, 'categories' => $categories, 'diagnostics' => $diagnostics];
    }

    /**
     * @param  array<string, scalar>  $params
     * @return array{code: string, severity: string, params: array<string, scalar>}
     */
    private function diagnostic(string $code, string $severity, array $params): array
    {
        return ['code' => $code, 'severity' => $severity, 'params' => $params];
    }
}
