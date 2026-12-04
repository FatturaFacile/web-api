<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Services;

/**
 * Trigram similarity with the semantics of PostgreSQL pg_trgm `similarity()`: every word is padded with two blanks in front and one behind,
 * the sets of three-character groups are compared and the result is |A ∩ B| / |A ∪ B| (0 to 1). Running the same measure in the application
 * keeps the ranking identical on SQLite, where pg_trgm does not exist, and on PostgreSQL, where it prefilters the candidates.
 */
final class TrigramSimilarity
{
    public static function between(string $left, string $right): float
    {
        $a = self::trigrams($left);
        $b = self::trigrams($right);

        if ($a === [] || $b === []) {
            return 0.0;
        }

        $shared = count(array_intersect_key($a, $b));
        $union = count($a) + count($b) - $shared;

        return $union === 0 ? 0.0 : $shared / $union;
    }

    /**
     * @return array<string, true>
     */
    public static function trigrams(string $text): array
    {
        $set = [];
        foreach (NameNormalizer::tokens(mb_strtolower(trim($text))) as $word) {
            $padded = '  '.$word.' ';
            $length = mb_strlen($padded);
            for ($index = 0; $index + 3 <= $length; $index++) {
                $set[mb_substr($padded, $index, 3)] = true;
            }
        }

        return $set;
    }
}
