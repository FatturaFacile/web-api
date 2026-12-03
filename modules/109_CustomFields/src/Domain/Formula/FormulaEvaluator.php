<?php

declare(strict_types=1);

namespace Modules\CustomFields\Domain\Formula;

use Carbon\Carbon;
use Throwable;

/**
 * Safe evaluator of the formula custom fields: a hand written tokenizer and recursive descent parser over a closed grammar (numbers, strings, variables,
 * arithmetic, comparison, boolean operators and a whitelist of functions). There is no eval(), no variable functions and no access to anything but the
 * context array passed in, so a formula written by a tenant administrator cannot run code. The same grammar is implemented by the frontend preview.
 *
 * Grammar (lowest to highest precedence): or, and, comparison, + -, * / %, unary - !, primary. Variables are dotted paths such as `total_net` or
 * `custom.discount`; a missing variable is null, which counts as 0 in arithmetic. Division by zero yields null.
 */
final class FormulaEvaluator
{
    public const int MAX_LENGTH = 1000;

    private const int MAX_DEPTH = 40;

    private const array FUNCTIONS = ['round', 'ceil', 'floor', 'abs', 'min', 'max', 'sum', 'if', 'coalesce', 'concat', 'days_between', 'upper', 'lower', 'len'];

    /** @var array<string, array<string, mixed>> parsed expressions by source */
    private array $cache = [];

    /**
     * @param  array<string, mixed>  $context
     */
    public function evaluate(string $expression, array $context): int|float|string|bool|null
    {
        $ast = $this->parse($expression);

        return $this->normalise($this->run($ast, $context));
    }

    /**
     * Syntax check; answers the variables the expression reads.
     *
     * @return list<string>
     */
    public function variables(string $expression): array
    {
        $found = [];
        $this->collect($this->parse($expression), $found);

        return array_values(array_unique($found));
    }

    /**
     * @throws FormulaException
     */
    public function assertValid(string $expression): void
    {
        $this->parse($expression);
    }

    /**
     * @return array<string, mixed>
     */
    private function parse(string $expression): array
    {
        if (isset($this->cache[$expression])) {
            return $this->cache[$expression];
        }

        if (trim($expression) === '') {
            throw new FormulaException('empty');
        }

        if (strlen($expression) > self::MAX_LENGTH) {
            throw new FormulaException('too_long');
        }

        $parser = new FormulaParser($this->tokenize($expression), self::FUNCTIONS, self::MAX_DEPTH);

        return $this->cache[$expression] = $parser->parse();
    }

    /**
     * @return list<array{0: string, 1: string}>
     */
    private function tokenize(string $source): array
    {
        $tokens = [];
        $length = strlen($source);
        $i = 0;

        while ($i < $length) {
            $char = $source[$i];

            if (ctype_space($char)) {
                $i++;

                continue;
            }

            if (ctype_digit($char) || ($char === '.' && $i + 1 < $length && ctype_digit($source[$i + 1]))) {
                $start = $i;

                while ($i < $length && (ctype_digit($source[$i]) || $source[$i] === '.')) {
                    $i++;
                }

                $number = substr($source, $start, $i - $start);

                if (substr_count($number, '.') > 1) {
                    throw new FormulaException('bad_number');
                }

                $tokens[] = ['num', $number];

                continue;
            }

            if ($char === '"' || $char === "'") {
                $quote = $char;
                $start = ++$i;

                while ($i < $length && $source[$i] !== $quote) {
                    $i++;
                }

                if ($i >= $length) {
                    throw new FormulaException('unterminated_string');
                }

                $tokens[] = ['str', substr($source, $start, $i - $start)];
                $i++;

                continue;
            }

            if (ctype_alpha($char) || $char === '_') {
                $start = $i;

                while ($i < $length && (ctype_alnum($source[$i]) || $source[$i] === '_' || $source[$i] === '.')) {
                    $i++;
                }

                $word = substr($source, $start, $i - $start);
                $lower = strtolower($word);
                $tokens[] = match (true) {
                    in_array($lower, ['and', 'or', 'not'], true) => ['op', $lower],
                    in_array($lower, ['true', 'false', 'null'], true) => ['lit', $lower],
                    default => ['id', $word],
                };

                continue;
            }

            $two = substr($source, $i, 2);

            if (in_array($two, ['==', '!=', '<=', '>=', '&&', '||', '<>'], true)) {
                $tokens[] = ['op', match ($two) {
                    '&&' => 'and',
                    '||' => 'or',
                    '<>' => '!=',
                    default => $two,
                }];
                $i += 2;

                continue;
            }

            if (str_contains('+-*/%()<>=!,', $char)) {
                $tokens[] = ['op', $char === '=' ? '==' : $char];
                $i++;

                continue;
            }

            throw new FormulaException('unexpected_character');
        }

        return $tokens;
    }

    /**
     * @param  array<string, mixed>  $node
     * @param  list<string>  $found
     */
    private function collect(array $node, array &$found): void
    {
        if ($node['t'] === 'var') {
            $found[] = (string) $node['name'];

            return;
        }

        foreach (['a', 'b', 'x'] as $child) {
            if (isset($node[$child]) && is_array($node[$child]) && isset($node[$child]['t'])) {
                $this->collect($node[$child], $found);
            }
        }

        foreach ((array) ($node['args'] ?? []) as $arg) {
            $this->collect($arg, $found);
        }
    }

