<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Services;

use Modules\UniversitySis\Domain\Enums\PrerequisiteRule;

/**
 * The prerequisite matrix as a directed graph (course -> prerequisite). A `blocking_pass` edge is satisfied only when the prerequisite exam is passed and
 * recorded in the electronic booklet; an `attendance_only` edge is satisfied when the prerequisite is passed or attended (it is part of the approved study
 * plan). The engine also refuses the edges that would close a cycle.
 *
 * An edge is `['course' => id, 'prerequisite' => id, 'rule' => PrerequisiteRule]`.
 */
final class PrerequisiteRuleEngine
{
    /**
     * The prerequisites of a course that are not satisfied yet.
     *
     * @param  list<array{course: string, prerequisite: string, rule: PrerequisiteRule}>  $edges
     * @param  array<string, true>  $passed  Course ids passed and recorded in the booklet.
     * @param  array<string, true>  $attended  Course ids attended (part of the approved study plan).
     * @return list<array{prerequisite: string, rule: PrerequisiteRule}>
     */
    public function unmet(string $course, array $edges, array $passed, array $attended): array
    {
        $unmet = [];

        foreach ($edges as $edge) {
            if ($edge['course'] !== $course || isset($passed[$edge['prerequisite']])) {
                continue;
            }

            if ($edge['rule'] === PrerequisiteRule::AttendanceOnly && isset($attended[$edge['prerequisite']])) {
                continue;
            }

            $unmet[] = ['prerequisite' => $edge['prerequisite'], 'rule' => $edge['rule']];
        }

        return $unmet;
    }

    /**
     * The unmet prerequisites of every course of the list (empty entries are left out), to draw the lock indicators of a study plan.
     *
     * @param  list<string>  $courses
     * @param  list<array{course: string, prerequisite: string, rule: PrerequisiteRule}>  $edges
     * @param  array<string, true>  $passed
     * @param  array<string, true>  $attended
     * @return array<string, list<array{prerequisite: string, rule: PrerequisiteRule}>>
     */
    public function locks(array $courses, array $edges, array $passed, array $attended): array
    {
        $locks = [];

        foreach ($courses as $course) {
            $unmet = $this->unmet($course, $edges, $passed, $attended);

            if ($unmet !== []) {
                $locks[$course] = $unmet;
            }
        }

        return $locks;
    }

    /**
     * Whether adding the edge course -> prerequisite closes a cycle (the prerequisite already depends, directly or not, on the course).
     *
     * @param  list<array{course: string, prerequisite: string, rule: PrerequisiteRule}>  $edges
     */
    public function wouldCreateCycle(array $edges, string $course, string $prerequisite): bool
    {
        if ($course === $prerequisite) {
            return true;
        }

        $dependsOn = [];

        foreach ($edges as $edge) {
            $dependsOn[$edge['course']][] = $edge['prerequisite'];
        }

        $stack = [$prerequisite];
        $seen = [];

        while ($stack !== []) {
            $node = array_pop($stack);

            if ($node === $course) {
                return true;
            }

            if (isset($seen[$node])) {
                continue;
            }

            $seen[$node] = true;

            foreach ($dependsOn[$node] ?? [] as $next) {
                $stack[] = $next;
            }
        }

        return false;
    }
}
