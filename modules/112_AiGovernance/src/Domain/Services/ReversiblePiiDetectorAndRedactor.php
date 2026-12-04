<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Services;

use Modules\AiGovernance\Domain\Enums\PiiEntityType;

/**
 * Hybrid detector of personal data: deterministic patterns with check digits (IBAN mod 97, AVS EAN-13, UID mod 11, Codice Fiscale, Partita IVA, Luhn),
 * the dictionary of names of the tenant and salutation / company form heuristics. The detected values are replaced by placeholders: the same value
 * gets the same placeholder inside one text ([IBAN_1] everywhere), so the model can still reason about "the same account". The mapping that
 * reverses the replacement is returned to the caller (the vault keeps it for a few minutes) and `rehydrate()` applies it to the answer.
 *
 * The domain service is pure: no database, cache or framework.
 */
final class ReversiblePiiDetectorAndRedactor
{
    private const string NAME_CHARS = '\\p{L}\\p{N}';

    private const string SALUTATIONS = 'Sig\\.ra|Sig\\.na|Sig\\.|Sigg\\.|Dott\\.ssa|Dott\\.|Dr\\.|Avv\\.|Ing\\.|Prof\\.|Herr|Frau|Monsieur|Madame|Mme|Mr\\.?|Mrs\\.?|Ms\\.?';

    private const string COMPANY_FORMS = 'S\\.p\\.A\\.|SpA|S\\.r\\.l\\.|Srl|S\\.n\\.c\\.|SNC|S\\.a\\.s\\.|SAS|S\\.A\\.|SA|GmbH|AG|Sàrl|SARL|Sagl|Ltd|LLC';

    /**
     * Finds every personal datum, resolves overlaps (the more specific identifier wins) and returns them by position.
     *
     * @return list<DetectedEntity>
     */
    public function detect(string $text, RedactionOptions $options): array
    {
        if (trim($text) === '') {
            return [];
        }

        $candidates = [];

        foreach (PiiEntityType::cases() as $type) {
            if (! $options->detects($type)) {
                continue;
            }

            foreach ($this->candidatesOf($type, $text, $options) as $candidate) {
                $candidates[] = $candidate;
            }

            foreach ($options->customPatterns[$type->value] ?? [] as $pattern) {
                foreach ($this->matchAll($pattern, $text, $type, 0) as $candidate) {
                    $candidates[] = $candidate;
                }
            }
        }

        return $this->resolveOverlaps($candidates);
    }

    /**
     * Pseudonymises the text. The same (normalised) value always maps to the same placeholder.
     */
    public function redact(string $text, RedactionOptions $options): RedactionResult
    {
        $entities = $this->detect($text, $options);
        $tokens = [];
        $counters = [];
        $mapping = [];
        $counts = [];
        $redacted = '';
        $cursor = 0;

        foreach ($entities as $entity) {
            $key = $entity->type->value.'|'.$this->normalise($entity);

            if (! isset($tokens[$key])) {
                $counters[$entity->type->value] = ($counters[$entity->type->value] ?? 0) + 1;
                $tokens[$key] = '['.$entity->type->value.'_'.$counters[$entity->type->value].']';
                $mapping[$tokens[$key]] = $entity->value;
            }

            $counts[$entity->type->value] = ($counts[$entity->type->value] ?? 0) + 1;
            $redacted .= substr($text, $cursor, $entity->start - $cursor).$tokens[$key];
            $cursor = $entity->end;
        }

        $redacted .= substr($text, $cursor);

        return new RedactionResult($text, $redacted, $mapping, $counts, $entities);
    }

    /**
     * Puts the original values back into a text that contains placeholders. Placeholders the model wrapped in markdown (**[IBAN_1]**),
     * escaped (\[IBAN_1\]), spaced ([ IBAN_1 ]), lower-cased or wrote without brackets (IBAN_1) are restored too; unknown ones stay as they are.
     *
     * @param  array<string, string>  $mapping  placeholder => original value
     */
    public function rehydrate(string $text, array $mapping): string
    {
        if ($mapping === [] || $text === '') {
            return $text;
        }

        $types = implode('|', PiiEntityType::values());

        $text = (string) preg_replace_callback(
            '/\\\\?\[\s*('.$types.')[_\s\-]?(\d+)\s*\\\\?\]/i',
            static fn (array $m): string => $mapping['['.strtoupper($m[1]).'_'.$m[2].']'] ?? $m[0],
            $text,
        );

        return (string) preg_replace_callback(
            '/(?<![\p{L}\p{N}_\[])('.$types.')_(\d+)(?![\p{L}\p{N}_\]])/u',
            static fn (array $m): string => $mapping['['.strtoupper($m[1]).'_'.$m[2].']'] ?? $m[0],
            $text,
        );
    }

