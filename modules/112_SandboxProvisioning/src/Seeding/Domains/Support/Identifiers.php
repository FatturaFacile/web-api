<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains\Support;

use InvalidArgumentException;

/**
 * Generators and validators of the national identifiers the demo companies carry: Swiss QR references (QRR mod-10 recursive, SCOR RF), IBANs, CHE UIDs,
 * AHV numbers, Italian partite IVA and codici fiscali. All are pure functions of their input, so the demo data is valid, deterministic and testable.
 * The generated values are fictitious: they pass the check digits but belong to nobody.
 */
final class Identifiers
{
    private const array MOD10_TABLE = [0, 9, 4, 6, 8, 2, 7, 1, 3, 5];

    /**
     * Check digit of the Swiss modulo-10 recursive algorithm (QR reference, ESR) of a digit string without check digit.
     */
    public static function mod10Recursive(string $digits): int
    {
        if ($digits === '' || ! ctype_digit($digits)) {
            throw new InvalidArgumentException('The mod-10 input must be a non empty digit string.');
        }

        $carry = 0;
        foreach (str_split($digits) as $digit) {
            $carry = self::MOD10_TABLE[($carry + (int) $digit) % 10];
        }

        return (10 - $carry) % 10;
    }

    /**
     * 27 digit QR reference (type QRR): the 26 digit body, left padded with zeros, and its check digit. The body is the participant prefix, then the
     * customer and document numbers, so the payer's bank statement entry can be matched back to the invoice.
     */
    public static function qrrReference(string $prefix, string $body): string
    {
        $digits = preg_replace('/\D/', '', $prefix.$body) ?? '';
        if ($digits === '' || strlen($digits) > 26) {
            throw new InvalidArgumentException('The QR reference body must have between 1 and 26 digits.');
        }

        $padded = str_pad($digits, 26, '0', STR_PAD_LEFT);

        return $padded.self::mod10Recursive($padded);
    }

    public static function isValidQrr(string $reference): bool
    {
        return strlen($reference) === 27 && ctype_digit($reference) && self::mod10Recursive(substr($reference, 0, 26)) === (int) $reference[26];
    }

    /**
     * Creditor reference ISO 11649 (type SCOR): "RF", two check digits and up to 21 alphanumeric characters.
     */
    public static function scorReference(string $body): string
    {
        $body = strtoupper((string) preg_replace('/[^A-Za-z0-9]/', '', $body));
        if ($body === '' || strlen($body) > 21) {
            throw new InvalidArgumentException('The SCOR reference body must have between 1 and 21 alphanumeric characters.');
        }

        $check = 98 - self::mod97(self::numeric($body.'RF00'));

        return 'RF'.str_pad((string) $check, 2, '0', STR_PAD_LEFT).$body;
    }

    public static function isValidScor(string $reference): bool
    {
        if (! preg_match('/^RF\d{2}[A-Z0-9]{1,21}$/', $reference)) {
            return false;
        }

        return self::mod97(self::numeric(substr($reference, 4).substr($reference, 0, 4))) === 1;
    }

    /**
     * IBAN check digits of a country code and a BBAN.
     */
    public static function ibanCheckDigits(string $country, string $bban): string
    {
        return str_pad((string) (98 - self::mod97(self::numeric($bban.strtoupper($country).'00'))), 2, '0', STR_PAD_LEFT);
    }

    public static function isValidIban(string $iban): bool
    {
        $iban = strtoupper((string) preg_replace('/\s+/', '', $iban));
        if (! preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$/', $iban)) {
            return false;
        }

        return self::mod97(self::numeric(substr($iban, 4).substr($iban, 0, 4))) === 1;
    }

    /**
     * Swiss IBAN (21 characters) of a 5 digit institution identifier and a 12 character account number.
     */
    public static function swissIban(string $iid, string $account): string
    {
        $bban = str_pad($iid, 5, '0', STR_PAD_LEFT).str_pad($account, 12, '0', STR_PAD_LEFT);

        return 'CH'.self::ibanCheckDigits('CH', $bban).$bban;
    }

