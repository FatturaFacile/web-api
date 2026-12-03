<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Support;

/**
 * Node-link payload of the Sankey diagram: cost pools and the indirect labour on the left, the allocation drivers in the middle, the job orders on the right.
 * Labels of pools and jobs are data; the label of a driver is a translation key (label_key) that the client resolves in its own language.
 */
final readonly class Sankey
{
    /**
     * @param  list<array{id: string, type: string, label: string|null, label_key: string|null, tier: string|null}>  $nodes
     * @param  list<array{source: string, target: string, value: numeric-string}>  $links
     */
    public function __construct(public array $nodes, public array $links) {}

    /**
     * @return array{nodes: list<array{id: string, type: string, label: string|null, label_key: string|null, tier: string|null}>, links: list<array{source: string, target: string, value: string}>}
     */
    public function toArray(): array
    {
        return ['nodes' => $this->nodes, 'links' => $this->links];
    }
}
