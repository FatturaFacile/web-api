<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Queries;

use Modules\MasterDataManagement\Domain\Enums\RegistryScope;

/**
 * Search of the official registries by UID, VAT number, tax code or free company name; the scope restricts the registries that may be reached.
 */
final readonly class LookupCompanyInOfficialRegistriesQuery
{
    public function __construct(
        public string $term,
        public RegistryScope $scope = RegistryScope::Auto,
        public ?string $country = null,
        public ?string $canton = null,
        public int $limit = 10,
    ) {}
}
