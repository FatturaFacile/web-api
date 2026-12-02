<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Domain\Services;

use InvalidArgumentException;
use Modules\PagoPaEbillHub\Domain\Enums\AuxDigit;

/**
 * Payment identifiers of the pagoPA national node (SANP v3.x): the IUV (identificativo univoco versamento) and the 18-digit payment notice number
 * ("numero avviso") built from it, plus the string printed in the QR code and the codeline of the barcode.
 *
 *   AuxDigit 0  IUV 15 = 13-digit progressive + 2 check digits (mod 93 of application code + progressive);  notice = "0" + application code + IUV
 *   AuxDigit 1  IUV 17 = 17-digit progressive (no check digits);                                              notice = "1" + IUV
 *   AuxDigit 2  IUV 15 = 15-digit progressive;                                                                notice = "2" + IUV + 2 check digits (mod 93 of the IUV)
 *   AuxDigit 3  IUV 15 = 13-digit progressive + 2 check digits (mod 93 of segregation code + progressive);   notice = "3" + segregation code + IUV
 *
 * The check digits are the remainder of the digit string modulo 93 (ISO 7064 style), computed digit by digit so no big integer is needed. Pure and
 * deterministic: the progressive number comes from the caller (a per-creditor counter), so the same input always gives the same codes.
 */
final class SanpCodes
{
    public const int NOTICE_LENGTH = 18;

    private const int MODULUS = 93;

    /**
     * @return array{iuv: string, notice_number: string}
     *
     * @throws InvalidArgumentException when the application / segregation code is malformed or the progressive does not fit
     */
    public static function build(AuxDigit $aux, string $applicationCode, ?string $segregationCode, int $progressive): array
    {
        if ($progressive < 1) {
            throw new InvalidArgumentException('The progressive number starts at 1.');
        }

        return match ($aux) {
            AuxDigit::Aux0 => self::auxZero(self::twoDigits($applicationCode, 'application code'), $progressive),
            AuxDigit::Aux1 => self::auxOne($progressive),
            AuxDigit::Aux2 => self::auxTwo($progressive),
            AuxDigit::Aux3 => self::auxThree(self::twoDigits((string) $segregationCode, 'segregation code'), $progressive),
        };
    }

    /**
     * Two check digits of a digit string (remainder modulo 93, zero padded).
     */
    public static function mod93(string $digits): string
    {
        if ($digits === '' || ! ctype_digit($digits)) {
            throw new InvalidArgumentException('Only digits can carry check digits.');
        }

        $remainder = 0;

        foreach (str_split($digits) as $digit) {
            $remainder = ($remainder * 10 + (int) $digit) % self::MODULUS;
        }

        return str_pad((string) $remainder, 2, '0', STR_PAD_LEFT);
    }

    /**
     * Whether a notice number is well formed and its check digits (when the auxiliary digit has them) are right.
     */
    public static function isValidNotice(string $notice, ?string $applicationCode = null, ?string $segregationCode = null): bool
    {
        if (strlen($notice) !== self::NOTICE_LENGTH || ! ctype_digit($notice)) {
            return false;
        }

        $aux = AuxDigit::tryFrom($notice[0]);

        if ($aux === null) {
            return false;
        }

        return match ($aux) {
            AuxDigit::Aux0 => ($applicationCode === null || substr($notice, 1, 2) === $applicationCode)
                && substr($notice, 16, 2) === self::mod93(substr($notice, 1, 2).substr($notice, 3, 13)),
            AuxDigit::Aux1 => true,
            AuxDigit::Aux2 => substr($notice, 16, 2) === self::mod93(substr($notice, 1, 15)),
            AuxDigit::Aux3 => ($segregationCode === null || substr($notice, 1, 2) === $segregationCode)
                && substr($notice, 16, 2) === self::mod93(substr($notice, 1, 2).substr($notice, 3, 13)),
        };
    }

    /**
     * The string encoded in the QR code of the payment notice.
     */
    public static function qrPayload(string $noticeNumber, string $creditorFiscalCode, int $amountCents): string
    {
        return implode('|', ['PAGOPA', '002', $noticeNumber, $creditorFiscalCode, (string) $amountCents]);
    }

    /**
     * The codeline of the barcode printed on the notice (GS1-128 application identifiers: notice, creditor fiscal code, amount in cents on 10 digits).
     */
    public static function codeline(string $noticeNumber, string $creditorFiscalCode, int $amountCents): string
    {
        return '18'.$noticeNumber.'12'.$creditorFiscalCode.'10'.str_pad((string) $amountCents, 10, '0', STR_PAD_LEFT).'3896';
    }

    /**
     * The notice number grouped as printed on the paper notice (4 groups of 4 digits and a final pair).
     */
    public static function formatNotice(string $noticeNumber): string
    {
        return trim(chunk_split($noticeNumber, 4, ' '));
    }

    /**
     * @return array{iuv: string, notice_number: string}
     */
    private static function auxZero(string $application, int $progressive): array
    {
        $body = self::progressive($progressive, 13);
        $iuv = $body.self::mod93($application.$body);

        return ['iuv' => $iuv, 'notice_number' => '0'.$application.$iuv];
    }

    /**
     * @return array{iuv: string, notice_number: string}
     */
    private static function auxOne(int $progressive): array
    {
        $iuv = self::progressive($progressive, 17);

        return ['iuv' => $iuv, 'notice_number' => '1'.$iuv];
    }

    /**
     * @return array{iuv: string, notice_number: string}
     */
    private static function auxTwo(int $progressive): array
    {
        $iuv = self::progressive($progressive, 15);

        return ['iuv' => $iuv, 'notice_number' => '2'.$iuv.self::mod93($iuv)];
    }

    /**
     * @return array{iuv: string, notice_number: string}
     */
    private static function auxThree(string $segregation, int $progressive): array
    {
        $body = self::progressive($progressive, 13);
        $iuv = $body.self::mod93($segregation.$body);

        return ['iuv' => $iuv, 'notice_number' => '3'.$segregation.$iuv];
    }

    private static function progressive(int $value, int $length): string
    {
        $digits = (string) $value;

        if (strlen($digits) > $length) {
            throw new InvalidArgumentException("The progressive number does not fit in {$length} digits.");
        }

        return str_pad($digits, $length, '0', STR_PAD_LEFT);
    }

    private static function twoDigits(string $value, string $label): string
    {
        if (! preg_match('/^\d{2}$/', $value)) {
            throw new InvalidArgumentException("The {$label} must be 2 digits.");
        }

        return $value;
    }
}
