<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use App\Models\User;
use Carbon\CarbonImmutable;
use Modules\GeneralLedger\Services\Consolidation\ConsolidationAccessGuard;
use Modules\GeneralLedger\Services\Consolidation\EntityBalanceReader;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Extracts the trial balance of an internal company (a company of the platform) from its own ledger for the period of the perimeter, and the closing
 * balances of the previous fiscal year as opening balances. The user must be able to read the ledger of that company.
 */
final readonly class InternalPackageExtractor
{
    public function __construct(private ConsolidationAccessGuard $access, private EntityBalanceReader $reader) {}

    /**
     * @return list<array{account_code: string, account_name: string, group_account_code: string|null, nature: string|null, debit: string, credit: string, opening_balance: string|null, counterparty: string|null, ic_tag: string|null}>
     */
    public function extract(ConsPerimeter $perimeter, ConsSubsidiaryNode $node, ?User $user): array
    {
        if ($node->company_tenant_id === null) {
            throw GroupConsolidationException::unprocessable('node_is_external');
        }

        $tenantId = (string) $node->company_tenant_id;
        $this->access->assertCanReadEntities($user, [$tenantId]);

        $start = CarbonImmutable::parse($perimeter->period_start->toDateString())->startOfDay();
        $end = CarbonImmutable::parse($perimeter->period_end->toDateString())->startOfDay();

        $current = $this->reader->read($tenantId, $start, $end);
        $opening = [];

        foreach ($this->reader->read($tenantId, $start->subYear(), $start->subDay()) as $row) {
            $opening[$row['account_code']] = $row;
        }

        $rows = [];

        foreach ($current as $row) {
            $nature = match ($row['account_type']) {
                'asset', 'wip' => 'asset',
                'liability' => 'liability',
                'equity' => 'equity',
                'revenue' => 'revenue',
                default => 'expense',
            };

            $net = $row['net'];
            $openingBalance = null;

            if (in_array($nature, ['asset', 'liability', 'equity'], true)) {
                $openingBalance = Dec::norm($opening[$row['account_code']]['net'] ?? '0');
            }

            $rows[] = [
                'account_code' => $row['account_code'],
                'account_name' => $row['account_name'],
                'group_account_code' => null,
                'nature' => $nature,
                'debit' => Dec::isPositive($net) ? Dec::norm($net) : Dec::zero(),
                'credit' => Dec::isNegative($net) ? Dec::abs($net) : Dec::zero(),
                'opening_balance' => $openingBalance,
                'counterparty' => null,
                'ic_tag' => null,
            ];
        }

        if ($rows === []) {
            throw GroupConsolidationException::unprocessable('ledger_empty');
        }

        return $rows;
    }
}
