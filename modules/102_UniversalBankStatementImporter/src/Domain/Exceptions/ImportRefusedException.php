<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\Concerns\RendersProblemDetails;
use RuntimeException;

/**
 * The import is refused for a business reason (balance mismatch, nothing new to import, unknown account...). `$errorKey` is the key of the API error text.
 */
final class ImportRefusedException extends RuntimeException
{
    use RendersProblemDetails;

    /**
     * @param  array<string, scalar>  $replace  Placeholders of the error text.
     */
    public function __construct(public readonly string $errorKey, public readonly array $replace = [], public readonly int $status = 422)
    {
        parent::__construct($errorKey);
    }

    public function render(Request $request): JsonResponse
    {
        return $this->problem($this->errorKey, $this->replace, $this->status);
    }
}
