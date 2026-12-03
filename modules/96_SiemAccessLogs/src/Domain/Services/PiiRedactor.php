<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Domain\Services;

/**
 * Scrubs secrets and personal identifiers from messages, stack traces, request payloads and telemetry context before they are stored:
 * passwords, Bearer / JWT / Sanctum tokens, API keys and authorization headers, IBAN (mod 97 checked), AHV / AVS numbers, Codice Fiscale and
 * payment card numbers (Luhn checked). Pure: no framework dependency.
 */
final class PiiRedactor
{
    public const MASK = '[REDACTED]';

    /** Array keys whose value is never stored, whatever it looks like. */
    private const SENSITIVE_KEYS = [
        'password', 'password_confirmation', 'current_password', 'new_password', 'passwd', 'pwd', 'secret', 'client_secret', 'token', 'access_token',
        'refresh_token', 'id_token', 'api_key', 'apikey', 'x-api-key', 'authorization', 'cookie', 'set-cookie', 'otp', 'pin', 'cvv', 'cvc',
        'card_number', 'iban', 'private_key', 'recovery_code', 'two_factor_code',
    ];

    public function redactString(string $text): string
    {
        if ($text === '') {
            return $text;
        }

        // Credentials with a recognisable shape first: an `Authorization: Bearer <token>` header would otherwise keep its token behind the scheme.
        $text = (string) preg_replace('/Bearer\s+[A-Za-z0-9._~+\/=-]{8,}/i', 'Bearer '.self::MASK, $text);
        $text = (string) preg_replace('/\beyJ[A-Za-z0-9_-]{5,}\.[A-Za-z0-9_-]{5,}\.[A-Za-z0-9_-]*/', self::MASK, $text);
        $text = (string) preg_replace('/\b\d+\|[A-Za-z0-9]{30,}\b/', self::MASK, $text);

        // key=value / "key":"value" assignments of sensitive keys.
        $text = (string) preg_replace_callback(
            '/(["\']?(?:password|passwd|pwd|secret|client_secret|access_token|refresh_token|id_token|token|api[_-]?key|authorization|otp|cvv|cvc)["\']?\s*[:=]\s*)("[^"]*"|\'[^\']*\'|[^\s,&;}\]]+)/i',
            static fn (array $m): string => $m[1].(str_starts_with($m[2], '"') ? '"'.self::MASK.'"' : (str_starts_with($m[2], "'") ? "'".self::MASK."'" : self::MASK)),
            $text,
        );
        $text = (string) preg_replace('/\b756[.\s]?\d{4}[.\s]?\d{4}[.\s]?\d{2}\b/', '[REDACTED:AVS]', $text);
        $text = (string) preg_replace('/\b[A-Z]{6}\d{2}[A-EHLMPR-T]\d{2}[A-Z]\d{3}[A-Z]\b/i', '[REDACTED:CF]', $text);

        $text = (string) preg_replace_callback(
            '/\b[A-Z]{2}\d{2}(?:[ ]?[A-Z0-9]{4}){2,7}(?:[ ]?[A-Z0-9]{1,3})?\b/',
            fn (array $m): string => $this->isValidIban($m[0]) ? '[REDACTED:IBAN]' : $m[0],
            $text,
        );

        return (string) preg_replace_callback(
            '/\b\d(?:[ -]?\d){12,18}\b/',
            fn (array $m): string => $this->passesLuhn((string) preg_replace('/\D/', '', $m[0])) ? '[REDACTED:PAN]' : $m[0],
            $text,
        );
    }

    /**
     * @param  array<array-key, mixed>  $data
     * @return array<array-key, mixed>
     */
    public function redactArray(array $data): array
    {
        $clean = [];

        foreach ($data as $key => $value) {
            if (is_string($key) && in_array(strtolower($key), self::SENSITIVE_KEYS, true)) {
                $clean[$key] = self::MASK;

                continue;
            }

            $clean[$key] = match (true) {
                is_array($value) => $this->redactArray($value),
                is_string($value) => $this->redactString($value),
                default => $value,
            };
        }

        return $clean;
    }

    public function isValidIban(string $candidate): bool
    {
        $iban = strtoupper((string) preg_replace('/\s+/', '', $candidate));

        if (strlen($iban) < 15 || strlen($iban) > 34 || preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]+$/', $iban) !== 1) {
            return false;
        }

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

    public function passesLuhn(string $digits): bool
    {
        $length = strlen($digits);

        if ($length < 13 || $length > 19) {
            return false;
        }

        $sum = 0;

        foreach (str_split(strrev($digits)) as $index => $char) {
            $digit = (int) $char;

            if ($index % 2 === 1) {
                $digit *= 2;
                $digit = $digit > 9 ? $digit - 9 : $digit;
            }

            $sum += $digit;
        }

        return $sum % 10 === 0;
    }
}
