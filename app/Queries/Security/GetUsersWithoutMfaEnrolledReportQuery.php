<?php

declare(strict_types=1);

namespace App\Queries\Security;

/**
 * The members of a tenant and their second factor compliance (Mod 114), by default only those without a factor enrolled.
 */
final readonly class GetUsersWithoutMfaEnrolledReportQuery
{
    public const STATUS_COMPLIANT = 'compliant';

    public const STATUS_GRACE = 'grace';

    public const STATUS_NON_COMPLIANT = 'non_compliant';

    public const STATUS_NOT_REQUIRED = 'not_required';

    /** @var list<string> */
    public const STATUSES = [self::STATUS_COMPLIANT, self::STATUS_GRACE, self::STATUS_NON_COMPLIANT, self::STATUS_NOT_REQUIRED];

    /**
     * @param  string|null  $status  one of STATUSES; null lists every member without a factor (grace, non_compliant, not_required)
     */
    public function __construct(
        public string $tenantId,
        public ?string $status = null,
        public ?string $role = null,
        public ?string $search = null,
        public int $page = 1,
        public int $perPage = 25,
    ) {}
}
