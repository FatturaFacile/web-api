<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Compliance;

use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;

/**
 * One line of a generated accounting entry. The ledger account is found through the tenant mapping of the role.
 */
final readonly class ProposedEntryLine
{
    public function __construct(
        public HedgingAccountRole $role,
        public string $debit,
        public string $credit,
        public string $description,
    ) {}

    /**
     * @return array{role: string, debit: string, credit: string, description: string}
     */
    public function toArray(): array
    {
        return ['role' => $this->role->value, 'debit' => $this->debit, 'credit' => $this->credit, 'description' => $this->description];
    }
}
