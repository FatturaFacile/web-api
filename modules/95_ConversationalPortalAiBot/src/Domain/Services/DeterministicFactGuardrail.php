<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Services;

use Modules\ConversationalPortalAiBot\Domain\Enums\FactKind;
use Modules\ConversationalPortalAiBot\Domain\Enums\GuardrailStatus;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\GuardrailResult;
use Modules\ConversationalPortalAiBot\Domain\ValueObjects\VerifiedFact;

/**
 * Deterministic output verifier. It extracts every monetary amount, percentage and stock quantity the candidate answer cites, and every order / invoice
 * status word, and checks them against the facts the tools read from the transactional database in the current conversation. A figure that no fact carries
 * is rewritten with the verified one when exactly one candidate exists, otherwise the answer is blocked so that the caller regenerates it under strict
 * grounding. Nothing here calls a model: the same text and facts always give the same verdict.
 */
final class DeterministicFactGuardrail
{
    private const float TOLERANCE = 0.005;

    private const string NUMBER = "/\d{1,3}(?:['’.,]\d{3})+(?:[.,]\d{1,2})?|\d+(?:[.,]\d{1,2})?/u";

    private const string CURRENCY = '(?:CHF|EUR|€|Fr\.|SFr\.|\$|USD)';

    /**
     * @param  list<VerifiedFact>  $facts
     * @param  array{stock_cues?: list<string>, statuses?: array<string, list<string>>}  $lexicon  Localized stock cue words and, per canonical status, the words that name it.
     */
    public function verify(string $text, array $facts, array $lexicon = []): GuardrailResult
    {
        $notes = [];
        $blocked = false;
        $corrected = false;

        $figures = $this->extractFigures($text, $lexicon['stock_cues'] ?? []);

        // Replace from the end so that the offsets of the earlier figures stay valid.
        foreach (array_reverse($figures) as $figure) {
            $candidates = array_values(array_filter($facts, static fn (VerifiedFact $fact): bool => $fact->kind === $figure['kind'] && is_float($fact->value)));

            foreach ($candidates as $fact) {
                if (abs((float) $fact->value - $figure['value']) < self::TOLERANCE) {
                    continue 2;
                }
            }

            $unique = array_values(array_unique(array_map(static fn (VerifiedFact $fact): float => round((float) $fact->value, 4), $candidates)));

            if (count($unique) === 1) {
                $replacement = $this->formatLike($unique[0], $figure['raw'], $figure['kind']);
                $text = mb_substr($text, 0, $figure['offset']).$replacement.mb_substr($text, $figure['offset'] + $figure['length']);
                $notes[] = ['type' => $figure['kind']->value, 'found' => $figure['raw'], 'expected' => $replacement];
                $corrected = true;

                continue;
            }

            $notes[] = ['type' => $figure['kind']->value, 'found' => $figure['raw'], 'expected' => null];
            $blocked = true;
        }

        [$text, $statusNotes, $statusBlocked, $statusCorrected] = $this->verifyStatuses($text, $facts, $lexicon['statuses'] ?? []);
        $notes = [...$notes, ...$statusNotes];
        $blocked = $blocked || $statusBlocked;
        $corrected = $corrected || $statusCorrected;

        $status = $blocked ? GuardrailStatus::Blocked : ($corrected ? GuardrailStatus::Corrected : GuardrailStatus::Verified);

        return new GuardrailResult($status, $text, $notes);
    }

    /**
     * Money, percentage and stock quantity figures of a text, in reading order.
     *
     * @param  list<string>  $stockCues
     * @return list<array{kind: FactKind, value: float, raw: string, offset: int, length: int}>
     */
    public function extractFigures(string $text, array $stockCues = []): array
    {
        if (preg_match_all(self::NUMBER, $text, $matches, PREG_OFFSET_CAPTURE) === false) {
            return [];
        }

        $figures = [];

        foreach ($matches[0] as [$raw, $byteOffset]) {
            $offset = mb_strlen(substr($text, 0, $byteOffset));
            $length = mb_strlen($raw);
            $before = mb_substr($text, max(0, $offset - 12), min(12, $offset));
            $after = mb_substr($text, $offset + $length, 14);
            $charBefore = mb_substr($text, $offset - 1, 1);
            $value = $this->parseNumber($raw);

            $currencyBefore = preg_match('/'.self::CURRENCY.'\s*$/u', $before) === 1;

            if ($value === null || (! $currencyBefore && $this->embeddedInReference($offset, $length, $text, $charBefore))) {
                continue;
            }

            $kind = match (true) {
                preg_match('/^\s*%/u', $after) === 1 => FactKind::Percent,
                $currencyBefore, preg_match('/^\s*'.self::CURRENCY.'/u', $after) === 1 => FactKind::Money,
                $this->nearStockCue($text, $offset, $length, $stockCues) => FactKind::Quantity,
                default => null,
            };

            if ($kind !== null) {
                $figures[] = ['kind' => $kind, 'value' => $value, 'raw' => $raw, 'offset' => $offset, 'length' => $length];
            }
        }

        return $figures;
    }

