<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Exceptions;

use DomainException;

/**
 * An override that cannot be saved: unknown key, empty text or broken placeholders.
 */
final class InvalidOverrideException extends DomainException
{
    /**
     * @param  list<array{code: string, placeholder: string|null}>  $errors
     */
    public function __construct(public readonly string $key, public readonly string $locale, public readonly string $reason, public readonly array $errors = [])
    {
        parent::__construct("The override of [{$key}] for [{$locale}] is invalid: {$reason}.");
    }
}
