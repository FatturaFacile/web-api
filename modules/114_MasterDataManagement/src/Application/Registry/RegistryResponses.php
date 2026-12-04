<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Registry;

use Illuminate\Http\Client\Response;
use Throwable;

/**
 * Helpers shared by the registry strategies to read the heterogeneous pool results (a Response, or the exception of a call that never answered).
 */
final class RegistryResponses
{
    /**
     * The decoded JSON body of a successful response, or null (failed call, error status, invalid body).
     *
     * @return array<string, mixed>|null
     */
    public static function json(mixed $response): ?array
    {
        if (! $response instanceof Response || ! $response->successful()) {
            return null;
        }

        $body = $response->json();

        return is_array($body) ? $body : null;
    }

    /**
     * True when the registry did not answer usefully: connection failure, timeout, rate limit or server error. A 404 or a 400 is an answer
     * ("no such company"), not a failure of the registry.
     */
    public static function failed(mixed $response): bool
    {
        if ($response instanceof Throwable || ! $response instanceof Response) {
            return true;
        }

        return $response->serverError() || $response->status() === 429 || $response->status() === 401 || $response->status() === 403;
    }

    public static function text(mixed $value): ?string
    {
        if (is_array($value)) {
            $value = $value['it'] ?? $value['en'] ?? $value['de'] ?? $value['fr'] ?? reset($value);
        }

        $text = is_scalar($value) ? trim((string) $value) : '';

        return $text === '' ? null : $text;
    }
}
