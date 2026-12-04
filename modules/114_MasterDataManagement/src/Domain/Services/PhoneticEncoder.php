<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Services;

/**
 * Phonetic key of a normalised name, written for Italian, Swiss German and French company names (PHP's own `metaphone()` is English only and
 * deprecated since PHP 8.6). Every word is reduced to its consonant skeleton after the common spelling variants are folded together
 * (ph = f, ch/c/k/q = k, sc(e|i)/sh/sch = x, z/zz/tz = s, ue/oe/ae = u/o/a, doubled letters, silent h), words are sorted so that "Mario Rossi" and
 * "Rossi Mario" collide. Names that sound alike but are spelt differently ("Pizzeria Da Luigi" / "Pizeria Daluigi", "Müller" / "Mueller") share the key.
 * On PostgreSQL the candidate load also uses `dmetaphone()` of fuzzystrmatch as a prefilter; scoring always uses this key.
 */
final class PhoneticEncoder
{
    private const int MAX_LENGTH = 120;

    /**
     * Ordered replacements applied to a lowercase ASCII word (longest patterns first).
     *
     * @var array<string, string>
     */
    private const array FOLDS = [
        'sch' => 'x', 'sce' => 'xe', 'sci' => 'xi', 'sh' => 'x', 'ch' => 'k', 'ph' => 'f', 'gh' => 'g', 'ck' => 'k',
        'tz' => 's', 'zz' => 's', 'ue' => 'u', 'oe' => 'o', 'ae' => 'a', 'ce' => 'se', 'ci' => 'si', 'cy' => 'si',
        'c' => 'k', 'q' => 'k', 'z' => 's', 'w' => 'v', 'j' => 'g', 'y' => 'i', 'h' => '',
    ];

    public static function encode(string $normalizedName): string
    {
        $codes = [];
        foreach (NameNormalizer::tokens($normalizedName) as $token) {
            $code = self::word($token);
            $codes[] = $code !== '' ? $code : strtoupper($token);
        }

        sort($codes);

        return substr(implode(' ', $codes), 0, self::MAX_LENGTH);
    }

    private static function word(string $word): string
    {
        $word = strtr(strtolower((string) preg_replace('/[^a-z0-9]/i', '', $word)), self::FOLDS);
        $word = (string) preg_replace('/(.)\1+/', '$1', $word);

        if ($word === '') {
            return '';
        }

        // The first letter is kept even when it is a vowel, every later vowel is dropped.
        return strtoupper($word[0].(string) preg_replace('/[aeiou]/', '', substr($word, 1)));
    }
}
