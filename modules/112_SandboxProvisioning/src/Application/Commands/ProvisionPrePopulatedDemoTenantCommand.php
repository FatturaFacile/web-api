<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Commands;

/**
 * Provisions the tenants of an already opened demo environment (see SandboxEnvironmentService::openDemo): clones the template snapshot of its blueprint,
 * creates the persona users and, for the holding, links the Swiss parent and the Italian subsidiary.
 */
final readonly class ProvisionPrePopulatedDemoTenantCommand
{
    public function __construct(public string $environmentId) {}
}
