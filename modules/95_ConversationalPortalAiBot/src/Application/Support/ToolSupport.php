<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Application\Support;

use Illuminate\Support\Facades\Lang;

/**
 * Small helpers the tools share: argument cleaning and the plain, unambiguous number formats the guardrail can verify (no thousands separator).
 */
final class ToolSupport
{
    /**
     * A document reference (order, invoice, delivery note, SKU) the model passed: trimmed, restricted to the characters such references use.
     *
     * @param  array<string, mixed>  $arguments
     */
    public static function reference(array $arguments, string $key = 'reference'): ?string
    {
        $value = $arguments[$key] ?? null;

        if (! is_string($value)) {
            return null;
        }

        $clean = trim((string) preg_replace('/[^\p{L}\p{N}\-\/_. ]/u', '', $value));
        $clean = mb_substr($clean, 0, 60);

        return $clean === '' ? null : $clean;
    }

    public static function amount(float|int|string|null $value): string
    {
        return number_format((float) $value, 2, '.', '');
    }

    public static function quantity(float|int|string|null $value): string
    {
        $number = (float) $value;

        return floor($number) === $number ? (string) (int) $number : rtrim(rtrim(number_format($number, 3, '.', ''), '0'), '.');
    }

    public static function money(float|int|string|null $value, string $currency): string
    {
        return $currency.' '.self::amount($value);
    }

    /**
     * Localized label of a status code; the raw code when no translation exists.
     */
    public static function statusLabel(string $status): string
    {
        $key = 'portal_chatbot.status.'.$status;

        return Lang::has($key) ? (string) __($key) : $status;
    }

    public static function date(mixed $value): ?string
    {
        return $value === null ? null : (is_object($value) && method_exists($value, 'toDateString') ? $value->toDateString() : (string) $value);
    }

    public static function dateTime(mixed $value): ?string
    {
        return $value === null ? null : (is_object($value) && method_exists($value, 'toIso8601String') ? $value->toIso8601String() : (string) $value);
    }
}
