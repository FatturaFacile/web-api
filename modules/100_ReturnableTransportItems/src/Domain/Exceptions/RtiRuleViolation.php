<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Exceptions;

use RuntimeException;

/**
 * Business rule violation of the returnable transport items module. The code is a key of the translation group RTI (RTI.ERR.<code>); the API layer renders it
 * as an RFC 7807 problem in the language of the request, with the structured context (for a compliance block: the unit, the status and the reason).
 */
final class RtiRuleViolation extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     */
    private function __construct(private readonly string $errorCode, private readonly array $context, private readonly int $httpStatus)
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

    public function httpStatus(): int
    {
        return $this->httpStatus;
    }
}
