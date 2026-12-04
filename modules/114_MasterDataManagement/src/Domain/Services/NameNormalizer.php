<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Services;

use Illuminate\Support\Str;

/**
 * Canonical form of a company or person name for comparison: lowercase, accents folded (Müller = Muller, Società = Societa), punctuation
 * dropped (S.r.l. = srl) and legal entity suffixes removed (S.r.l., S.p.A., AG, SA, GmbH, Sagl…), so that "Rossi Costruzioni S.r.l." and
 * "ROSSI COSTRUZIONI SRL" are the same key.
 */
final class NameNormalizer
{
    /**
     * Single-token suffixes removed wherever they stand in the name.
     */
    private const array SUFFIX_TOKENS = ['srl', 'srls', 'spa', 'sapa', 'sas', 'snc', 'sa', 'sagl', 'gmbh', 'ag', 'sarl', 'scarl', 'scrl', 'ltd', 'llc', 'inc', 'kg', 'ohg', 'sc', 'ss'];

    /**
     * Multi-word long forms removed as a whole (accents already folded).
     */
    private const array SUFFIX_PHRASES = [
        'societa a responsabilita limitata semplificata', 'societa a responsabilita limitata', 'societa per azioni', 'societa in nome collettivo',
        'societa in accomandita semplice', 'societa anonima', 'societe anonyme', 'societe a responsabilite limitee', 'societa a garanzia limitata',
        'gesellschaft mit beschrankter haftung', 'aktiengesellschaft', 'ditta individuale', 'impresa individuale',
    ];

    public static function normalize(?string $name): string
    {
        $flat = mb_strtolower(Str::ascii(trim((string) $name)));
        $flat = (string) preg_replace('/[.\']/', '', $flat);
        $flat = trim((string) preg_replace('/[^a-z0-9]+/', ' ', $flat));

        if ($flat === '') {
            return '';
        }

        $padded = ' '.$flat.' ';
        foreach (self::SUFFIX_PHRASES as $phrase) {
            $padded = str_replace(' '.$phrase.' ', ' ', $padded);
        }

        $tokens = array_values(array_filter(
            explode(' ', trim($padded)),
            static fn (string $token): bool => $token !== '' && ! in_array($token, self::SUFFIX_TOKENS, true),
        ));

        // A name made only of a suffix keeps its letters instead of becoming empty.
        return $tokens === [] ? $flat : implode(' ', $tokens);
    }

    /**
     * @return list<string>
     */
    public static function tokens(string $normalized): array
    {
        return $normalized === '' ? [] : array_values(array_filter(explode(' ', $normalized), static fn (string $t): bool => $t !== ''));
    }
}
