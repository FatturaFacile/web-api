<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\Concerns\RendersProblemDetails;
use RuntimeException;

/**
 * A rule pattern is not a valid PCRE expression, is too long, or exceeds the execution limits.
 */
final class InvalidRegexException extends RuntimeException
{
    use RendersProblemDetails;

    public function __construct(public readonly string $errorKey, public readonly string $detail = '')
    {
        parent::__construct($detail !== '' ? $detail : $errorKey);
    }

    public function render(Request $request): JsonResponse
    {
        return $this->problem($this->errorKey, [], 422);
    }
}
