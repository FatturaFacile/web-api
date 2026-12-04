<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Services;

use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;

/**
 * Renders the prefix pattern of a sectional sequence. Tokens: {{Year}}, {{BranchCode}}, {{ActivityCode}} and {{Seq}}. The padded progressive number is added at
 * the end of the pattern unless the pattern places {{Seq}} itself: "{{Year}}/{{BranchCode}}/" with number 54 and padding 4 gives "2026/MI/0054".
 */
final class SequencePatternRenderer
{
    public const array TOKENS = ['{{Year}}', '{{BranchCode}}', '{{ActivityCode}}', '{{Seq}}'];

    /**
     * @return list<string> The tokens of the pattern that are not supported.
     */
    public static function unknownTokens(string $pattern): array
    {
        preg_match_all('/\{\{[^{}]*\}\}/', $pattern, $matches);

        return array_values(array_unique(array_filter($matches[0], static fn (string $token): bool => ! in_array($token, self::TOKENS, true))));
    }

    public static function usesActivity(string $pattern): bool
    {
        return str_contains($pattern, '{{ActivityCode}}');
    }

    /**
     * @throws MultiBranchRuleViolation When the pattern has unsupported tokens or needs an activity code that is missing.
     */
    public static function render(string $pattern, int $year, string $branchCode, ?string $activityCode, int $number, int $padding): string
    {
        $unknown = self::unknownTokens($pattern);

        if ($unknown !== []) {
            throw MultiBranchRuleViolation::because('pattern_token_unknown', ['tokens' => implode(', ', $unknown)]);
        }

        if (self::usesActivity($pattern) && ($activityCode === null || $activityCode === '')) {
            throw MultiBranchRuleViolation::because('pattern_activity_missing');
        }

        $sequence = str_pad((string) $number, max(1, $padding), '0', STR_PAD_LEFT);
        $rendered = str_replace(['{{Year}}', '{{BranchCode}}', '{{ActivityCode}}'], [(string) $year, $branchCode, (string) $activityCode], $pattern);

        return str_contains($rendered, '{{Seq}}') ? str_replace('{{Seq}}', $sequence, $rendered) : $rendered.$sequence;
    }
}
