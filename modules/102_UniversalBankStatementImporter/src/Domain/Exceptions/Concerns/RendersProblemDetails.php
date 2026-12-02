<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Exceptions\Concerns;

use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Lang;

/**
 * RFC 7807 rendering of the engine's errors. The `code` is stable (the client translates BANK_IMPORT.ERR.<code>); the API text is lang
 * bank_statement_import.errors.<code> in the language of the request.
 */
trait RendersProblemDetails
{
    /**
     * @param  array<string, mixed>  $context
     */
    private function problem(string $code, array $context, int $status): JsonResponse
    {
        $key = 'bank_statement_import.errors.'.$code;

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$status,
            'title' => $code,
            'status' => $status,
            'detail' => Lang::has($key) ? __($key, array_map('strval', array_filter($context, 'is_scalar'))) : $code,
            'code' => $code,
        ] + ($context === [] ? [] : ['context' => $context]), $status, ['Content-Type' => 'application/problem+json']);
    }
}
