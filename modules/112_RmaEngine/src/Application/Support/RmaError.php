<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Support;

use Illuminate\Validation\ValidationException;

/**
 * A business rule violation of the RMA engine, reported as a 422 with a translated message (lang/xx/rma_errors.php).
 */
final class RmaError
{
    /**
     * @param  array<string, scalar|null>  $parameters
     */
    public static function on(string $field, string $key, array $parameters = []): ValidationException
    {
        return ValidationException::withMessages([$field => [__('rma_errors.'.$key, $parameters)]]);
    }
}
