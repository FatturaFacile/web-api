<?php

declare(strict_types=1);

namespace App\Queries\Security;

/**
 * The security posture score (0-100) of a tenant: how well its policy and its members' second factor adoption protect
 * the accounting, banking (pain.001) and payroll data (Mod 114).
 */
final readonly class GetTenantSecurityPostureScoreQuery
{
    public function __construct(public string $tenantId) {}
}
