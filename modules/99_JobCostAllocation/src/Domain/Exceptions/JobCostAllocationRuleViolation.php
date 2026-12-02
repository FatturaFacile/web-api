<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Exceptions;

use RuntimeException;

/**
 * Business rule violation of the job cost allocation module. The code is a key of the translation group JOBCOST (JOBCOST.ERR.<code>); the API layer renders
 * it as an RFC 7807 problem in the language of the request.
 */
final class JobCostAllocationRuleViolation extends RuntimeException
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
