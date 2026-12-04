<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\ValueObjects;

/**
 * IBAN with the country rules of the two supplier markets: Switzerland / Liechtenstein (21 characters, QR-IBAN when the
 * institution identifier is in 30000-31999) and Italy (27 characters, national CIN check letter).
 */
final readonly class Iban
{
    public const int QrIidMin = 30000;

    public const int QrIidMax = 31999;

    /** @var array<string, int> */
    private const array Lengths = ['CH' => 21, 'LI' => 21, 'IT' => 27, 'DE' => 22, 'FR' => 27, 'AT' => 20, 'SM' => 27];

    private function __construct(public string $value) {}

    public static function tryFrom(string $value): ?self
    {
        $iban = strtoupper(preg_replace('/\s+/', '', $value) ?? '');

        if (preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$/', $iban) !== 1) {
            return null;
        }

        $country = substr($iban, 0, 2);

        if (isset(self::Lengths[$country]) && strlen($iban) !== self::Lengths[$country]) {
            return null;
        }

        if (! self::mod97IsValid($iban)) {
            return null;
        }

        // IT kk C AAAAA BBBBB CCCCCCCCCCCC: the CIN (position 5) is computed over the 22 characters that follow it.
        if ($country === 'IT' && ItalianCheckLetter::compute(substr($iban, 5)) !== $iban[4]) {
            return null;
        }

        return new self($iban);
    }

    public static function isValid(string $value): bool
    {
        return self::tryFrom($value) !== null;
    }

    public function country(): string
    {
        return substr($this->value, 0, 2);
    }

    public function isSwiss(): bool
    {
        return in_array($this->country(), ['CH', 'LI'], true);
    }

    /**
     * The institution identifier (clearing number) of a Swiss IBAN, null for other countries.
     */
    public function institutionId(): ?string
    {
        return $this->isSwiss() ? substr($this->value, 4, 5) : null;
    }

    public function isQrIban(): bool
    {
        $iid = $this->institutionId();

        return $iid !== null && (int) $iid >= self::QrIidMin && (int) $iid <= self::QrIidMax;
    }

    public function formatted(): string
    {
        return trim(chunk_split($this->value, 4, ' '));
    }

    private static function mod97IsValid(string $iban): bool
    {
        $rearranged = substr($iban, 4).substr($iban, 0, 4);
        $numeric = '';

        foreach (str_split($rearranged) as $char) {
            $numeric .= ctype_alpha($char) ? (string) (ord($char) - 55) : $char;
        }

        $remainder = 0;

        foreach (str_split($numeric, 7) as $chunk) {
            $remainder = (int) ($remainder.$chunk) % 97;
        }

        return $remainder === 1;
    }
}
