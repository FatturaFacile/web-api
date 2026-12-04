<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\GroupConsolidation\Application\Commands\PostManualConsolidationJournalCommand;
use Modules\GroupConsolidation\Application\Services\ConsolidationDictionary;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use Modules\GroupConsolidation\Models\ConsEliminationJournalLine;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Posts a manual GAAP adjustment: a balanced journal with at least two lines, each on one side only, numbered ADJ-<year>-<n>.
 */
final readonly class PostManualConsolidationJournalHandler
{
    public function __construct(private PerimeterGuard $guard, private ConsolidationDictionary $dictionary) {}

    public function handle(PostManualConsolidationJournalCommand $command): ConsEliminationJournal
    {
        $perimeter = $this->guard->find($command->perimeterId);
        $this->guard->assertEditable($perimeter);

        if (count($command->lines) < 2) {
            throw GroupConsolidationException::unprocessable('journal_lines_missing');
        }

        $nodeIds = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all();
        $debit = Dec::zero();
        $credit = Dec::zero();
        $lines = [];

        foreach ($command->lines as $index => $line) {
            $lineDebit = Dec::norm((string) ($line['debit'] ?? '0'));
            $lineCredit = Dec::norm((string) ($line['credit'] ?? '0'));

            if ((Dec::isPositive($lineDebit) && Dec::isPositive($lineCredit)) || (Dec::isZero($lineDebit) && Dec::isZero($lineCredit)) || Dec::isNegative($lineDebit) || Dec::isNegative($lineCredit)) {
                throw GroupConsolidationException::unprocessable('journal_line_invalid', ['line' => $index + 1]);
            }

            if (! empty($line['node_id']) && ! in_array((string) $line['node_id'], $nodeIds, true)) {
                throw GroupConsolidationException::unprocessable('node_not_found');
            }

            $debit = Dec::add($debit, $lineDebit);
            $credit = Dec::add($credit, $lineCredit);
            $lines[] = ['code' => $line['account_code'], 'node_id' => $line['node_id'] ?? null, 'debit' => $lineDebit, 'credit' => $lineCredit];
        }

        if (Dec::cmp($debit, $credit) !== 0) {
            throw GroupConsolidationException::unprocessable('journal_unbalanced', ['debit' => $debit, 'credit' => $credit]);
        }

        return DB::transaction(function () use ($command, $perimeter, $lines): ConsEliminationJournal {
            $locale = app()->getLocale();
            $sequence = ConsEliminationJournal::query()->where('perimeter_id', $perimeter->id)->where('is_automatic', false)->count() + 1;

            $journal = ConsEliminationJournal::query()->create([
                'tenant_id' => $perimeter->tenant_id,
                'perimeter_id' => $perimeter->id,
                'number' => sprintf('ADJ-%d-%04d', $perimeter->fiscal_year, $sequence),
                'phase' => EliminationPhase::GaapAdjustment->value,
                'description' => $command->description,
                'description_key' => null,
                'description_params' => null,
                'is_automatic' => false,
                'rationale' => $command->rationale,
                'created_by' => $command->userId,
            ]);

            foreach ($lines as $index => $line) {
                ConsEliminationJournalLine::query()->create([
                    'tenant_id' => $perimeter->tenant_id,
                    'journal_id' => $journal->id,
                    'line_no' => $index + 1,
                    'account_code' => $line['code'],
                    'account_name' => $this->dictionary->accountName($line['code'], $locale),
                    'node_id' => $line['node_id'],
                    'debit' => $line['debit'],
                    'credit' => $line['credit'],
                    'formula' => 'manual',
                    'source_ref' => 'manual',
                ]);
            }

            $this->guard->audit($perimeter, 'journal_posted', ['journal' => $journal->number], $command->userId);

            return $journal->load('lines');
        });
    }

    public function delete(string $journalId, ?string $userId): void
    {
        $journal = ConsEliminationJournal::query()->whereKey($journalId)->first();

        if ($journal === null) {
            throw GroupConsolidationException::notFound('journal_not_found');
        }

        $perimeter = $this->guard->find((string) $journal->perimeter_id);
        $this->guard->assertEditable($perimeter);

        if ($journal->is_automatic) {
            throw GroupConsolidationException::conflict('journal_is_automatic');
        }

        DB::transaction(function () use ($perimeter, $journal, $userId): void {
            ConsEliminationJournalLine::query()->where('journal_id', $journal->id)->forceDelete();
            $journal->forceDelete();
            $this->guard->audit($perimeter, 'journal_deleted', ['journal' => $journal->number], $userId);
        });
    }
}
