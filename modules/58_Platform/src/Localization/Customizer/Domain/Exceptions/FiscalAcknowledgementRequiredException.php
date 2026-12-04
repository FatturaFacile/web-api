<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Exceptions;

use DomainException;

/**
 * The key is a label of a fiscal concept (WARN_UI_ONLY): customising it requires acknowledgeFiscalWarning = true.
 */
final class FiscalAcknowledgementRequiredException extends DomainException
{
    public function __construct(public readonly string $key, public readonly ?string $reasonKey = null)
    {
        parent::__construct("The translation key [{$key}] is a fiscal label: the warning must be acknowledged to customise it.");
    }
}
