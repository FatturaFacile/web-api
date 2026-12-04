<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Services\Expression;

use InvalidArgumentException;

/**
 * Parser of the expressions of a template (conditional visibility, calculated fields). It is a closed grammar, never `eval`: literals,
 * data paths (`Document.Currency`), the comparison operators, `and`/`or`/`not` (also `&&`, `||`, `!`), arithmetic, `in [...]` and the whitelisted
 * functions `round`, `abs`, `min`, `max`. The result is an AST of plain arrays that {@see ExpressionEvaluator} walks and the validator inspects.
 *
 * @phpstan-type Node array<string, mixed>
 */
final class ExpressionParser
{
    public const int MAX_LENGTH = 500;

    private const int MAX_DEPTH = 20;

    /** Functions an expression may call (name => [min args, max args]). */
    public const array FUNCTIONS = ['round' => [1, 2], 'abs' => [1, 1], 'min' => [2, 8], 'max' => [2, 8]];

    /** @var list<array{0: string, 1: mixed}> */
    private array $tokens = [];

    private int $position = 0;

    private int $depth = 0;

    /**
     * @return array<string, mixed>
     *
     * @throws InvalidArgumentException when the text is not a valid expression
     */
    public function parse(string $expression): array
    {
        $expression = trim($expression);

        if ($expression === '') {
            throw new InvalidArgumentException('empty');
        }

        if (strlen($expression) > self::MAX_LENGTH) {
            throw new InvalidArgumentException('too_long');
        }

        $this->tokens = $this->tokenize($expression);
        $this->position = 0;
        $this->depth = 0;
        $node = $this->parseOr();

        if ($this->position < count($this->tokens)) {
            throw new InvalidArgumentException('unexpected_token');
        }

        return $node;
    }

    /**
     * Every data path an expression reads.
     *
     * @param  array<string, mixed>  $node
     * @return list<string>
     */
    public function paths(array $node): array
    {
        $paths = [];
        $walk = function (mixed $current) use (&$walk, &$paths): void {
            if (! is_array($current)) {
                return;
            }

            if (($current['t'] ?? null) === 'path') {
                $paths[] = (string) $current['p'];

                return;
            }

            foreach ($current as $child) {
                if (is_array($child)) {
                    $walk($child);
                }
            }
        };
        $walk($node);

        return array_values(array_unique($paths));
    }

    /**
     * @return list<array{0: string, 1: mixed}>
     */
    private function tokenize(string $text): array
    {
        $tokens = [];
        $length = strlen($text);
        $i = 0;

        while ($i < $length) {
            $char = $text[$i];

            if (ctype_space($char)) {
                $i++;

                continue;
            }

            if ($char === "'" || $char === '"') {
                $end = strpos($text, $char, $i + 1);

                if ($end === false) {
                    throw new InvalidArgumentException('unterminated_string');
                }

                $tokens[] = ['str', substr($text, $i + 1, $end - $i - 1)];
                $i = $end + 1;

                continue;
            }

            if (ctype_digit($char) || ($char === '.' && $i + 1 < $length && ctype_digit($text[$i + 1]))) {
                preg_match('/\G\d*\.?\d+/', $text, $match, 0, $i);
                $tokens[] = ['num', str_contains($match[0], '.') ? (float) $match[0] : (int) $match[0]];
                $i += strlen($match[0]);

                continue;
            }

            if (preg_match('/\G[A-Za-z_][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)*/', $text, $match, 0, $i) === 1) {
                $word = $match[0];
                $lower = strtolower($word);
                $tokens[] = match ($lower) {
                    'true' => ['lit', true],
                    'false' => ['lit', false],
                    'null' => ['lit', null],
                    'and', 'or', 'not', 'in' => ['op', $lower],
                    default => ['id', $word],
                };
                $i += strlen($word);

                continue;
            }

            $three = substr($text, $i, 3);
            $two = substr($text, $i, 2);

            if ($three === '===' || $three === '!==') {
                $tokens[] = ['op', $three];
                $i += 3;
            } elseif (in_array($two, ['==', '!=', '<=', '>=', '&&', '||', '<>'], true)) {
                $tokens[] = ['op', $two === '&&' ? 'and' : ($two === '||' ? 'or' : ($two === '<>' ? '!=' : $two))];
                $i += 2;
            } elseif (str_contains('<>+-*/%()[],!', $char)) {
                $tokens[] = ['op', $char === '!' ? 'not' : $char];
                $i++;
            } else {
                throw new InvalidArgumentException('unexpected_character');
            }
        }

        return $tokens;
    }

    private function peekOp(string ...$ops): ?string
    {
        $token = $this->tokens[$this->position] ?? null;

        return $token !== null && $token[0] === 'op' && in_array($token[1], $ops, true) ? (string) $token[1] : null;
    }

