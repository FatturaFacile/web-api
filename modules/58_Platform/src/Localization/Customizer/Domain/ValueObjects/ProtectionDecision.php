<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Domain\ValueObjects;

use Modules\Platform\Localization\Customizer\Domain\Enums\ProtectionMode;

/**
 * Whether, and how, a key is protected as a legally mandatory text.
 */
final readonly class ProtectionDecision
{
    public function __construct(public ?ProtectionMode $mode = null, public ?string $reasonKey = null) {}

    public static function unprotected(): self
    {
        return new self;
    }

    public function isProtected(): bool
    {
        return $this->mode !== null;
    }

    public function blocks(): bool
    {
        return $this->mode === ProtectionMode::HardBlock;
    }

    public function needsAcknowledgement(): bool
    {
        return $this->mode === ProtectionMode::WarnUiOnly;
    }
}
