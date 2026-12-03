<?php

declare(strict_types=1);

namespace Modules\CustomFields\Domain\Formula;

/**
 * Recursive descent parser of the formula grammar; produces an array AST ({t: num|str|lit|var|neg|not|bin|call, ...}).
 */
final class FormulaParser
{
    private int $position = 0;

    private int $depth = 0;

    /**
     * @param  list<array{0: string, 1: string}>  $tokens
     * @param  list<string>  $functions
     */
    public function __construct(private readonly array $tokens, private readonly array $functions, private readonly int $maxDepth) {}

    /**
     * @return array<string, mixed>
     */
    public function parse(): array
    {
        $node = $this->orExpression();

        if ($this->position < count($this->tokens)) {
            throw new FormulaException('unexpected_token');
        }

        return $node;
    }

    /**
     * @return array<string, mixed>
     */
    private function orExpression(): array
    {
        $node = $this->andExpression();

        while ($this->acceptOp(['or'])) {
            $node = ['t' => 'bin', 'op' => 'or', 'a' => $node, 'b' => $this->andExpression()];
        }

        return $node;
    }

    /**
     * @return array<string, mixed>
     */
    private function andExpression(): array
    {
        $node = $this->comparison();

        while ($this->acceptOp(['and'])) {
            $node = ['t' => 'bin', 'op' => 'and', 'a' => $node, 'b' => $this->comparison()];
        }

        return $node;
    }

    /**
     * @return array<string, mixed>
     */
    private function comparison(): array
    {
        $node = $this->additive();

        while (($op = $this->acceptOp(['==', '!=', '<=', '>=', '<', '>'])) !== null) {
            $node = ['t' => 'bin', 'op' => $op, 'a' => $node, 'b' => $this->additive()];
        }

        return $node;
    }

    /**
     * @return array<string, mixed>
     */
    private function additive(): array
    {
        $node = $this->multiplicative();

        while (($op = $this->acceptOp(['+', '-'])) !== null) {
            $node = ['t' => 'bin', 'op' => $op, 'a' => $node, 'b' => $this->multiplicative()];
        }

        return $node;
    }

    /**
     * @return array<string, mixed>
     */
    private function multiplicative(): array
    {
        $node = $this->unary();

        while (($op = $this->acceptOp(['*', '/', '%'])) !== null) {
            $node = ['t' => 'bin', 'op' => $op, 'a' => $node, 'b' => $this->unary()];
        }

        return $node;
    }

    /**
     * @return array<string, mixed>
     */
    private function unary(): array
    {
        if ($this->acceptOp(['-']) !== null) {
            return ['t' => 'neg', 'x' => $this->unary()];
        }

        if ($this->acceptOp(['!', 'not']) !== null) {
            return ['t' => 'not', 'x' => $this->unary()];
        }

        return $this->primary();
    }

    /**
     * @return array<string, mixed>
     */
    private function primary(): array
    {
        if (++$this->depth > $this->maxDepth) {
            throw new FormulaException('too_deep');
        }

        $token = $this->tokens[$this->position] ?? null;

        if ($token === null) {
            throw new FormulaException('unexpected_end');
        }

        $this->position++;

        $node = match ($token[0]) {
            'num' => ['t' => 'num', 'v' => $token[1]],
            'str' => ['t' => 'str', 'v' => $token[1]],
            'lit' => ['t' => 'lit', 'v' => match ($token[1]) {
                'true' => true,
                'false' => false,
                default => null,
            }],
            'id' => $this->identifier($token[1]),
            'op' => $this->group($token[1]),
            default => throw new FormulaException('unexpected_token'),
        };

        $this->depth--;

        return $node;
    }

    /**
     * @return array<string, mixed>
     */
    private function identifier(string $name): array
    {
        $next = $this->tokens[$this->position] ?? null;

        if ($next === ['op', '(']) {
            $function = strtolower($name);

            if (! in_array($function, $this->functions, true)) {
                throw new FormulaException('unknown_function');
            }

            $this->position++;
            $args = [];

            if (($this->tokens[$this->position] ?? null) !== ['op', ')']) {
                do {
                    $args[] = $this->orExpression();
                } while ($this->acceptOp([',']) !== null);
            }

            if ($this->acceptOp([')']) === null) {
                throw new FormulaException('missing_parenthesis');
            }

            return ['t' => 'call', 'name' => $function, 'args' => $args];
        }

        return ['t' => 'var', 'name' => $name];
    }

    /**
     * @return array<string, mixed>
     */
    private function group(string $op): array
    {
        if ($op !== '(') {
            throw new FormulaException('unexpected_token');
        }

        $node = $this->orExpression();

        if ($this->acceptOp([')']) === null) {
            throw new FormulaException('missing_parenthesis');
        }

        return $node;
    }

    /**
     * @param  list<string>  $operators
     */
    private function acceptOp(array $operators): ?string
    {
        $token = $this->tokens[$this->position] ?? null;

        if ($token !== null && $token[0] === 'op' && in_array($token[1], $operators, true)) {
            $this->position++;

            return $token[1];
        }

        return null;
    }
}