    /**
     * Placeholders still present in a text (to tell the model answered with tokens that the mapping does not know).
     *
     * @return list<string>
     */
    public function placeholdersIn(string $text): array
    {
        preg_match_all('/\[(?:'.implode('|', PiiEntityType::values()).')_\d+\]/', $text, $found);

        return array_values(array_unique($found[0]));
    }

    /**
     * @return list<DetectedEntity>
     */
    private function candidatesOf(PiiEntityType $type, string $text, RedactionOptions $options): array
    {
        return match ($type) {
            PiiEntityType::IBAN => $this->ibans($text),
            PiiEntityType::AVS => $this->matchAll('/(?<![\d.])756[.\s]?\d{4}[.\s]?\d{4}[.\s]?\d{2}(?!\d)/', $text, $type, 0, PiiChecksums::avsValid(...)),
            PiiEntityType::UID => $this->matchAll('/(?<![\p{L}\p{N}])CHE[-\s]?\d{3}[.\s]?\d{3}[.\s]?\d{3}(?:\s?(?:MWST|TVA|IVA|HR))?(?![\p{L}\p{N}])/iu', $text, $type, 0),
            PiiEntityType::CF => $this->matchAll('/(?<![\p{L}\p{N}])[A-Z]{6}[0-9LMNPQRSTUV]{2}[A-EHLMPR-T][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z](?![\p{L}\p{N}])/i', $text, $type, 0, PiiChecksums::codiceFiscaleValid(...)),
            PiiEntityType::PIVA => $this->matchAll('/(?<![\d.\p{L}])(?:IT\s?)?\d{11}(?!\d)/iu', $text, $type, 0, PiiChecksums::partitaIvaValid(...)),
            PiiEntityType::EMAIL => $this->matchAll('/[\p{L}\p{N}._%+\-]+@[\p{L}\p{N}.\-]+\.[\p{L}]{2,}/u', $text, $type, 0),
            PiiEntityType::PHONE => $this->phones($text),
            PiiEntityType::CARD => $this->matchAll('/(?<![\d])(?:\d[ \-]?){13,19}(?!\d)/', $text, $type, 0, PiiChecksums::luhnValid(...)),
            PiiEntityType::DOB => $this->datesOfBirth($text),
            PiiEntityType::IP => $this->ipAddresses($text),
            PiiEntityType::ADDR => $this->addresses($text),
            PiiEntityType::PER => $this->persons($text, $options),
            PiiEntityType::ORG => $this->organizations($text, $options),
        };
    }

    /**
     * IBANs with or without group spaces: the candidate is cut at the length of its country and validated with the mod 97 check.
     *
     * @return list<DetectedEntity>
     */
    private function ibans(string $text): array
    {
        $found = [];

        if (preg_match_all('/(?<![A-Z0-9])[A-Z]{2}\d{2}(?:[ ]?[A-Z0-9]){11,30}/', $text, $matches, PREG_OFFSET_CAPTURE) === false) {
            return [];
        }

        foreach ($matches[0] as [$candidate, $offset]) {
            $compact = (string) preg_replace('/\s+/', '', $candidate);
            $length = PiiChecksums::ibanLength(substr($compact, 0, 2));
            $lengths = $length !== null ? [$length] : range(min(34, strlen($compact)), 15);

            foreach ($lengths as $wanted) {
                if ($wanted > strlen($compact) || ! PiiChecksums::ibanValid(substr($compact, 0, $wanted))) {
                    continue;
                }

                $end = $this->offsetAfterCharacters($candidate, $wanted);
                $found[] = new DetectedEntity(PiiEntityType::IBAN, substr($candidate, 0, $end), $offset, $offset + $end);

                break;
            }
        }

        return $found;
    }

    /**
     * Byte offset in $text just after its $count-th non-space character.
     */
    private function offsetAfterCharacters(string $text, int $count): int
    {
        $seen = 0;

        for ($i = 0, $length = strlen($text); $i < $length; $i++) {
            if ($text[$i] !== ' ' && ! ctype_space($text[$i])) {
                $seen++;
            }

            if ($seen === $count) {
                return $i + 1;
            }
        }

        return $length;
    }

