<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Exceptions;

use DomainException;

/**
 * The vertical terminology preset does not exist, or has nothing to roll back.
 */
final class UnknownPresetException extends DomainException
{
    public static function code(string $code): self
    {
        return new self("The terminology preset [{$code}] does not exist.");
    }

    public static function notApplied(string $code): self
    {
        return new self("The terminology preset [{$code}] is not applied to this company.");
    }
}