    /**
     * Italian IBAN (27 characters): CIN, ABI, CAB and the 12 character account number.
     */
    public static function italianIban(string $abi, string $cab, string $account): string
    {
        $core = str_pad($abi, 5, '0', STR_PAD_LEFT).str_pad($cab, 5, '0', STR_PAD_LEFT).str_pad(strtoupper($account), 12, '0', STR_PAD_LEFT);
        $bban = self::italianCin($core).$core;

        return 'IT'.self::ibanCheckDigits('IT', $bban).$bban;
    }

    public static function italianCin(string $core): string
    {
        $odd = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];
        $sum = 0;
        foreach (str_split(strtoupper($core)) as $position => $char) {
            $index = ctype_digit($char) ? (int) $char : ord($char) - 65;
            $sum += $position % 2 === 0 ? $odd[$index] : $index;
        }

        return chr(65 + $sum % 26);
    }

    /**
     * Swiss enterprise identification number "CHE-123.456.789" (modulo 11 check digit) of an 8 digit body.
     */
    public static function swissUid(int $body): string
    {
        $digits = str_pad((string) ($body % 100_000_000), 8, '0', STR_PAD_LEFT);
        $weights = [5, 4, 3, 2, 7, 6, 5, 4];
        $sum = 0;
        foreach (str_split($digits) as $i => $digit) {
            $sum += (int) $digit * $weights[$i];
        }
        $check = 11 - ($sum % 11);
        if ($check === 10) {
            // No valid check digit exists for this body: use the next body.
            return self::swissUid($body + 1);
        }
        $check = $check === 11 ? 0 : $check;
        $full = $digits.$check;

        return 'CHE-'.substr($full, 0, 3).'.'.substr($full, 3, 3).'.'.substr($full, 6, 3);
    }

    public static function isValidSwissUid(string $uid): bool
    {
        if (! preg_match('/^CHE-(\d{3})\.(\d{3})\.(\d{3})$/', $uid, $m)) {
            return false;
        }
        $digits = $m[1].$m[2].$m[3];
        $weights = [5, 4, 3, 2, 7, 6, 5, 4];
        $sum = 0;
        for ($i = 0; $i < 8; $i++) {
            $sum += (int) $digits[$i] * $weights[$i];
        }
        $check = 11 - ($sum % 11);

        return $check !== 10 && ($check === 11 ? 0 : $check) === (int) $digits[8];
    }

    /**
     * Swiss social insurance number "756.XXXX.XXXX.XC" (EAN-13 check digit) of a 9 digit body.
     */
    public static function avsNumber(int $body): string
    {
        $digits = '756'.str_pad((string) ($body % 1_000_000_000), 9, '0', STR_PAD_LEFT);
        $sum = 0;
        foreach (str_split($digits) as $i => $digit) {
            $sum += (int) $digit * ($i % 2 === 0 ? 1 : 3);
        }
        $full = $digits.((10 - $sum % 10) % 10);

        return substr($full, 0, 3).'.'.substr($full, 3, 4).'.'.substr($full, 7, 4).'.'.substr($full, 11, 2);
    }

    public static function isValidAvsNumber(string $number): bool
    {
        $digits = str_replace('.', '', $number);
        if (! preg_match('/^756\d{10}$/', $digits)) {
            return false;
        }
        $sum = 0;
        for ($i = 0; $i < 12; $i++) {
            $sum += (int) $digits[$i] * ($i % 2 === 0 ? 1 : 3);
        }

        return (10 - $sum % 10) % 10 === (int) $digits[12];
    }

    /**
     * Italian partita IVA (11 digits, Luhn variant) of a 7 digit company number and a 3 digit province office code.
     */
    public static function partitaIva(int $company, int $office = 1): string
    {
        $body = str_pad((string) ($company % 10_000_000), 7, '0', STR_PAD_LEFT).str_pad((string) ($office % 1000), 3, '0', STR_PAD_LEFT);

        return $body.self::partitaIvaCheck($body);
    }

    public static function isValidPartitaIva(string $vat): bool
    {
        return preg_match('/^\d{11}$/', $vat) === 1 && self::partitaIvaCheck(substr($vat, 0, 10)) === (int) $vat[10];
    }

    private static function partitaIvaCheck(string $body): int
    {
        $sum = 0;
        foreach (str_split($body) as $i => $digit) {
            $d = (int) $digit;
            if ($i % 2 === 1) {
                $d *= 2;
                $d = $d > 9 ? $d - 9 : $d;
            }
            $sum += $d;
        }

        return (10 - $sum % 10) % 10;
    }

    /**
     * Italian codice fiscale of a person (16 characters with the control character).
     *
     * @param  string  $belfiore  cadastral code of the birth municipality
     */
    public static function codiceFiscale(string $surname, string $name, string $birthDate, string $sex, string $belfiore): string
    {
        $date = date_create_immutable($birthDate);
        if ($date === false) {
            throw new InvalidArgumentException('Invalid birth date.');
        }

        $months = 'ABCDEHLMPRST';
        $day = (int) $date->format('j') + (strtoupper($sex) === 'F' ? 40 : 0);
        $partial = self::cfSurname($surname).self::cfName($name)
            .$date->format('y').$months[(int) $date->format('n') - 1]
            .str_pad((string) $day, 2, '0', STR_PAD_LEFT).strtoupper($belfiore);

        return $partial.self::cfControl($partial);
    }

    public static function isValidCodiceFiscale(string $cf): bool
    {
        return preg_match('/^[A-Z]{6}\d{2}[A-EHLMPRST]\d{2}[A-Z]\d{3}[A-Z]$/', $cf) === 1 && self::cfControl(substr($cf, 0, 15)) === $cf[15];
    }

    private static function cfControl(string $partial): string
    {
        $odd = [1, 0, 5, 7, 9, 13, 15, 17, 19, 21, 2, 4, 18, 20, 11, 3, 6, 8, 12, 14, 16, 10, 22, 25, 24, 23];
        $sum = 0;
        foreach (str_split($partial) as $i => $char) {
            $index = ctype_digit($char) ? (int) $char : ord($char) - 65;
            $sum += $i % 2 === 0 ? $odd[$index] : $index;
        }

        return chr(65 + $sum % 26);
    }

    private static function cfSurname(string $surname): string
    {
        [$consonants, $vowels] = self::letters($surname);

        return substr(implode('', $consonants).implode('', $vowels).'XXX', 0, 3);
    }

    private static function cfName(string $name): string
    {
        [$consonants, $vowels] = self::letters($name);
        if (count($consonants) >= 4) {
            $consonants = [$consonants[0], $consonants[2], $consonants[3]];
        }

        return substr(implode('', $consonants).implode('', $vowels).'XXX', 0, 3);
    }

    /**
     * @return array{0: list<string>, 1: list<string>}
     */
    private static function letters(string $text): array
    {
        $ascii = strtoupper((string) iconv('UTF-8', 'ASCII//TRANSLIT//IGNORE', $text));
        $letters = str_split((string) preg_replace('/[^A-Z]/', '', $ascii));
        $consonants = array_values(array_filter($letters, static fn (string $c): bool => ! in_array($c, ['A', 'E', 'I', 'O', 'U'], true)));
        $vowels = array_values(array_filter($letters, static fn (string $c): bool => in_array($c, ['A', 'E', 'I', 'O', 'U'], true)));

        return [$consonants, $vowels];
    }

    /**
     * Letters become numbers (A=10 .. Z=35) for the IBAN and creditor reference check computations.
     */
    private static function numeric(string $text): string
    {
        $out = '';
        foreach (str_split(strtoupper($text)) as $char) {
            $out .= ctype_digit($char) ? $char : (string) (ord($char) - 55);
        }

        return $out;
    }

    private static function mod97(string $digits): int
    {
        $remainder = 0;
        foreach (str_split($digits, 7) as $chunk) {
            $remainder = (int) ($remainder.$chunk) % 97;
        }

        return $remainder;
    }
}
