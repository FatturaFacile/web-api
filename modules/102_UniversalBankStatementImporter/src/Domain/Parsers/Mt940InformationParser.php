<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

/**
 * Field :86: of MT940 / MT942 (information to account owner): the unstructured narrative, the German ZKA structure with sub-fields `?00` to `?63`
 * (booking text, primanota, remittance lines, counterparty BIC / IBAN / name) and the SEPA tags `EREF+`, `KREF+`, `MREF+`, `CRED+`, `DEBT+`, `SVWZ+`,
 * `ABWA+`, `ABWE+`, `IBAN+`, `BIC+`, which can appear in either.
 */
final class Mt940InformationParser
{
    private const string TAGS = 'EREF|KREF|MREF|CRED|DEBT|SVWZ|ABWA|ABWE|IBAN|BIC|PURP|BREF|COAM|OAMT|OCMT|CSID|ORDP|BENM|REMI|RREF';

    /**
     * @return array{description: string, tags: array<string, string>, counterparty_name: string|null, counterparty_iban: string|null, counterparty_bic: string|null, gvc: string|null, booking_text: string|null, primanota: string|null, structured: bool}
     */
    public static function parse(string $raw): array
    {
        $lines = array_map('rtrim', explode("\n", trim($raw)));
        $zka = preg_match('/\?\d{2}/', $raw) === 1;
        $hasTags = preg_match('/(?:'.self::TAGS.')\+/', $raw) === 1;
        // Statement lines wrap at 65 characters inside sub-fields and tags: structured text is rejoined without a separator.
        $text = trim(implode($zka || $hasTags ? '' : ' ', $lines));

        $result = [
            'description' => '', 'tags' => [], 'counterparty_name' => null, 'counterparty_iban' => null, 'counterparty_bic' => null,
            'gvc' => null, 'booking_text' => null, 'primanota' => null, 'structured' => $zka || $hasTags,
        ];

        if ($zka) {
            $result['gvc'] = preg_match('/^(\d{3})\?/', $text, $gvc) === 1 ? $gvc[1] : null;
            $parts = preg_split('/\?(\d{2})/', $text, -1, PREG_SPLIT_DELIM_CAPTURE) ?: [];
            array_shift($parts);
            $sub = self::subFields($parts);

            $purpose = '';

            foreach (['20', '21', '22', '23', '24', '25', '26', '27', '28', '29', '60', '61', '62', '63'] as $code) {
                $purpose .= $sub[$code] ?? '';
            }

            $result['booking_text'] = self::clean($sub['00'] ?? null);
            $result['primanota'] = self::clean($sub['10'] ?? null);
            $result['counterparty_bic'] = self::clean($sub['30'] ?? null);
            $account = self::clean($sub['31'] ?? null);
            $result['counterparty_iban'] = $account !== null && self::isIban($account) ? strtoupper(str_replace(' ', '', $account)) : null;
            $result['counterparty_name'] = self::clean(trim(($sub['32'] ?? '').($sub['33'] ?? '')));
            $text = $purpose;
        }

        $tags = self::tags($text);
        $result['tags'] = $tags;
        $free = trim((string) preg_replace('/(?:'.self::TAGS.')\+.*$/su', '', $text));
        $description = $tags['SVWZ'] ?? ($free !== '' ? $free : ($tags['REMI'] ?? ''));

        if ($description === '' && $result['booking_text'] !== null) {
            $description = $result['booking_text'];
        }

        if ($result['counterparty_name'] === null) {
            $result['counterparty_name'] = self::clean($tags['ABWA'] ?? $tags['ABWE'] ?? null);
        }

        if ($result['counterparty_iban'] === null && isset($tags['IBAN']) && self::isIban($tags['IBAN'])) {
            $result['counterparty_iban'] = strtoupper(str_replace(' ', '', $tags['IBAN']));
        }

        $result['counterparty_bic'] ??= self::clean($tags['BIC'] ?? null);
        $result['description'] = trim((string) preg_replace('/\s+/u', ' ', $description));

        return $result;
    }

    /**
     * @return array<string, string>
     */
    public static function tags(string $text): array
    {
        $parts = preg_split('/('.self::TAGS.')\+/', $text, -1, PREG_SPLIT_DELIM_CAPTURE) ?: [];
        $tags = [];

        for ($i = 1; $i + 1 < count($parts); $i += 2) {
            $value = trim($parts[$i + 1]);

            if ($value !== '' && ! isset($tags[$parts[$i]])) {
                $tags[$parts[$i]] = $value;
            }
        }

        return $tags;
    }

    private static function isIban(string $value): bool
    {
        return preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{10,30}$/', strtoupper(str_replace(' ', '', $value))) === 1;
    }

    private static function clean(?string $value): ?string
    {
        $value = $value === null ? null : trim((string) preg_replace('/\s+/u', ' ', $value));

        return $value === '' ? null : $value;
    }

    /**
     * Joins the repeated `?NN` sub-fields of a ZKA information field by their two digit code.
     *
     * @param  list<string>  $parts  Code and value pairs from the split of the field
     * @return array<int|string, string>
     */
    private static function subFields(array $parts): array
    {
        $sub = [];

        for ($i = 0; $i + 1 < count($parts); $i += 2) {
            $sub[$parts[$i]] = ($sub[$parts[$i]] ?? '').$parts[$i + 1];
        }

        return $sub;
    }
}
