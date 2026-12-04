<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Services;

use Modules\Platform\Localization\Customizer\Domain\ValueObjects\PlaceholderValidationResult;

/**
 * Compares the placeholders of a customised text with those of the system text, so a tenant can reword a label but can never
 * break it: `{{name}}`, `{name}`, `{0}` and the ICU `{count, plural, one {…} other {…}}` / `select` blocks (with nested
 * placeholders) must all survive, none may be renamed or invented, and the braces must be balanced.
 *
 * @phpstan-type Placeholder array{token: string, name: string, style: string, type: string, branches: list<string>}
 * @phpstan-type ExtractedPlaceholders array{placeholders: array<string, Placeholder>, errors: list<array{code: string, placeholder: string|null}>}
 */
final class IcuPlaceholderValidator
{
    private const array BRANCH_TYPES = ['plural', 'select', 'selectordinal'];

    private const array FORMAT_TYPES = ['number', 'date', 'time'];

    private const string NAME = '[A-Za-z_][A-Za-z0-9_.\-]*|\d+';

    public function validate(string $source, string $candidate): PlaceholderValidationResult
    {
        $required = $this->extract($source)['placeholders'];
        $actual = $this->extract($candidate);
        $requiredTokens = array_values(array_map(static fn (array $placeholder): string => $placeholder['token'], $required));

        if ($actual['errors'] !== []) {
            return new PlaceholderValidationResult($actual['errors'], $requiredTokens);
        }

        $errors = [];
        $found = $actual['placeholders'];

        foreach ($required as $id => $placeholder) {
            $match = $this->counterpart($found, $placeholder);

            if ($match === null) {
                $errors[] = ['code' => 'missing_placeholder', 'placeholder' => $placeholder['token']];

                continue;
            }

            if ($placeholder['style'] === 'icu' && $match['style'] === 'icu') {
                if ($placeholder['type'] !== $match['type']) {
                    $errors[] = ['code' => 'icu_type_mismatch', 'placeholder' => $placeholder['name']];
                } elseif (in_array($match['type'], self::BRANCH_TYPES, true) && ! in_array('other', $match['branches'], true)) {
                    $errors[] = ['code' => 'icu_missing_other', 'placeholder' => $placeholder['name']];
                }
            } elseif ($placeholder['style'] === 'icu') {
                $errors[] = ['code' => 'icu_type_mismatch', 'placeholder' => $placeholder['name']];
            }
        }

        foreach ($found as $placeholder) {
            if ($this->counterpart($required, $placeholder) === null) {
                $errors[] = ['code' => 'unknown_placeholder', 'placeholder' => $placeholder['token']];
            }
        }

        return new PlaceholderValidationResult($errors, $requiredTokens);
    }

    /**
     * The placeholders of a text, in order of appearance, for the editor chips and the metadata of the bundle.
     *
     * @return list<array{token: string, name: string, style: string, type: string}>
     */
    public function placeholders(string $text): array
    {
        return array_values(array_map(
            static fn (array $placeholder): array => ['token' => $placeholder['token'], 'name' => $placeholder['name'], 'style' => $placeholder['style'], 'type' => $placeholder['type']],
            $this->extract($text)['placeholders'],
        ));
    }

    /**
     * @return ExtractedPlaceholders
     */
    public function extract(string $text): array
    {
        $found = [];
        $errors = [];
        $this->scan($text, $found, $errors);

        // `{count}` written inside the branches of a `{count, plural, …}` is the same variable, not another one.
        foreach ($found as $id => $placeholder) {
            if ($placeholder['style'] === 'simple' && isset($found['i:'.$placeholder['name']])) {
                unset($found[$id]);
            }
        }

        return ['placeholders' => $found, 'errors' => $errors];
    }

    /**
     * A mustache placeholder only matches a mustache one; `{name}` and ICU blocks match by name.
     *
     * @param  array<string, Placeholder>  $pool
     * @param  Placeholder  $needle
     * @return Placeholder|null
     */
    private function counterpart(array $pool, array $needle): ?array
    {
        if ($needle['style'] === 'mustache') {
            return $pool['m:'.$needle['name']] ?? null;
        }

        return $pool['i:'.$needle['name']] ?? $pool['s:'.$needle['name']] ?? null;
    }

