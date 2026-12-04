<?php

declare(strict_types=1);

namespace App\Support\Adr;

/**
 * Outcome of the ADR assessment of a load: whether it carries dangerous goods, the ADR points total against the exemption threshold, the incompatible
 * pairs of the mixed loading check and the warnings. It is stored (flag, points and the full snapshot) with the document it was computed for.
 */
final readonly class AdrAssessment
{
    /**
     * @param  list<array{un_number_a: string, un_number_b: string, class_a: string, class_b: string, rule: string, reason_code: string, reason: string}>  $violations  incompatible pairs
     * @param  list<array{code: string, severity: string, text: string}>  $warnings
     */
    public function __construct(
        public bool $hasDangerousGoods,
        public float $totalPoints,
        public float $threshold,
        public bool $requiresFullAdr,
        public bool $blocked,
        public array $violations,
        public array $warnings,
    ) {}

    public static function none(): self
    {
        return new self(false, 0.0, 1000.0, false, false, [], []);
    }

    /**
     * @param  array<string, mixed>|null  $stored
     */
    public static function fromStored(?array $stored): self
    {
        if ($stored === null) {
            return self::none();
        }

        return new self(
            (bool) ($stored['has_dangerous_goods'] ?? false),
            (float) ($stored['total_points'] ?? 0),
            (float) ($stored['threshold'] ?? 1000),
            (bool) ($stored['requires_full_adr'] ?? false),
            (bool) ($stored['blocked'] ?? false),
            array_values((array) ($stored['violations'] ?? [])),
            array_values((array) ($stored['warnings'] ?? [])),
        );
    }

    /**
     * @return array{has_dangerous_goods: bool, total_points: float, threshold: float, requires_full_adr: bool, blocked: bool, violations: list<array<string, string>>, warnings: list<array<string, string>>}
     */
    public function toArray(): array
    {
        return [
            'has_dangerous_goods' => $this->hasDangerousGoods,
            'total_points' => $this->totalPoints,
            'threshold' => $this->threshold,
            'requires_full_adr' => $this->requiresFullAdr,
            'blocked' => $this->blocked,
            'violations' => $this->violations,
            'warnings' => $this->warnings,
        ];
    }

    /**
     * The columns every document that carries an assessment stores (flag, points, blocked flag, snapshot, timestamp).
     *
     * @return array<string, mixed>
     */
    public function columns(): array
    {
        return [
            'adr_has_dangerous_goods' => $this->hasDangerousGoods,
            'adr_total_points' => round($this->totalPoints, 2),
            'adr_requires_full_adr' => $this->requiresFullAdr,
            'adr_blocked' => $this->blocked,
            'adr_assessment' => $this->toArray(),
            'adr_checked_at' => now(),
        ];
    }

    /**
     * Columns of a document without dangerous goods.
     *
     * @return array<string, mixed>
     */
    public static function clearedColumns(): array
    {
        return self::none()->columns();
    }
}
