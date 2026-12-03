<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Queries;

/**
 * Paginated execution audit of the sandbox, filtered by plugin, outcome and date range.
 */
final readonly class GetPluginExecutionLogsQuery
{
    public function __construct(
        public ?string $pluginId = null,
        public ?bool $success = null,
        public ?string $from = null,
        public ?string $to = null,
        public int $page = 1,
        public int $perPage = 25,
    ) {}
}
