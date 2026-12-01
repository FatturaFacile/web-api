<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\Lang;
use RuntimeException;

/**
 * A rule of the certified mail gateway was broken. The message is a stable error code, translated by the client (certifiedMail.error.<code>) and by the API
 * (lang certified_mail.errors.<code>), and rendered as an RFC 7807 problem.
 */
final class CertifiedMailException extends RuntimeException
{
    public function __construct(private readonly string $errorCode, private readonly int $httpStatus = 422)
    {
        parent::__construct($errorCode);
    }

    public static function notFound(string $code): self
    {
        return new self($code, 404);
    }

    public static function forbidden(string $code): self
    {
        return new self($code, 403);
    }

    public static function invalid(string $code): self
    {
        return new self($code, 422);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    public function status(): int
    {
        return $this->httpStatus;
    }

    public function render(Request $request): JsonResponse
    {
        $key = 'certified_mail.errors.'.$this->errorCode;

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => Lang::has($key) ? __($key) : $this->errorCode,
            'code' => $this->errorCode,
        ], $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }
}
