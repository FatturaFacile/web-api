<?php

declare(strict_types=1);

namespace Modules\CustomFields\Domain\Rules;

/**
 * Evaluates the conditional visibility / conditional required rules of a custom field: AND / OR groups (nestable) of comparisons against the standard
 * fields of the entity (`customer_type`) or against other custom fields (`custom.vat_extra`).
 *
 * Rule shape: {"combinator": "and"|"or", "conditions": [{"field": "type", "operator": "eq", "value": "B2B"}, {"combinator": "or", "conditions": [...]}]}.
 */
final class ConditionEvaluator
{
    public const array OPERATORS = ['eq', 'neq', 'in', 'not_in', 'gt', 'gte', 'lt', 'lte', 'empty', 'not_empty', 'contains'];

    private const int MAX_DEPTH = 6;

    /**
     * A null or empty rule is always true.
     *
     * @param  array<string, mixed>|null  $rule
     * @param  array<string, mixed>  $context  standard fields at the top level, custom fields under `custom`
     */
    public function passes(?array $rule, array $context, int $depth = 0): bool
    {
        if ($rule === null || ($rule['conditions'] ?? []) === []) {
            return true;
        }

        if ($depth > self::MAX_DEPTH) {
            return false;
        }

        $any = strtolower((string) ($rule['combinator'] ?? 'and')) === 'or';

        foreach ((array) $rule['conditions'] as $condition) {
            if (! is_array($condition)) {
                continue;
            }

            $result = isset($condition['conditions'])
                ? $this->passes($condition, $context, $depth + 1)
                : $this->compare($condition, $context);

            if ($any && $result) {
                return true;
            }

            if (! $any && ! $result) {
                return false;
            }
        }

        return ! $any;
    }

    /**
     * Structural validation of a rule (used when a definition is saved). Answers the list of problems (empty when valid) and the fields it reads.
     *
     * @param  array<string, mixed>|null  $rule
     * @param  list<string>  $fields
     * @return list<string>
     */
    public function problems(?array $rule, array &$fields = [], int $depth = 0): array
    {
        if ($rule === null || $rule === []) {
            return [];
        }

        if ($depth > self::MAX_DEPTH) {
            return ['depth'];
        }

        if (! in_array(strtolower((string) ($rule['combinator'] ?? 'and')), ['and', 'or'], true)) {
            return ['combinator'];
        }

        $problems = [];

        foreach ((array) ($rule['conditions'] ?? []) as $condition) {
            if (! is_array($condition)) {
                $problems[] = 'condition';

                continue;
            }

            if (isset($condition['conditions'])) {
                array_push($problems, ...$this->problems($condition, $fields, $depth + 1));

                continue;
            }

            $field = (string) ($condition['field'] ?? '');

            if ($field === '' || preg_match('/^[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)?$/', $field) !== 1) {
                $problems[] = 'field';
            } else {
                $fields[] = $field;
            }

            if (! in_array($condition['operator'] ?? null, self::OPERATORS, true)) {
                $problems[] = 'operator';
            }
        }

        return $problems;
    }

    /**
     * @param  array<string, mixed>  $condition
     * @param  array<string, mixed>  $context
     */
    private function compare(array $condition, array $context): bool
    {
        $actual = $this->read((string) ($condition['field'] ?? ''), $context);
        $expected = $condition['value'] ?? null;

        return match ($condition['operator'] ?? 'eq') {
            'eq' => $this->same($actual, $expected),
            'neq' => ! $this->same($actual, $expected),
            'in' => is_array($expected) && $this->inList($actual, $expected),
            'not_in' => is_array($expected) && ! $this->inList($actual, $expected),
            'gt' => $this->numeric($actual, $expected) && (float) $actual > (float) $expected,
            'gte' => $this->numeric($actual, $expected) && (float) $actual >= (float) $expected,
            'lt' => $this->numeric($actual, $expected) && (float) $actual < (float) $expected,
            'lte' => $this->numeric($actual, $expected) && (float) $actual <= (float) $expected,
            'empty' => $this->isEmpty($actual),
            'not_empty' => ! $this->isEmpty($actual),
            'contains' => is_array($actual) ? $this->inList($expected, $actual) : (is_scalar($actual) && is_scalar($expected) && $expected !== '' && str_contains(mb_strtolower((string) $actual), mb_strtolower((string) $expected))),
            default => false,
        };
    }

    /**
     * @param  array<string, mixed>  $context
     */
    private function read(string $field, array $context): mixed
    {
        $value = $context;

        foreach (explode('.', $field) as $segment) {
            if (! is_array($value) || ! array_key_exists($segment, $value)) {
                return null;
            }

            $value = $value[$segment];
        }

        return $value;
    }

    private function same(mixed $actual, mixed $expected): bool
    {
        if (is_bool($actual) || is_bool($expected)) {
            return filter_var($actual, FILTER_VALIDATE_BOOLEAN) === filter_var($expected, FILTER_VALIDATE_BOOLEAN);
        }

        if (is_numeric($actual) && is_numeric($expected)) {
            return (float) $actual === (float) $expected;
        }

        return is_scalar($actual) && is_scalar($expected) ? (string) $actual === (string) $expected : $actual === $expected;
    }

    /**
     * @param  array<int|string, mixed>  $list
     */
    private function inList(mixed $needle, array $list): bool
    {
        if (is_array($needle)) {
            foreach ($needle as $item) {
                if ($this->inList($item, $list)) {
                    return true;
                }
            }

            return false;
        }

        foreach ($list as $item) {
            if ($this->same($needle, $item)) {
                return true;
            }
        }

        return false;
    }

    private function numeric(mixed $a, mixed $b): bool
    {
        return is_numeric($a) && is_numeric($b);
    }

    private function isEmpty(mixed $value): bool
    {
        return $value === null || $value === '' || $value === [];
    }
}
