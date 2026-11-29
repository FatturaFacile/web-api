<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Commands;

/**
 * Assignment of a sample bag or trolley in consignment ("conto visione") to a sales agent.
 */
final readonly class AssignAgentSampleBagCommand
{
    public function __construct(
        public string $agentName,
        public string $campaign,
        public int $campaignYear,
        public array $items = [],
        public ?string $agentContactId = null,
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId = null): self
    {
        return new self(
            agentName: (string) $data['agent_name'],
            agentContactId: isset($data['agent_contact_id']) && $data['agent_contact_id'] !== '' ? (string) $data['agent_contact_id'] : null,
            campaign: (string) $data['campaign'],
            campaignYear: (int) $data['campaign_year'],
            items: array_values((array) $data['items']),
            userId: $userId,
        );
    }
}
