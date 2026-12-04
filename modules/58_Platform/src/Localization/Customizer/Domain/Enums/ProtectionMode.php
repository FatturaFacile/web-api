<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\Enums;

/**
 * How a legally mandatory text is protected against tenant customisation.
 */
enum ProtectionMode: string
{
    /** The statutory text of an official print, XML or notice: it cannot be customised at all. */
    case HardBlock = 'HARD_BLOCK';

    /** A label of the user interface for a fiscal concept: customisable after an explicit acknowledgement, prints keep the statutory text. */
    case WarnUiOnly = 'WARN_UI_ONLY';

    public static function tryFromStored(?string $value): ?self
    {
        return $value === null || $value === '' ? null : self::tryFrom(strtoupper($value));
    }

    /**
     * The name the API reports to the clients: BLOCK or WARN.
     */
    public function clientName(): string
    {
        return $this === self::HardBlock ? 'BLOCK' : 'WARN';
    }
}
