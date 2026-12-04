<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Handlers;

use Modules\IntellectualProperty\Application\Commands\CalculateInventorAwardCommand;
use Modules\IntellectualProperty\Application\Services\InventorAwardService;
use Modules\IntellectualProperty\Models\IpInventorAward;

final class CalculateInventorAwardHandler
{
    public function __construct(private readonly InventorAwardService $awards) {}

    /**
     * @return array{award_amount: float, basis: array<string, mixed>}|IpInventorAward
     */
    public function handle(CalculateInventorAwardCommand $command): array|IpInventorAward
    {
        if (! $command->persist || $command->familyId === null) {
            return $this->awards->preview($command->data);
        }

        return $this->awards->create($command->familyId, $command->data, $command->userId);
    }
}
