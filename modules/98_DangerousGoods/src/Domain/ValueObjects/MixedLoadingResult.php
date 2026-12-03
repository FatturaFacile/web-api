<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\ValueObjects;

/**
 * Outcome of the mixed loading check (ADR 7.5.2, SUVA / VKF, D.Lgs. 81/08): the prohibited pairs block the dispatch, the conditional ones need a segregation.
 */
final readonly class MixedLoadingResult
{
    /**
     * @param  list<array{line_a: string, line_b: string, class_a: string, class_b: string, rule: string, reason_code: string, source: string}>  $violations
     */
    public function __construct(public array $violations) {}

    public function hasProhibited(): bool
    {
        return $this->ofRule('prohibited') !== [];
    }

    public function hasConditional(): bool
    {
        return $this->ofRule('conditional_segregation') !== [];
    }

    /**
     * @return list<array{line_a: string, line_b: string, class_a: string, class_b: string, rule: string, reason_code: string, source: string}>
     */
    public function ofRule(string $rule): array
    {
        return array_values(array_filter($this->violations, static fn (array $violation): bool => $violation['rule'] === $rule));
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'has_prohibited' => $this->hasProhibited(),
            'has_conditional' => $this->hasConditional(),
            'violations' => $this->violations,
        ];
    }
}
