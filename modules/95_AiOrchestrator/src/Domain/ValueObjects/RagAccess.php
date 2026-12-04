<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Domain\ValueObjects;

/**
 * What the caller of a RAG search may read, as the filter that goes into the SQL: everything of the company (`unrestricted`), or the
 * chunks without a required permission plus those whose permission the caller holds (exactly, or through a `module.*` grant).
 */
final readonly class RagAccess
{
    /**
     * @param  list<string>  $permissions  exact permissions of the caller, e.g. invoices.view
     * @param  list<string>  $permissionPrefixes  prefixes of the wildcard grants, e.g. "invoices." for invoices.*
     */
    public function __construct(
        public bool $unrestricted,
        public array $permissions = [],
        public array $permissionPrefixes = [],
    ) {}

    public static function everything(): self
    {
        return new self(true);
    }

    /**
     * @param  list<string>  $permissions
     */
    public static function granted(array $permissions): self
    {
        $exact = [];
        $prefixes = [];

        foreach ($permissions as $permission) {
            if ($permission === '*') {
                return self::everything();
            }

            if (str_ends_with($permission, '.*')) {
                $prefixes[] = substr($permission, 0, -1);

                continue;
            }

            $exact[] = $permission;
        }

        return new self(false, array_values(array_unique($exact)), array_values(array_unique($prefixes)));
    }
}
