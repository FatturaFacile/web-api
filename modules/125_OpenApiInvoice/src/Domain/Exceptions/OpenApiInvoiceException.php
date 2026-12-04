<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Lang;
use RuntimeException;

/**
 * Base of the domain errors of the OpenAPI.com Invoice integration. The code is stable and translated by the client
 * (openapiInvoice.error.<code>) and by the API (lang openapi_invoice.errors.<code>). Rendered as an RFC 7807 problem.
 */
class OpenApiInvoiceException extends RuntimeException
{
    public function __construct(private readonly string $errorCode, string $message = '', private readonly int $httpStatus = 422)
    {
        parent::__construct($message !== '' ? $message : $errorCode);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    public function httpStatus(): int
    {
        return $this->httpStatus;
    }

    /**
     * @return array<string, mixed>
     */
    protected function extensions(): array
    {
        return [];
    }

    public function render(Request $request): JsonResponse
    {
        $key = 'openapi_invoice.errors.'.$this->errorCode;

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => Lang::has($key) ? __($key) : $this->getMessage(),
            'code' => $this->errorCode,
        ] + $this->extensions(), $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }
}
