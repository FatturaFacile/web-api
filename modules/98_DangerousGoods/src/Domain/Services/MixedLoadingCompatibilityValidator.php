<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Services;

use Modules\DangerousGoods\Domain\ValueObjects\AdrLine;
use Modules\DangerousGoods\Domain\ValueObjects\MixedLoadingResult;

/**
 * Mixed loading of dangerous goods (ADR 7.5.2) with the storage and loading constraints of SUVA / VKF (CH) and D.Lgs. 81/08 (IT). Every pair of lines of the
 * transport unit, warehouse location or tour is looked up in the rules by the main class and the subsidiary labels of the two lines; the strictest rule
 * found wins (prohibited, then conditional segregation, then allowed). The substances of class 1.4S mix freely (ADR 7.5.2.2).
 */
final class MixedLoadingCompatibilityValidator
{
    private const array SEVERITY = ['allowed' => 0, 'conditional_segregation' => 1, 'prohibited' => 2];

    /**
     * @param  list<AdrLine>  $lines
     * @param  list<array{class_a: string, class_b: string, rule: string, reason_code: string, source: string}>  $rules
     */
    public function validate(array $lines, array $rules): MixedLoadingResult
    {
        $lookup = $this->lookup($rules);
        $violations = [];
        $count = count($lines);

        for ($i = 0; $i < $count; $i++) {
            for ($j = $i + 1; $j < $count; $j++) {
                $worst = $this->worstRule($lines[$i], $lines[$j], $lookup);

                if ($worst === null) {
                    continue;
                }

                $violations[] = [
                    'line_a' => $lines[$i]->key,
                    'line_b' => $lines[$j]->key,
                    'class_a' => $worst['class_a'],
                    'class_b' => $worst['class_b'],
                    'rule' => $worst['rule'],
                    'reason_code' => $worst['reason_code'],
                    'source' => $worst['source'],
                ];
            }
        }

        return new MixedLoadingResult($violations);
    }

    /**
     * The classes a line answers for: the main class and the subsidiary labels, normalised to the class number (9A becomes 9, 1.4G becomes 1).
     *
     * @return list<string>
     */
    public function tokens(AdrLine $line): array
    {
        if ($line->hazardClass === '1' && $line->classificationCode !== null && str_ends_with(strtoupper($line->classificationCode), 'S')) {
            return [];
        }

        $tokens = [];

        foreach ([$line->hazardClass, ...$line->labels] as $label) {
            $token = $this->normalizeClass($label);

            if ($token !== null && ! in_array($token, $tokens, true)) {
                $tokens[] = $token;
            }
        }

        return $tokens;
    }

    public function normalizeClass(string $label): ?string
    {
        if (preg_match('/^(\d+(?:\.\d+)?)/', trim($label), $matches) !== 1) {
            return null;
        }

        return str_starts_with($matches[1], '1.') ? '1' : $matches[1];
    }

    /**
     * @param  list<array{class_a: string, class_b: string, rule: string, reason_code: string, source: string}>  $rules
     * @return array<string, array{rule: string, reason_code: string, source: string}>
     */
    private function lookup(array $rules): array
    {
        $lookup = [];

        foreach ($rules as $rule) {
            $a = $this->normalizeClass($rule['class_a']) ?? $rule['class_a'];
            $b = $this->normalizeClass($rule['class_b']) ?? $rule['class_b'];
            $entry = ['rule' => $rule['rule'], 'reason_code' => $rule['reason_code'], 'source' => $rule['source']];

            foreach ([$a.'|'.$b, $b.'|'.$a] as $key) {
                $current = $lookup[$key] ?? null;

                if ($current === null || (self::SEVERITY[$entry['rule']] ?? 0) > (self::SEVERITY[$current['rule']] ?? 0)) {
                    $lookup[$key] = $entry;
                }
            }
        }

        return $lookup;
    }

    /**
     * @param  array<string, array{rule: string, reason_code: string, source: string}>  $lookup
     * @return array{class_a: string, class_b: string, rule: string, reason_code: string, source: string}|null
     */
    private function worstRule(AdrLine $first, AdrLine $second, array $lookup): ?array
    {
        $worst = null;

        foreach ($this->tokens($first) as $a) {
            foreach ($this->tokens($second) as $b) {
                $entry = $lookup[$a.'|'.$b] ?? null;

                if ($entry === null || $entry['rule'] === 'allowed') {
                    continue;
                }

                if ($worst === null || (self::SEVERITY[$entry['rule']] ?? 0) > (self::SEVERITY[$worst['rule']] ?? 0)) {
                    $worst = ['class_a' => $a, 'class_b' => $b] + $entry;
                }
            }
        }

        return $worst;
    }
}