    /**
     * @return list<DetectedEntity>
     */
    private function phones(string $text): array
    {
        $patterns = [
            // International: +41 79 123 45 67, 0041 79 ..., +39 333 1234567, +41 (0)79 ...
            '/(?<![\w.])(?:\+|00)\d{1,3}[\s.\-]?(?:\(0\)[\s.\-]?)?\d{1,4}(?:[\s.\-]?\d{2,4}){2,4}(?!\d)/',
            // Swiss national: 079 123 45 67, 031 123 45 67
            '/(?<![\w.+])0[1-9]\d[\s.\-]?\d{3}[\s.\-]?\d{2}[\s.\-]?\d{2}(?!\d)/',
            // Italian mobile: 333 1234567
            '/(?<![\w.+])3\d{2}[\s.\-]?\d{6,7}(?!\d)/',
        ];
        $found = [];

        foreach ($patterns as $pattern) {
            foreach ($this->matchAll($pattern, $text, PiiEntityType::PHONE, 0, static function (string $value): bool {
                $digits = strlen((string) preg_replace('/\D/', '', $value));

                return $digits >= 9 && $digits <= 15;
            }) as $candidate) {
                $found[] = $candidate;
            }
        }

        return $found;
    }

    /**
     * Dates written after a birth keyword (nato il, geboren am, né le, born on, DOB).
     *
     * @return list<DetectedEntity>
     */
    private function datesOfBirth(string $text): array
    {
        $date = '(?:0?[1-9]|[12]\d|3[01])[.\/\-](?:0?[1-9]|1[0-2])[.\/\-](?:19|20)\d{2}|(?:19|20)\d{2}-\d{2}-\d{2}';

        return $this->matchAll(
            '/(?:nato|nata|nascita|geboren|geb\.|né|née|naissance|born|birth|dob)[^\d\n]{0,25}('.$date.')/iu',
            $text,
            PiiEntityType::DOB,
            1,
        );
    }

    /**
     * @return list<DetectedEntity>
     */
    private function ipAddresses(string $text): array
    {
        return [
            ...$this->matchAll('/(?<![\d.])(?:(?:25[0-5]|2[0-4]\d|1?\d?\d)\.){3}(?:25[0-5]|2[0-4]\d|1?\d?\d)(?!\d)(?!\.\d)/', $text, PiiEntityType::IP, 0),
            ...$this->matchAll('/(?<![\p{L}\p{N}:])(?:[0-9a-f]{1,4}:){3,7}[0-9a-f]{1,4}(?![\p{L}\p{N}:])/i', $text, PiiEntityType::IP, 0),
        ];
    }

    /**
     * Street addresses (IT, FR, DE styles) and postal codes written with their label.
     *
     * @return list<DetectedEntity>
     */
    private function addresses(string $text): array
    {
        $street = '(?:Via|Viale|Piazza|Piazzale|Corso|Vicolo|Strada|Largo|Rue|Avenue|Chemin|Route|Place|Strasse|Straße|Gasse)\s+[\p{L}\'.\-]+(?:\s+[\p{L}\'.\-]+){0,3}?,?\s*(?:n\.\s*)?\d{1,4}[a-zA-Z]?(?![\p{L}\p{N}])';
        $german = '[\p{Lu}][\p{L}\-]+(?:strasse|straße|gasse|weg|platz)\s+\d{1,4}[a-zA-Z]?(?![\p{L}\p{N}])';
        $postal = '(?:CAP|NPA|PLZ|CP|CH-|I-|D-)\s?\d{4,5}(?:\s+[\p{Lu}][\p{L}\-]+)?';

        return [
            ...$this->matchAll('/(?<![\p{L}\p{N}])'.$street.'/u', $text, PiiEntityType::ADDR, 0),
            ...$this->matchAll('/(?<![\p{L}\p{N}])'.$german.'/iu', $text, PiiEntityType::ADDR, 0),
            ...$this->matchAll('/(?<![\p{L}\p{N}])'.$postal.'/u', $text, PiiEntityType::ADDR, 0),
        ];
    }

    /**
     * Names of the tenant dictionary and the name after a salutation (Sig., Herr, Frau, Monsieur, Madame, Dott., Avv.).
     *
     * @return list<DetectedEntity>
     */
    private function persons(string $text, RedactionOptions $options): array
    {
        $found = $this->dictionaryMatches($text, $options->persons, PiiEntityType::PER);

        $name = "[\\p{Lu}][\\p{L}'\\-]+(?:\\s+[\\p{Lu}][\\p{L}'\\-]+){0,2}";

        $known = $found;

        foreach ($this->matchAll('/(?<![\p{L}])(?:'.self::SALUTATIONS.')\s+('.$name.')/u', $text, PiiEntityType::PER, 1) as $candidate) {
            if (! $this->overlapsAny($candidate, $known)) {
                $found[] = $candidate;
            }
        }

        return $found;
    }

