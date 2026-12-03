<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Exceptions;

use Illuminate\Http\JsonResponse;
use RuntimeException;

/**
 * A business-rule failure of the fiscal engine: an unsupported country, a missing rule, an invalid rule period.
 * The code is a translation key under fiscal_engine.errors; the exception renders itself as an RFC 7807 problem.
 */
final class FiscalEngineException extends RuntimeException
{
    /**
     * @param  array<string, scalar>  $params
     */
    private function __construct(private readonly string $errorCode, private readonly array $params, private readonly int $status)
    {
        parent::__construct(__('fiscal_engine.errors.'.$errorCode, $params));
    }

    /**
     * @param  array<string, scalar>  $params
     */
    public static function because(string $code, array $params = [], int $status = 422): self
    {
        return new self($code, $params, $status);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    public function status(): int
    {
        return $this->status;
    }

    public function render(): JsonResponse
    {
        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->status,
            'title' => 'Fiscal Engine Rule Violation',
            'status' => $this->status,
            'detail' => $this->getMessage(),
            'code' => $this->errorCode,
            'instance' => request()->getRequestUri(),
        ], $this->status, ['Content-Type' => 'application/problem+json']);
    }
}