    private function expectOp(string $op): void
    {
        if ($this->peekOp($op) === null) {
            throw new InvalidArgumentException('expected_'.$op);
        }

        $this->position++;
    }

    /**
     * @return array<string, mixed>
     */
    private function parseOr(): array
    {
        $this->enter();
        $left = $this->parseAnd();

        while ($this->peekOp('or') !== null) {
            $this->position++;
            $left = ['t' => 'bin', 'op' => 'or', 'l' => $left, 'r' => $this->parseAnd()];
        }

        $this->depth--;

        return $left;
    }

    /**
     * @return array<string, mixed>
     */
    private function parseAnd(): array
    {
        $left = $this->parseEquality();

        while ($this->peekOp('and') !== null) {
            $this->position++;
            $left = ['t' => 'bin', 'op' => 'and', 'l' => $left, 'r' => $this->parseEquality()];
        }

        return $left;
    }

    /**
     * @return array<string, mixed>
     */
    private function parseEquality(): array
    {
        $left = $this->parseRelational();

        while (($op = $this->peekOp('==', '!=', '===', '!==', 'in')) !== null) {
            $this->position++;

            if ($op === 'in') {
                $this->expectOp('[');
                $items = [];

                if ($this->peekOp(']') === null) {
                    do {
                        $items[] = $this->parseOr();
                    } while ($this->peekOp(',') !== null && ++$this->position > 0);
                }

                $this->expectOp(']');
                $left = ['t' => 'in', 'e' => $left, 'list' => $items];

                continue;
            }

            $left = ['t' => 'bin', 'op' => $op, 'l' => $left, 'r' => $this->parseRelational()];
        }

        return $left;
    }

    /**
     * @return array<string, mixed>
     */
    private function parseRelational(): array
    {
        $left = $this->parseAdditive();

        while (($op = $this->peekOp('<', '<=', '>', '>=')) !== null) {
            $this->position++;
            $left = ['t' => 'bin', 'op' => $op, 'l' => $left, 'r' => $this->parseAdditive()];
        }

        return $left;
    }

    /**
     * @return array<string, mixed>
     */
    private function parseAdditive(): array
    {
        $left = $this->parseMultiplicative();

        while (($op = $this->peekOp('+', '-')) !== null) {
            $this->position++;
            $left = ['t' => 'bin', 'op' => $op, 'l' => $left, 'r' => $this->parseMultiplicative()];
        }

        return $left;
    }

    /**
     * @return array<string, mixed>
     */
    private function parseMultiplicative(): array
    {
        $left = $this->parseUnary();

        while (($op = $this->peekOp('*', '/', '%')) !== null) {
            $this->position++;
            $left = ['t' => 'bin', 'op' => $op, 'l' => $left, 'r' => $this->parseUnary()];
        }

        return $left;
    }

    /**
     * @return array<string, mixed>
     */
    private function parseUnary(): array
    {
        if (($op = $this->peekOp('not', '-')) !== null) {
            $this->position++;
            $this->enter();
            $node = ['t' => 'un', 'op' => $op, 'e' => $this->parseUnary()];
            $this->depth--;

            return $node;
        }

        return $this->parsePrimary();
    }

    /**
     * @return array<string, mixed>
     */
    private function parsePrimary(): array
    {
        $token = $this->tokens[$this->position] ?? null;

        if ($token === null) {
            throw new InvalidArgumentException('unexpected_end');
        }

        if ($token[0] === 'op' && $token[1] === '(') {
            $this->position++;
            $node = $this->parseOr();
            $this->expectOp(')');

            return $node;
        }

        $this->position++;

        return match ($token[0]) {
            'num', 'str', 'lit' => ['t' => 'lit', 'v' => $token[1]],
            'id' => $this->identifier((string) $token[1]),
            default => throw new InvalidArgumentException('unexpected_token'),
        };
    }

    /**
     * @return array<string, mixed>
     */
    private function identifier(string $name): array
    {
        if ($this->peekOp('(') === null) {
            return ['t' => 'path', 'p' => $name];
        }

        $function = strtolower($name);

        if (! isset(self::FUNCTIONS[$function])) {
            throw new InvalidArgumentException('function_not_allowed');
        }

        $this->position++;
        $args = [];

        if ($this->peekOp(')') === null) {
            do {
                $args[] = $this->parseOr();
            } while ($this->peekOp(',') !== null && ++$this->position > 0);
        }

        $this->expectOp(')');
        [$min, $max] = self::FUNCTIONS[$function];

        if (count($args) < $min || count($args) > $max) {
            throw new InvalidArgumentException('wrong_arguments');
        }

        return ['t' => 'fn', 'name' => $function, 'args' => $args];
    }

    private function enter(): void
    {
        if (++$this->depth > self::MAX_DEPTH) {
            throw new InvalidArgumentException('too_deep');
        }
    }
}
