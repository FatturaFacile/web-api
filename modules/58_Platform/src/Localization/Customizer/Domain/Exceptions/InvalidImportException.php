<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Exceptions;

use DomainException;

/**
 * The uploaded file cannot be read as the declared format.
 */
final class InvalidImportException extends DomainException
{
    public function __construct(public readonly string $reason)
    {
        parent::__construct("The import file is not valid: {$reason}.");
    }
}
