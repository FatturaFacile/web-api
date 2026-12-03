<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Enums\PackageSource;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsAccountMapping;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsReportingPackage;
use Modules\GroupConsolidation\Models\ConsReportingPackageLine;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Stores the reporting package of an entity (the trial balance of the period in its functional currency): lines are mapped to the group chart of
 * accounts and tagged for the intercompany eliminations; a new package replaces the previous one.
 */
final class PackageService
{
    private const string BalanceTolerance = '0.0100';

    public function __construct(private readonly PerimeterGuard $guard) {}

    public function find(string $nodeId): ?ConsReportingPackage
    {
        return ConsReportingPackage::query()->where('node_id', $nodeId)->with('lines')->latest('imported_at')->first();
    }

    /**
     * @param  list<array{account_code: string, account_name: string, group_account_code: string|null, nature: string|null, debit: string, credit: string, opening_balance: string|null, counterparty: string|null, ic_tag: string|null}>  $rows
     */
    public function store(ConsPerimeter $perimeter, ConsSubsidiaryNode $node, array $rows, PackageSource $source, ?string $fileName, ?string $userId): ConsReportingPackage
    {
        $this->guard->assertEditable($perimeter);

        $mappings = $this->mappings($perimeter, $node);
        $nodeIndex = $this->nodeIndex($perimeter);
        $prepared = [];
        $totalDebit = Dec::zero();
        $totalCredit = Dec::zero();
        $memoBalance = Dec::zero();

        foreach ($rows as $index => $row) {
            $number = $index + 1;
            $mapping = $mappings[$row['account_code']] ?? null;
            $group = $mapping['group'] ?? $row['group_account_code'];
            $nature = $this->nature($row['nature'], $row['account_code'], $group, $number);
            $group ??= GroupChart::isKnown($row['account_code']) ? $row['account_code'] : $this->genericGroup($nature);

            $tagValue = $row['ic_tag'] ?? ($mapping['ic_tag'] ?? null);
            $tag = $tagValue !== null ? IcTag::tryFrom($tagValue) : null;

            if ($tagValue !== null && $tag === null) {
                throw GroupConsolidationException::unprocessable('package_ic_tag_invalid', ['row' => $number, 'value' => $tagValue]);
            }

            $counterparty = $row['counterparty'] !== null ? ($nodeIndex[strtolower($row['counterparty'])] ?? null) : ($mapping['counterparty'] ?? null);

            if ($row['counterparty'] !== null && $counterparty === null) {
                throw GroupConsolidationException::unprocessable('package_counterparty_unknown', ['row' => $number, 'value' => $row['counterparty']]);
            }

            $balance = Dec::sub($row['debit'], $row['credit']);

            if ($tag?->isMemo()) {
                $memoBalance = Dec::add($memoBalance, $balance);
            } else {
                $totalDebit = Dec::add($totalDebit, $row['debit']);
                $totalCredit = Dec::add($totalCredit, $row['credit']);
            }

            $prepared[] = [
                'line_no' => $number,
                'account_code' => $row['account_code'],
                'account_name' => Str::limit($row['account_name'], 160, ''),
                'group_account_code' => $group,
                'nature' => $nature->value,
                'debit' => $row['debit'],
                'credit' => $row['credit'],
                'balance' => $balance,
                'opening_balance' => $row['opening_balance'],
                'counterparty_node_id' => $counterparty,
                'ic_tag' => $tag?->value,
            ];
        }

        $balanced = Dec::cmp(Dec::abs(Dec::sub($totalDebit, $totalCredit)), self::BalanceTolerance) <= 0;

        return DB::transaction(function () use ($perimeter, $node, $prepared, $source, $fileName, $userId, $totalDebit, $totalCredit, $balanced): ConsReportingPackage {
            $this->deleteFor($node->id);

            $package = ConsReportingPackage::query()->create([
                'tenant_id' => $perimeter->tenant_id,
                'perimeter_id' => $perimeter->id,
                'node_id' => $node->id,
                'source' => $source->value,
                'currency' => $node->functional_currency,
                'file_name' => $fileName,
                'lines_count' => count($prepared),
                'total_debit' => $totalDebit,
                'total_credit' => $totalCredit,
                'is_balanced' => $balanced,
                'imported_at' => now(),
                'imported_by' => $userId,
            ]);

            foreach ($prepared as $line) {
                ConsReportingPackageLine::query()->create($line + ['tenant_id' => $perimeter->tenant_id, 'package_id' => $package->id]);
            }

            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, $source === PackageSource::Internal ? 'package_extracted' : 'package_imported', ['node_id' => $node->id, 'source' => $source->value, 'lines' => count($prepared), 'balanced' => $balanced], $userId);

            return $package->load('lines');
        });
    }

    public function delete(ConsPerimeter $perimeter, ConsSubsidiaryNode $node, ?string $userId): void
    {
        $this->guard->assertEditable($perimeter);

        DB::transaction(function () use ($perimeter, $node, $userId): void {
            $this->deleteFor($node->id);
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'package_deleted', ['node_id' => $node->id], $userId);
        });
    }

    private function deleteFor(string $nodeId): void
    {
        foreach (ConsReportingPackage::query()->where('node_id', $nodeId)->get() as $old) {
            ConsReportingPackageLine::query()->where('package_id', $old->id)->forceDelete();
            $old->forceDelete();
        }
    }

    /**
     * Mappings valid for the entity: the ones of the entity win over the ones of the whole perimeter.
     *
     * @return array<string, array{group: string, ic_tag: string|null, counterparty: string|null}>
     */
    public function mappings(ConsPerimeter $perimeter, ConsSubsidiaryNode $node): array
    {
        $result = [];

        $rows = ConsAccountMapping::query()
            ->where('perimeter_id', $perimeter->id)
            ->where(static fn ($query) => $query->whereNull('node_id')->orWhere('node_id', $node->id))
            ->orderByRaw('CASE WHEN node_id IS NULL THEN 0 ELSE 1 END')
            ->get();

        foreach ($rows as $row) {
            $result[$row->source_account_code] = [
                'group' => $row->group_account_code,
                'ic_tag' => $row->ic_tag?->value,
                'counterparty' => $row->counterparty_node_id !== null ? (string) $row->counterparty_node_id : null,
            ];
        }

        return $result;
    }

    /**
     * Id and code (lower case) of every node of the perimeter, to resolve the counterparty of a line.
     *
     * @return array<string, string>
     */
    private function nodeIndex(ConsPerimeter $perimeter): array
    {
        $index = [];

        foreach (ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->get(['id', 'code']) as $node) {
            $index[strtolower((string) $node->id)] = (string) $node->id;
            $index[strtolower($node->code)] = (string) $node->id;
        }

        return $index;
    }

    private function nature(?string $declared, string $accountCode, ?string $group, int $row): AccountNature
    {
        if ($declared !== null) {
            $nature = AccountNature::tryFrom($declared);

            if ($nature === null) {
                throw GroupConsolidationException::unprocessable('package_nature_invalid', ['row' => $row, 'value' => $declared]);
            }

            return $nature;
        }

        $known = GroupChart::definitions()[$group ?? $accountCode]['nature'] ?? null;

        if ($known !== null) {
            return $known;
        }

        return match ($accountCode[0] ?? '') {
            '1' => AccountNature::Asset,
            '2' => AccountNature::Liability,
            '3' => AccountNature::Equity,
            '4' => AccountNature::Revenue,
            '5', '6', '7', '8' => AccountNature::Expense,
            default => throw GroupConsolidationException::unprocessable('package_nature_missing', ['row' => $row]),
        };
    }

    private function genericGroup(AccountNature $nature): string
    {
        return match ($nature) {
            AccountNature::Asset => GroupChart::OtherAssets,
            AccountNature::Liability => GroupChart::OtherLiabilities,
            AccountNature::Equity => GroupChart::Reserves,
            AccountNature::Revenue => GroupChart::Revenue,
            AccountNature::Expense => GroupChart::OperatingCosts,
        };
    }
}
