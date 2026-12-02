<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use RuntimeException;

/**
 * Domain error of the quality inspection module. The code is stable and translated by the client (QI.ERR.<code>, seeded in the
 * frontend dictionary of the API); it is rendered as an RFC 7807 problem.
 */
final class QualityInspectionException extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     */
    public function __construct(private readonly string $errorCode, private readonly array $context = [], private readonly int $httpStatus = 422)
    {
        parent::__construct($errorCode);
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public static function because(string $code, array $context = [], int $status = 422): self
    {
        return new self($code, $context, $status);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    /**
     * @return array<string, mixed>
     */
    public function context(): array
    {
        return $this->context;
    }

    public function render(Request $request): JsonResponse
    {
        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => $this->errorCode,
            'code' => $this->errorCode,
            'error_key' => 'QI.ERR.'.$this->errorCode,
        ] + ($this->context === [] ? [] : ['context' => $this->context]), $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }
}
