<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Lang;
use RuntimeException;

/**
 * Domain error of the private security vertical. The code is stable, translated by the client (PRIVATE_SECURITY.ERR.<code>) and by the API
 * (lang private_security_vigilance.errors.<code>). Rendered as an RFC 7807 problem; a compliance block lists every missing or expired credential in `violations`.
 */
final class PrivateSecurityException extends RuntimeException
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

    /**
     * A shift assignment refused by the guard compliance policy.
     *
     * @param  list<array{code: string, document_type: string|null, expiry_date: string|null, days_overdue: int}>  $violations
     */
    public static function complianceBlocked(array $violations): self
    {
        return new self('guard_not_compliant', ['violations' => $violations]);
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
        $key = 'private_security_vigilance.errors.'.$this->errorCode;

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => Lang::has($key) ? __($key, array_map('strval', array_filter($this->context, 'is_scalar'))) : $this->errorCode,
            'code' => $this->errorCode,
        ] + ($this->context === [] ? [] : ['context' => $this->context]) + (isset($this->context['violations']) ? ['violations' => $this->context['violations']] : []), $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }
}