    /**
     * @param  array<string, Placeholder>  $found
     * @param  list<array{code: string, placeholder: string|null}>  $errors
     */
    private function scan(string $text, array &$found, array &$errors): void
    {
        $length = strlen($text);
        $i = 0;

        while ($i < $length) {
            $char = $text[$i];

            if ($char === '}') {
                $errors[] = ['code' => 'unbalanced_braces', 'placeholder' => null];
                $i++;

                continue;
            }

            if ($char !== '{') {
                $i++;

                continue;
            }

            if (($text[$i + 1] ?? '') === '{') {
                $end = strpos($text, '}}', $i + 2);

                if ($end === false) {
                    $errors[] = ['code' => 'unbalanced_braces', 'placeholder' => null];

                    return;
                }

                $token = substr($text, $i, $end + 2 - $i);
                $name = trim(substr($text, $i + 2, $end - $i - 2));

                if (preg_match('/^(?:'.self::NAME.')$/', $name) === 1) {
                    $found['m:'.$name] = ['token' => $token, 'name' => $name, 'style' => 'mustache', 'type' => 'mustache', 'branches' => []];
                } else {
                    $errors[] = ['code' => 'malformed_placeholder', 'placeholder' => $token];
                }

                $i = $end + 2;

                continue;
            }

            $close = $this->matchingBrace($text, $i);

            if ($close === null) {
                $errors[] = ['code' => 'unbalanced_braces', 'placeholder' => null];

                return;
            }

            $this->parseBody(substr($text, $i + 1, $close - $i - 1), substr($text, $i, $close - $i + 1), $found, $errors);
            $i = $close + 1;
        }
    }

    /**
     * The offset of the brace that closes the one opened at $open, null when the text ends first.
     */
    private function matchingBrace(string $text, int $open): ?int
    {
        $depth = 0;
        $length = strlen($text);

        for ($j = $open; $j < $length; $j++) {
            if ($text[$j] === '{') {
                $depth++;
            } elseif ($text[$j] === '}') {
                $depth--;

                if ($depth === 0) {
                    return $j;
                }
            }
        }

        return null;
    }

    /**
     * @param  array<string, Placeholder>  $found
     * @param  list<array{code: string, placeholder: string|null}>  $errors
     */
    private function parseBody(string $body, string $token, array &$found, array &$errors): void
    {
        $comma = strpos($body, ',');

        if ($comma === false) {
            $name = trim($body);

            if (preg_match('/^(?:'.self::NAME.')$/', $name) !== 1) {
                $errors[] = ['code' => 'malformed_placeholder', 'placeholder' => $token];

                return;
            }

            $found['s:'.$name] = ['token' => $token, 'name' => $name, 'style' => 'simple', 'type' => 'simple', 'branches' => []];

            return;
        }

        $name = trim(substr($body, 0, $comma));
        $rest = ltrim(substr($body, $comma + 1));

        if (preg_match('/^(?:'.self::NAME.')$/', $name) !== 1 || preg_match('/^([A-Za-z]+)\s*(?:,(.*))?$/s', $rest, $parts) !== 1) {
            $errors[] = ['code' => 'malformed_placeholder', 'placeholder' => $token];

            return;
        }

        $type = strtolower($parts[1]);
        $tail = $parts[2] ?? '';

        if (in_array($type, self::FORMAT_TYPES, true)) {
            $found['i:'.$name] = ['token' => $token, 'name' => $name, 'style' => 'icu', 'type' => $type, 'branches' => []];

            return;
        }

        if (! in_array($type, self::BRANCH_TYPES, true)) {
            $errors[] = ['code' => 'malformed_placeholder', 'placeholder' => $token];

            return;
        }

        $branches = $this->parseBranches((string) preg_replace('/^\s*offset:\s*\d+/', '', $tail), $found, $errors);

        if ($branches === null || $branches === []) {
            $errors[] = ['code' => 'malformed_placeholder', 'placeholder' => $token];

            return;
        }

        $found['i:'.$name] = ['token' => $token, 'name' => $name, 'style' => 'icu', 'type' => $type, 'branches' => $branches];
    }

    /**
     * @param  array<string, Placeholder>  $found
     * @param  list<array{code: string, placeholder: string|null}>  $errors
     * @return list<string>|null null when the branches are malformed
     */
    private function parseBranches(string $tail, array &$found, array &$errors): ?array
    {
        $branches = [];
        $offset = 0;
        $length = strlen($tail);

        while ($offset < $length) {
            if (trim(substr($tail, $offset)) === '') {
                break;
            }

            if (preg_match('/\G\s*(=\d+|[A-Za-z]+)\s*\{/', $tail, $selector, 0, $offset) !== 1) {
                return null;
            }

            $open = $offset + strlen($selector[0]) - 1;
            $close = $this->matchingBrace($tail, $open);

            if ($close === null) {
                return null;
            }

            $branches[] = $selector[1];
            $this->scan(substr($tail, $open + 1, $close - $open - 1), $found, $errors);
            $offset = $close + 1;
        }

        return $branches;
    }
}
