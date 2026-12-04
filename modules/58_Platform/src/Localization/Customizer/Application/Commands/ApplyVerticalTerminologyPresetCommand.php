<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

/**
 * Applies a vertical terminology preset to a tenant. The texts the tenant customised by hand are kept unless
 * `overwriteManualOverrides` is true (they are then restored by the rollback unless edited again).
 */
final readonly class ApplyVerticalTerminologyPresetCommand
{
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public string $presetCode,
        public bool $overwriteManualOverrides = false,
    ) {}
}
