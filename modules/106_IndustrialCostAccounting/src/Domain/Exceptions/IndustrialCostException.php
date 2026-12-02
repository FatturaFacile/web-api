<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Lang;
use RuntimeException;

/**
 * Domain error of the industrial cost accounting module, rendered as RFC 7807 Problem Details with a translated detail.
 */
final class IndustrialCostException extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     */
    private function __construct(private readonly string $errorCode, private readonly int $httpStatus, private readonly array $context = [])
    {
        parent::__construct($errorCode);
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public static function unprocessable(string $code, array $context = []): self
    {
        return new self($code, 422, $context);
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public static function conflict(string $code, array $context = []): self
    {
        return new self($code, 409, $context);
    }

    public static function notFound(string $code): self
    {
        return new self($code, 404);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    public function render(Request $request): JsonResponse
    {
        $key = 'industrial_costing.errors.'.$this->errorCode;

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => Lang::has($key) ? __($key, array_map('strval', array_filter($this->context, 'is_scalar'))) : $this->errorCode,
            'code' => $this->errorCode,
        ] + ($this->context === [] ? [] : ['context' => $this->context]), $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }
}