    public function parseNumber(string $raw): ?float
    {
        $number = str_replace(["'", '’', ' '], '', $raw);
        $hasDot = str_contains($number, '.');
        $hasComma = str_contains($number, ',');

        if ($hasDot && $hasComma) {
            $decimal = strrpos($number, '.') > strrpos($number, ',') ? '.' : ',';
            $thousands = $decimal === '.' ? ',' : '.';
            $number = str_replace($decimal, '#', str_replace($thousands, '', $number));
            $number = str_replace('#', '.', $number);
        } elseif ($hasDot || $hasComma) {
            $separator = $hasDot ? '.' : ',';
            $parts = explode($separator, $number);
            $last = (string) end($parts);

            $number = count($parts) > 2 || strlen($last) === 3 ? implode('', $parts) : $parts[0].'.'.$last;
        }

        return is_numeric($number) ? (float) $number : null;
    }

    private function embeddedInReference(int $offset, int $length, string $text, string $charBefore): bool
    {
        $charAfter = mb_substr($text, $offset + $length, 1);
        $nextTwo = mb_substr($text, $offset + $length, 2);

        return ($charBefore !== '' && preg_match('/[\p{L}\-\/]/u', $charBefore) === 1 && ! in_array($charBefore, [' '], true))
            || preg_match('/^[\-\/][\p{L}\d]/u', $nextTwo) === 1
            || preg_match('/^\p{L}/u', $charAfter) === 1
            || $charBefore === ':'
            || preg_match('/^:\d/u', $nextTwo) === 1
            || ($charAfter === '.' && preg_match('/^\.\d/u', $nextTwo) === 1);
    }

    /**
     * @param  list<string>  $stockCues
     */
    private function nearStockCue(string $text, int $offset, int $length, array $stockCues): bool
    {
        if ($stockCues === []) {
            return false;
        }

        $window = mb_strtolower(mb_substr($text, max(0, $offset - 18), min(18, $offset) + $length + 18));

        foreach ($stockCues as $cue) {
            if (str_contains($window, mb_strtolower($cue))) {
                return true;
            }
        }

        return false;
    }

    private function formatLike(float $value, string $original, FactKind $kind): string
    {
        $decimals = $kind === FactKind::Quantity && floor($value) === $value ? 0 : 2;

        if (str_contains($original, "'") || str_contains($original, '’')) {
            return number_format($value, $decimals, '.', "'");
        }

        $commaDecimal = preg_match('/,\d{1,2}$/', $original) === 1;
        $grouped = preg_match('/\d[.,\' ]\d{3}/', $original) === 1;

        return $commaDecimal
            ? number_format($value, $decimals, ',', $grouped ? '.' : '')
            : number_format($value, $decimals, '.', $grouped ? ',' : '');
    }

    /**
     * @param  list<VerifiedFact>  $facts
     * @param  array<string, list<string>>  $statusWords
     * @return array{0: string, 1: list<array{type: string, found: string, expected: string|null}>, 2: bool, 3: bool}
     */
    private function verifyStatuses(string $text, array $facts, array $statusWords): array
    {
        $allowed = array_values(array_unique(array_map(
            static fn (VerifiedFact $fact): string => (string) $fact->value,
            array_filter($facts, static fn (VerifiedFact $fact): bool => $fact->kind === FactKind::Status),
        )));

        if ($allowed === [] || $statusWords === []) {
            return [$text, [], false, false];
        }

        $notes = [];
        $blocked = false;
        $corrected = false;

        // Words of the verified statuses are masked first: "partially paid" must not be read as the status "paid" ("non pagata" as "pagata").
        $masks = [];

        foreach ($allowed as $canonical) {
            foreach ($statusWords[$canonical] ?? [] as $word) {
                $text = (string) preg_replace_callback('/(?<![\p{L}])'.preg_quote($word, '/').'(?![\p{L}])/iu', static function (array $match) use (&$masks): string {
                    $token = "\x1A".count($masks)."\x1A";
                    $masks[$token] = $match[0];

                    return $token;
                }, $text);
            }
        }

        foreach ($statusWords as $canonical => $words) {
            if (in_array($canonical, $allowed, true)) {
                continue;
            }

            foreach ($words as $word) {
                $pattern = '/(?<![\p{L}])'.preg_quote($word, '/').'(?![\p{L}])/iu';

                if (preg_match($pattern, $text) !== 1) {
                    continue;
                }

                $truth = count($allowed) === 1 ? ($statusWords[$allowed[0]][0] ?? null) : null;

                if ($truth !== null) {
                    $text = (string) preg_replace($pattern, $truth, $text);
                    $notes[] = ['type' => FactKind::Status->value, 'found' => $word, 'expected' => $truth];
                    $corrected = true;
                } else {
                    $notes[] = ['type' => FactKind::Status->value, 'found' => $word, 'expected' => null];
                    $blocked = true;
                }
            }
        }

        return [strtr($text, $masks), $notes, $blocked, $corrected];
    }
}
