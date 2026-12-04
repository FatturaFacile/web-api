<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Queries;

/**
 * Catalog browsing: filter by category, search term, verification status and installed status; paginated.
 */
final readonly class BrowseMarketplaceCatalogQuery
{
    public function __construct(
        public ?string $category = null,
        public ?string $search = null,
        public ?bool $verified = null,
        public ?bool $installed = null,
        public int $page = 1,
        public int $perPage = 12,
    ) {}
}
