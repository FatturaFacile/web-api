<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Expression;

use InvalidArgumentException;

/**
 * Evaluates the AST of {@see ExpressionParser} against the data of a document. Missing paths are `null`; a division by zero is `null`.
 */
final class ExpressionEvaluator
{
    public function __construct(private readonly ExpressionParser $parser = new ExpressionParser) {}

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws InvalidArgumentException when the expression is not valid
     */
    public function evaluate(string $expression, array $data): mixed
    {
        return $this->walk($this->parser->parse($expression), $data);
    }

    /**
     * Conditional visibility: an empty or invalid expression keeps the element visible.
     *
     * @param  array<string, mixed>  $data
     */
    public function isVisible(?string $expression, array $data): bool
    {
        if ($expression === null || trim($expression) === '') {
            return true;
        }

        try {
            return $this->truthy($this->evaluate($expression, $data));
        } catch (InvalidArgumentException) {
            return true;
        }
    }

    /**
     * @param  array<string, mixed>  $node
     * @param  array<string, mixed>  $data
     */
    private function walk(array $node, array $data): mixed
    {
        return match ($node['t']) {
            'lit' => $node['v'],
            'path' => $this->resolve((string) $node['p'], $data),
            'un' => $this->unary((string) $node['op'], $this->walk($node['e'], $data)),
            'in' => $this->contains($this->walk($node['e'], $data), array_map(fn (array $item): mixed => $this->walk($item, $data), $node['list'])),
            'fn' => $this->call((string) $node['name'], array_map(fn (array $arg): mixed => $this->walk($arg, $data), $node['args'])),
            'bin' => $this->binary($node, $data),
            default => throw new InvalidArgumentException('unknown_node'),
        };
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function resolve(string $path, array $data): mixed
    {
        $current = $data;

        foreach (explode('.', $path) as $segment) {
            if (! is_array($current) || ! array_key_exists($segment, $current)) {
                return null;
            }

            $current = $current[$segment];
        }

        return $current;
    }

    private function unary(string $op, mixed $value): mixed
    {
        return $op === 'not' ? ! $this->truthy($value) : (is_numeric($value) ? -(float) $value : null);
    }

    /**
     * @param  array<string, mixed>  $node
     * @param  array<string, mixed>  $data
     */
    private function binary(array $node, array $data): mixed
    {
        $op = (string) $node['op'];

        if ($op === 'and') {
            return $this->truthy($this->walk($node['l'], $data)) && $this->truthy($this->walk($node['r'], $data));
        }

        if ($op === 'or') {
            return $this->truthy($this->walk($node['l'], $data)) || $this->truthy($this->walk($node['r'], $data));
        }

        $left = $this->walk($node['l'], $data);
        $right = $this->walk($node['r'], $data);

        return match ($op) {
            '==' => $this->equals($left, $right),
            '!=' => ! $this->equals($left, $right),
            '===' => $this->normalise($left) === $this->normalise($right),
            '!==' => $this->normalise($left) !== $this->normalise($right),
            '<' => $this->compare($left, $right) < 0,
            '<=' => $this->compare($left, $right) <= 0,
            '>' => $this->compare($left, $right) > 0,
            '>=' => $this->compare($left, $right) >= 0,
            '+' => is_numeric($left) && is_numeric($right) ? (float) $left + (float) $right : $this->text($left).$this->text($right),
            '-' => $this->arithmetic($left, $right, static fn (float $a, float $b): float => $a - $b),
            '*' => $this->arithmetic($left, $right, static fn (float $a, float $b): float => $a * $b),
            '/' => $this->arithmetic($left, $right, static fn (float $a, float $b): ?float => $b === 0.0 ? null : $a / $b),
            '%' => $this->arithmetic($left, $right, static fn (float $a, float $b): ?float => $b === 0.0 ? null : fmod($a, $b)),
            default => throw new InvalidArgumentException('unknown_operator'),
        };
    }

    private function arithmetic(mixed $left, mixed $right, callable $operation): ?float
    {
        if (! is_numeric($left) || ! is_numeric($right)) {
            return null;
        }

        $result = $operation((float) $left, (float) $right);

        return $result === null ? null : (float) $result;
    }

    /**
     * @param  list<mixed>  $arguments
     */
    private function call(string $name, array $arguments): mixed
    {
        $numbers = array_map(static fn (mixed $value): float => is_numeric($value) ? (float) $value : 0.0, $arguments);

        return match ($name) {
            'round' => round($numbers[0], (int) ($numbers[1] ?? 0)),
            'abs' => abs($numbers[0]),
            'min' => min($numbers),
            'max' => max($numbers),
            default => throw new InvalidArgumentException('function_not_allowed'),
        };
    }

    /**
     * @param  list<mixed>  $list
     */
    private function contains(mixed $value, array $list): bool
    {
        foreach ($list as $item) {
            if ($this->equals($value, $item)) {
                return true;
            }
        }

        return false;
    }

    private function truthy(mixed $value): bool
    {
        if (is_string($value)) {
            return ! in_array(strtolower(trim($value)), ['', '0', 'false', 'no'], true);
        }

        return (bool) $value;
    }

    private function equals(mixed $left, mixed $right): bool
    {
        if (is_numeric($left) && is_numeric($right)) {
            return (float) $left === (float) $right;
        }

        return $this->normalise($left) === $this->normalise($right);
    }

    private function normalise(mixed $value): mixed
    {
        return is_int($value) ? (float) $value : (is_scalar($value) || $value === null ? $value : json_encode($value));
    }

    private function compare(mixed $left, mixed $right): int
    {
        return is_numeric($left) && is_numeric($right) ? (float) $left <=> (float) $right : $this->text($left) <=> $this->text($right);
    }

    private function text(mixed $value): string
    {
        return is_scalar($value) ? (string) $value : '';
    }
}
