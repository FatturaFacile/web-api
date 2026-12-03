<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Support;

use InvalidArgumentException;
use Modules\Wms\Picking\Support\Gs1;

/**
 * A GS1 Serial Shipping Container Code (SSCC-18): 18 digits whose last digit is the GS1 mod-10 check digit. The mod-10
 * computation is the one of the warehouse module (`Gs1::checkDigit`), so the codes the supplier prints and the codes
 * the warehouse scans are judged by the same rule.
 */
final readonly class Sscc
{
    public const int Length = 18;

    private function __construct(public string $value) {}

    /**
     * @throws InvalidArgumentException when the code is not a valid SSCC-18
     */
    public static function fromString(string $raw): self
    {
        $normalized = self::normalize($raw);

        if (! self::isValid($normalized)) {
            throw new InvalidArgumentException('The SSCC must be 18 digits with a valid GS1 check digit.');
        }

        return new self($normalized);
    }

    /**
     * Digits only: spaces, dashes and the "(00)" application identifier of a printed label are dropped; the 20 digit
     * form scanned from a GS1-128 symbol (AI 00 followed by the SSCC) gives the SSCC.
     */
    public static function normalize(string $raw): string
    {
        $digits = (string) preg_replace('/[\s\-()]/', '', $raw);

        if (strlen($digits) === self::Length + 2 && str_starts_with($digits, '00') && ctype_digit($digits)) {
            return substr($digits, 2);
        }

        return $digits;
    }

    public static function isValid(string $sscc): bool
    {
        return strlen($sscc) === self::Length && ctype_digit($sscc) && Gs1::isValidSscc($sscc);
    }

    /**
     * The check digit of the first 17 digits.
     *
     * @throws InvalidArgumentException when the body is not 17 digits
     */
    public static function checkDigitOf(string $body): int
    {
        if (strlen($body) !== self::Length - 1 || ! ctype_digit($body)) {
            throw new InvalidArgumentException('The body of an SSCC is 17 digits.');
        }

        return Gs1::checkDigit($body);
    }

    public function __toString(): string
    {
        return $this->value;
    }
}
