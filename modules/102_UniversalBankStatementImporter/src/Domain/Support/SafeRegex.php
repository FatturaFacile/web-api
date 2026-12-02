<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Support;

use Modules\UniversalBankStatementImporter\Domain\Exceptions\InvalidRegexException;

/**
 * Bounded PCRE execution for user written rules. Patterns are stored without delimiters and always run case-insensitive and Unicode aware (`iu`).
 * A pattern is validated on compilation, limited in length, and executed against a truncated subject with a low backtrack limit, so a pathological
 * expression (`(a+)+$`) is refused instead of stalling the request.
 */
final class SafeRegex
{
    public const int MAX_PATTERN_LENGTH = 500;

    public const int MAX_SUBJECT_LENGTH = 4000;

    private const int BACKTRACK_LIMIT = 100000;

    /**
     * The delimited pattern, or an exception when it is not valid.
     *
     * @throws InvalidRegexException
     */
    public static function compile(string $pattern): string
    {
        if (trim($pattern) === '') {
            throw new InvalidRegexException('regex_empty');
        }

        if (mb_strlen($pattern) > self::MAX_PATTERN_LENGTH) {
            throw new InvalidRegexException('regex_too_long');
        }

        $compiled = '~'.(string) preg_replace('/(?<!\\\\)~/', '\\~', $pattern).'~iu';
        $failure = null;

        set_error_handler(static function (int $severity, string $message) use (&$failure): bool {
            $failure = (string) preg_replace('/^preg_match\(\):\s*/', '', $message);

            return true;
        });

        try {
            $result = preg_match($compiled, '');
        } finally {
            restore_error_handler();
        }

        if ($result === false || $failure !== null) {
            throw new InvalidRegexException('regex_invalid', (string) $failure);
        }

        return $compiled;
    }

    public static function isValid(string $pattern): bool
    {
        try {
            self::compile($pattern);

            return true;
        } catch (InvalidRegexException) {
            return false;
        }
    }

    /**
     * First match of the pattern in the subject, with character offsets (not bytes), numbered and named groups. null when it does not match.
     *
     * @return array{text: string, start: int, length: int, groups: array<int, string|null>, named: array<string, string|null>}|null
     *
     * @throws InvalidRegexException when the pattern is invalid or exceeds the execution limits
     */
    public static function match(string $pattern, string $subject): ?array
    {
        $compiled = self::compile($pattern);
        $subject = mb_substr($subject, 0, self::MAX_SUBJECT_LENGTH);
        // The JIT does not count backtracking steps: it is switched off for the run so the backtrack limit is what stops a pathological pattern.
        $previousLimit = ini_set('pcre.backtrack_limit', (string) self::BACKTRACK_LIMIT);
        $previousJit = ini_set('pcre.jit', '0');

        try {
            $result = preg_match($compiled, $subject, $matches, PREG_OFFSET_CAPTURE | PREG_UNMATCHED_AS_NULL);
            $error = preg_last_error();
        } finally {
            if ($previousLimit !== false) {
                ini_set('pcre.backtrack_limit', $previousLimit);
            }

            if ($previousJit !== false) {
                ini_set('pcre.jit', $previousJit);
            }
        }

        if ($result === false || $error !== PREG_NO_ERROR) {
            throw new InvalidRegexException('regex_limit_exceeded', (string) preg_last_error_msg());
        }

        if ($result === 0) {
            return null;
        }

        $groups = [];
        $named = [];

        foreach ($matches as $key => $entry) {
            $value = $entry[0];

            if (is_int($key)) {
                if ($key > 0) {
                    $groups[$key] = $value;
                }

                continue;
            }

            $named[$key] = $value;
        }

        [$text, $offset] = $matches[0];

        return [
            'text' => (string) $text,
            'start' => mb_strlen(substr($subject, 0, (int) $offset)),
            'length' => mb_strlen((string) $text),
            'groups' => $groups,
            'named' => $named,
        ];
    }

    /**
     * The value a rule extracts: the chosen group (number or name), else the first group, else the whole match.
     *
     * @param  array{text: string, start: int, length: int, groups: array<int, string|null>, named: array<string, string|null>}  $match
     */
    public static function extract(array $match, ?string $group): ?string
    {
        if ($group !== null && $group !== '') {
            $value = ctype_digit($group)
                ? ((int) $group === 0 ? $match['text'] : ($match['groups'][(int) $group] ?? null))
                : ($match['named'][$group] ?? null);
        } else {
            $value = $match['groups'][1] ?? $match['text'];
        }

        $value = $value === null ? null : trim($value);

        return $value === '' ? null : $value;
    }
}
