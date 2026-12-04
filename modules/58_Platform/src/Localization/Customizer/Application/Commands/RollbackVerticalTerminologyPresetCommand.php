<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Commands;

/**
 * Selective rollback of a preset: the keys it supplied go back to the system text, the texts the tenant wrote after applying it stay.
 */
final readonly class RollbackVerticalTerminologyPresetCommand
{
    public function __construct(public string $tenantId, public ?string $userId, public string $presetCode) {}
}