    /**
     * @param  array<string, mixed>  $node
     * @param  array<string, mixed>  $context
     */
    private function run(array $node, array $context): mixed
    {
        switch ($node['t']) {
            case 'num':
                return $node['v'] + 0;
            case 'str':
            case 'lit':
                return $node['v'];
            case 'var':
                return $this->lookup((string) $node['name'], $context);
            case 'neg':
                return -$this->number($this->run($node['x'], $context));
            case 'not':
                return ! $this->truthy($this->run($node['x'], $context));
            case 'bin':
                return $this->binary((string) $node['op'], $node['a'], $node['b'], $context);
            case 'call':
                return $this->call((string) $node['name'], $node['args'], $context);
        }

        throw new FormulaException('bad_node');
    }

    /**
     * @param  array<string, mixed>  $left
     * @param  array<string, mixed>  $right
     * @param  array<string, mixed>  $context
     */
    private function binary(string $op, array $left, array $right, array $context): mixed
    {
        if ($op === 'and') {
            return $this->truthy($this->run($left, $context)) && $this->truthy($this->run($right, $context));
        }

        if ($op === 'or') {
            return $this->truthy($this->run($left, $context)) || $this->truthy($this->run($right, $context));
        }

        $a = $this->run($left, $context);
        $b = $this->run($right, $context);

        return match ($op) {
            '+' => $this->number($a) + $this->number($b),
            '-' => $this->number($a) - $this->number($b),
            '*' => $this->number($a) * $this->number($b),
            '/' => $this->number($b) == 0 ? null : $this->number($a) / $this->number($b),
            '%' => $this->number($b) == 0 ? null : fmod((float) $this->number($a), (float) $this->number($b)),
            '==' => $this->equals($a, $b),
            '!=' => ! $this->equals($a, $b),
            '<' => $this->compare($a, $b) < 0,
            '<=' => $this->compare($a, $b) <= 0,
            '>' => $this->compare($a, $b) > 0,
            '>=' => $this->compare($a, $b) >= 0,
            default => throw new FormulaException('bad_operator'),
        };
    }

    /**
     * @param  list<array<string, mixed>>  $args
     * @param  array<string, mixed>  $context
     */
    private function call(string $name, array $args, array $context): mixed
    {
        if ($name === 'if') {
            if (count($args) !== 3) {
                throw new FormulaException('bad_arguments');
            }

            return $this->truthy($this->run($args[0], $context)) ? $this->run($args[1], $context) : $this->run($args[2], $context);
        }

        $values = array_map(fn (array $arg): mixed => $this->run($arg, $context), $args);

        return match ($name) {
            'round' => round((float) $this->number($values[0] ?? 0), (int) $this->number($values[1] ?? 0)),
            'ceil' => ceil((float) $this->number($values[0] ?? 0)),
            'floor' => floor((float) $this->number($values[0] ?? 0)),
            'abs' => abs($this->number($values[0] ?? 0)),
            'min' => $values === [] ? null : min(array_map(fn (mixed $v): int|float => $this->number($v), $values)),
            'max' => $values === [] ? null : max(array_map(fn (mixed $v): int|float => $this->number($v), $values)),
            'sum' => array_sum(array_map(fn (mixed $v): int|float => $this->number($v), $values)),
            'coalesce' => $this->coalesce($values),
            'concat' => implode('', array_map(static fn (mixed $v): string => is_scalar($v) ? (string) $v : '', $values)),
            'upper' => mb_strtoupper((string) ($values[0] ?? '')),
            'lower' => mb_strtolower((string) ($values[0] ?? '')),
            'len' => mb_strlen((string) ($values[0] ?? '')),
            'days_between' => $this->daysBetween($values[0] ?? null, $values[1] ?? null),
            default => throw new FormulaException('unknown_function'),
        };
    }

    /**
     * @param  list<mixed>  $values
     */
    private function coalesce(array $values): mixed
    {
        foreach ($values as $value) {
            if ($value !== null && $value !== '') {
                return $value;
            }
        }

        return null;
    }

    private function daysBetween(mixed $from, mixed $to): ?int
    {
        if (! is_scalar($from) || ! is_scalar($to) || $from === '' || $to === '') {
            return null;
        }

        try {
            return (int) Carbon::parse((string) $from)->startOfDay()->diffInDays(Carbon::parse((string) $to)->startOfDay(), false);
        } catch (Throwable) {
            return null;
        }
    }

    /**
     * @param  array<string, mixed>  $context
     */
    private function lookup(string $path, array $context): mixed
    {
        $value = $context;

        foreach (explode('.', $path) as $segment) {
            if (! is_array($value) || ! array_key_exists($segment, $value)) {
                return null;
            }

            $value = $value[$segment];
        }

        return is_array($value) ? null : $value;
    }

    private function number(mixed $value): int|float
    {
        if (is_bool($value)) {
            return $value ? 1 : 0;
        }

        return is_numeric($value) ? $value + 0 : 0;
    }

    private function truthy(mixed $value): bool
    {
        return ! in_array($value, [null, false, 0, 0.0, '', '0'], true);
    }

    private function equals(mixed $a, mixed $b): bool
    {
        if (is_numeric($a) && is_numeric($b)) {
            return (float) $a === (float) $b;
        }

        return $a === $b || (is_scalar($a) && is_scalar($b) && (string) $a === (string) $b);
    }

    private function compare(mixed $a, mixed $b): int
    {
        if (is_numeric($a) && is_numeric($b)) {
            return (float) $a <=> (float) $b;
        }

        return strcmp(is_scalar($a) ? (string) $a : '', is_scalar($b) ? (string) $b : '');
    }

    private function normalise(mixed $value): int|float|string|bool|null
    {
        if (is_float($value)) {
            if (is_nan($value) || is_infinite($value)) {
                return null;
            }

            $rounded = round($value, 6);

            return $rounded == (int) $rounded && abs($rounded) < 1e15 ? (int) $rounded : $rounded;
        }

        return is_scalar($value) || $value === null ? $value : null;
    }
}