    /**
     * Company names of the tenant dictionary and names that end with a company form (Srl, SpA, SA, GmbH, AG).
     *
     * @return list<DetectedEntity>
     */
    private function organizations(string $text, RedactionOptions $options): array
    {
        $found = $this->dictionaryMatches($text, $options->organizations, PiiEntityType::ORG);

        $word = "[\\p{Lu}][\\p{L}&'\\-]*";

        $known = $found;

        foreach ($this->matchAll('/(?<![\p{L}\p{N}])((?:'.$word.'\s+){1,3}(?:'.self::COMPANY_FORMS.'))(?![\p{L}\p{N}])/u', $text, PiiEntityType::ORG, 1) as $candidate) {
            // A name of the dictionary is exact: a longer guess around it (a leading "Fattura") must not swallow it.
            if (! $this->overlapsAny($candidate, $known)) {
                $found[] = $candidate;
            }
        }

        return $found;
    }

    /**
     * @param  list<string>  $names
     * @return list<DetectedEntity>
     */
    private function dictionaryMatches(string $text, array $names, PiiEntityType $type): array
    {
        $names = array_values(array_unique(array_filter(array_map(static fn (string $name): string => trim((string) preg_replace('/\s+/u', ' ', $name)), $names), static fn (string $name): bool => mb_strlen($name) >= 3)));

        if ($names === []) {
            return [];
        }

        $found = [];

        foreach (array_chunk($names, 200) as $chunk) {
            usort($chunk, static fn (string $a, string $b): int => strlen($b) <=> strlen($a));
            $alternatives = implode('|', array_map(static fn (string $name): string => str_replace(' ', '\s+', preg_quote($name, '/')), $chunk));

            foreach ($this->matchAll('/(?<!['.self::NAME_CHARS.'])(?:'.$alternatives.')(?!['.self::NAME_CHARS.'])/iu', $text, $type, 0) as $candidate) {
                $found[] = $candidate;
            }
        }

        return $found;
    }

    /**
     * @param  null|callable(string): bool  $validator
     * @return list<DetectedEntity>
     */
    private function matchAll(string $pattern, string $text, PiiEntityType $type, int $group, ?callable $validator = null): array
    {
        if (@preg_match_all($pattern, $text, $matches, PREG_OFFSET_CAPTURE) === false) {
            return [];
        }

        $found = [];

        foreach ($matches[$group] ?? [] as [$value, $offset]) {
            if (! is_string($value) || $value === '' || $offset < 0) {
                continue;
            }

            $value = rtrim($value);

            if ($validator !== null && ! $validator($value)) {
                continue;
            }

            $found[] = new DetectedEntity($type, $value, $offset, $offset + strlen($value));
        }

        return $found;
    }

    /**
     * @param  list<DetectedEntity>  $others
     */
    private function overlapsAny(DetectedEntity $entity, array $others): bool
    {
        foreach ($others as $other) {
            if ($entity->start < $other->end && $other->start < $entity->end) {
                return true;
            }
        }

        return false;
    }

    /**
     * @param  list<DetectedEntity>  $candidates
     * @return list<DetectedEntity>
     */
    private function resolveOverlaps(array $candidates): array
    {
        usort($candidates, static fn (DetectedEntity $a, DetectedEntity $b): int => [$b->type->priority(), $b->length(), $a->start] <=> [$a->type->priority(), $a->length(), $b->start]);

        $accepted = [];

        foreach ($candidates as $candidate) {
            foreach ($accepted as $taken) {
                if ($candidate->start < $taken->end && $taken->start < $candidate->end) {
                    continue 2;
                }
            }

            $accepted[] = $candidate;
        }

        usort($accepted, static fn (DetectedEntity $a, DetectedEntity $b): int => $a->start <=> $b->start);

        return $accepted;
    }

    private function normalise(DetectedEntity $entity): string
    {
        $value = $entity->value;

        return match ($entity->type) {
            PiiEntityType::IBAN, PiiEntityType::CF, PiiEntityType::UID => strtoupper((string) preg_replace('/[\s.\-]+/', '', $value)),
            PiiEntityType::PIVA => strtoupper((string) preg_replace('/\s+/', '', (string) preg_replace('/^IT/i', '', trim($value)))),
            PiiEntityType::AVS, PiiEntityType::CARD, PiiEntityType::PHONE => (string) preg_replace('/\D/', '', $value),
            PiiEntityType::EMAIL => mb_strtolower($value),
            default => mb_strtolower((string) preg_replace('/\s+/u', ' ', $value)),
        };
    }
}
