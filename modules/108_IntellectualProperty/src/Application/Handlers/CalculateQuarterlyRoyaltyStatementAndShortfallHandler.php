<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Application\Handlers;

use Modules\IntellectualProperty\Application\Commands\CalculateQuarterlyRoyaltyStatementAndShortfallCommand;
use Modules\IntellectualProperty\Application\Services\RoyaltyStatementService;
use Modules\IntellectualProperty\Domain\Data\RoyaltyResult;
use Modules\IntellectualProperty\Models\IpRoyaltyStatement;

final class CalculateQuarterlyRoyaltyStatementAndShortfallHandler
{
    public function __construct(private readonly RoyaltyStatementService $statements) {}

    /**
     * @return array{result: RoyaltyResult, source_data: array<string, mixed>, period: array{start: string, end: string, months: int}}|IpRoyaltyStatement
     */
    public function handle(CalculateQuarterlyRoyaltyStatementAndShortfallCommand $command): array|IpRoyaltyStatement
    {
        if ($command->persist) {
            return $this->statements->generate($command->agreementId, $command->periodStart, $command->periodEnd, $command->overrides, $command->userId);
        }

        return $this->statements->preview($command->agreementId, $command->periodStart, $command->periodEnd, $command->overrides);
    }
}
