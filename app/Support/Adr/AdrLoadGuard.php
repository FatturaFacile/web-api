<?php

declare(strict_types=1);

namespace App\Support\Adr;

use App\Contracts\AdrLoadAssessor;
use Illuminate\Validation\ValidationException;

/**
 * Applies the ADR assessment of a load to the document that carries it: evaluates the goods, returns the columns to store (flag, points, snapshot) and,
 * in `block` mode, refuses the document when the goods must not be loaded together. The mode comes from `config/adr_load_assessment.php`.
 */
final class AdrLoadGuard
{
    public const string Block = 'block';

    public const string Warn = 'warn';

    public const string Off = 'off';

    public function __construct(private readonly AdrLoadAssessor $assessor) {}

    /**
     * Assesses the goods without enforcing anything (`off` answers "no dangerous goods").
     *
     * @param  list<array{product_id: string, quantity: float|int|string, unit?: string|null}>  $items
     */
    public function assess(array $items, string $setting): AdrAssessment
    {
        if ($this->mode($setting) === self::Off || $items === []) {
            return AdrAssessment::none();
        }

        return $this->assessor->assess($items);
    }

    /**
     * Assesses the goods and enforces the mode; returns the ADR columns of the document.
     *
     * @param  list<array{product_id: string, quantity: float|int|string, unit?: string|null}>  $items
     * @param  string  $setting  key of config/adr_load_assessment.php
     * @return array<string, mixed>
     *
     * @throws ValidationException in `block` mode when the goods cannot be loaded together
     */
    public function columns(array $items, string $setting): array
    {
        $assessment = $this->assess($items, $setting);

        if ($this->mode($setting) === self::Block && $assessment->blocked) {
            throw ValidationException::withMessages(['adr' => [$this->message($assessment)]]);
        }

        return $assessment->columns();
    }

    public function mode(string $setting): string
    {
        $mode = (string) config('adr_load_assessment.'.$setting, self::Warn);

        return in_array($mode, [self::Block, self::Warn, self::Off], true) ? $mode : self::Warn;
    }

    private function message(AdrAssessment $assessment): string
    {
        $pairs = array_map(static fn (array $violation): string => __('adr_load.pair', [
            'a' => $violation['un_number_a'], 'b' => $violation['un_number_b'], 'class_a' => $violation['class_a'], 'class_b' => $violation['class_b'],
        ]), array_values(array_filter($assessment->violations, static fn (array $violation): bool => $violation['rule'] === 'prohibited')));

        return __('adr_load.blocked', ['pairs' => implode('; ', $pairs)]);
    }
}
