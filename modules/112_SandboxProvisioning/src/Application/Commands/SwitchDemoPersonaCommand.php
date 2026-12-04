<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Commands;

/**
 * Switches the session inside a sandbox to another persona (CEO, CFO, SalesAgent, WarehouseManager, HRManager, ExternalAccountant, Employee) of the same
 * sandbox tenant. $actingUserId is the user of the current session; null for the first entry of a public demo, which is authorised by the access token.
 */
final readonly class SwitchDemoPersonaCommand
{
    public function __construct(public string $tenantId, public string $persona, public ?string $actingUserId = null, public ?string $environmentId = null) {}
}
