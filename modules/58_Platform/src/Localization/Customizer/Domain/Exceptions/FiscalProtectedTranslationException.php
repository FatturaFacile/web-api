<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Exceptions;

use DomainException;

/**
 * The key is a statutory text (HARD_BLOCK) that no tenant may change.
 */
final class FiscalProtectedTranslationException extends DomainException
{
    public function __construct(public readonly string $key, public readonly ?string $reasonKey = null)
    {
        parent::__construct("The translation key [{$key}] is a statutory text and cannot be customised.");
    }
}
