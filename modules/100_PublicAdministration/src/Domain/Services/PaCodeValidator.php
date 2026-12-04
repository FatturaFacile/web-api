<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Services;

/**
 * Formal rules of the codes of the public administration invoicing: the Codice Univoco Ufficio of IPA (6 alphanumeric characters, against the 7 of private
 * recipients), the CIG (Codice Identificativo Gara: 10 alphanumeric characters, SmartCIG included) and the CUP (Codice Unico di Progetto: 15 alphanumeric
 * characters starting with a letter), as the FatturaPA schema (CodiceCIG, CodiceCUP: 1-15 characters) and ANAC / CIPESS publish them.
 */
final class PaCodeValidator
{
    public const string IPA_PATTERN = '/^[A-Z0-9]{6}$/';

    public const string CIG_PATTERN = '/^[0-9A-Z]{10}$/';

    public const string CUP_PATTERN = '/^[A-Z][0-9A-Z]{14}$/';

    /** The identifier of an NSO endpoint: the PEPPOL scheme (4 digits) and the identifier, e.g. "0201:ABC123" or "9906:01234567890". */
    public const string NSO_ENDPOINT_PATTERN = '/^\d{4}:[0-9A-Za-z._\-]{1,50}$/';

    public static function normalize(?string $code): string
    {
        return strtoupper((string) preg_replace('/\s+/', '', (string) $code));
    }

    public static function isValidIpaCode(?string $code): bool
    {
        return preg_match(self::IPA_PATTERN, self::normalize($code)) === 1;
    }

    public static function isValidCig(?string $code): bool
    {
        return preg_match(self::CIG_PATTERN, self::normalize($code)) === 1;
    }

    /**
     * A SmartCIG is issued with a "Z" prefix and 9 hexadecimal characters; it has the length of a CIG.
     */
    public static function isSmartCig(?string $code): bool
    {
        return preg_match('/^Z[0-9A-F]{9}$/', self::normalize($code)) === 1;
    }

    public static function isValidCup(?string $code): bool
    {
        return preg_match(self::CUP_PATTERN, self::normalize($code)) === 1;
    }

    public static function isValidNsoEndpoint(?string $endpoint): bool
    {
        return preg_match(self::NSO_ENDPOINT_PATTERN, trim((string) $endpoint)) === 1;
    }

    public static function isBlank(?string $code): bool
    {
        return $code === null || trim($code) === '';
    }
}
