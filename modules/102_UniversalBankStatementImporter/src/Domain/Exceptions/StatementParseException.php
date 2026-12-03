<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\Concerns\RendersProblemDetails;
use RuntimeException;

/**
 * A statement file or one of its values cannot be read. `$errorKey` is the key of the API error text (lang bank_statement_import.errors.*).
 */
final class StatementParseException extends RuntimeException
{
    use RendersProblemDetails;

    /**
     * @param  array<string, scalar>  $replace  Placeholders of the error text.
     */
    public function __construct(public readonly string $errorKey, public readonly array $replace = [], ?string $detail = null)
    {
        parent::__construct($detail ?? $errorKey);
    }

    public function render(Request $request): JsonResponse
    {
        return $this->problem($this->errorKey, $this->replace, 422);
    }
}
