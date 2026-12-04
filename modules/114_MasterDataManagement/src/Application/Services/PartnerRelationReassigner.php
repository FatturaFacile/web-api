<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Moves every reference to an absorbed partner onto the survivor. The references are discovered from the database catalogue — every foreign key that
 * points at `contacts.id`, whichever module declared it — so invoices, credit notes, quotes, orders, ledger and payment rows, contact persons, addresses,
 * tickets, attachments and tags that are added later are covered without a hand-kept list. Rows that are legally frozen (posted fiscal invoices) keep
 * the party they were issued to and are reported as retained; any constraint that refuses a move aborts the caller's transaction.
 */
class PartnerRelationReassigner
{
    /**
     * Rows that must not be repointed because they are legally frozen: table => [column, value that freezes].
     */
    private const array FROZEN_ROWS = ['invoices' => ['status', 'posted']];

    /**
     * References without a foreign key constraint: [table, column].
     */
    private const array LOOSE_COLUMNS = [['contacts', 'parent_id']];

    /**
     * Polymorphic references to a contact: [table, type column, id column, type value].
     */
    private const array MORPH_REFERENCES = [['crm_activities', 'related_type', 'related_id', 'contact']];

    /**
     * @var list<array{0: string, 1: string}>|null
     */
    private ?array $columns = null;

    /**
     * @return array{repointed: array<string, int>, retained: array<string, int>}
     */
    public function reassign(string $fromId, string $toId): array
    {
        $repointed = [];
        $retained = [];

        foreach ($this->referencingColumns() as [$table, $column]) {
            $query = DB::table($table)->where($column, $fromId);

            if (isset(self::FROZEN_ROWS[$table]) && Schema::hasColumn($table, self::FROZEN_ROWS[$table][0])) {
                [$frozenColumn, $frozenValue] = self::FROZEN_ROWS[$table];
                $kept = (clone $query)->where($frozenColumn, $frozenValue)->count();
                if ($kept > 0) {
                    $retained["{$table}.{$column}"] = $kept;
                }
                $query->where(static fn ($inner) => $inner->where($frozenColumn, '<>', $frozenValue)->orWhereNull($frozenColumn));
            }

            $count = $query->update([$column => $toId]);
            if ($count > 0) {
                $repointed["{$table}.{$column}"] = $count;
            }
        }

        foreach (self::MORPH_REFERENCES as [$table, $typeColumn, $idColumn, $typeValue]) {
            if (! Schema::hasTable($table) || ! Schema::hasColumn($table, $idColumn)) {
                continue;
            }

            $count = DB::table($table)->where($typeColumn, $typeValue)->where($idColumn, $fromId)->update([$idColumn => $toId]);
            if ($count > 0) {
                $repointed["{$table}.{$idColumn}"] = $count;
            }
        }

        return ['repointed' => $repointed, 'retained' => $retained];
    }

    /**
     * Number of rows that reference the partner, per `table.column` (what a merge would move), for the wizard preview.
     *
     * @return array<string, int>
     */
    public function preview(string $partnerId): array
    {
        $counts = [];
        foreach ($this->referencingColumns() as [$table, $column]) {
            $count = DB::table($table)->where($column, $partnerId)->count();
            if ($count > 0) {
                $counts["{$table}.{$column}"] = $count;
            }
        }

        return $counts;
    }

    /**
     * Groups a `table.column => rows` map into the counters of the audit record.
     *
     * @param  array<string, int>  $perTable
     * @return array{invoices: int, orders: int, ledger_entries: int, other: int}
     */
    public function classify(array $perTable): array
    {
        $totals = ['invoices' => 0, 'orders' => 0, 'ledger_entries' => 0, 'other' => 0];

        foreach ($perTable as $reference => $count) {
            $table = explode('.', $reference)[0];
            $group = match (true) {
                (bool) preg_match('/(item|line|row|payment|reminder|attachment|tag|history|log)s?(_|$)/', $table) && ! preg_match('/(journal|ledger)/', $table) => 'other',
                (bool) preg_match('/(journal|ledger|posting|gl_)/', $table) => 'ledger_entries',
                (bool) preg_match('/(^|_)(invoice|invoices|credit_note|credit_notes|debit_note|debit_notes|bill|bills)(_|$)/', $table) => 'invoices',
                (bool) preg_match('/(^|_)(order|orders|quote|quotes|estimate|estimates|delivery_note|delivery_notes)(_|$)/', $table) => 'orders',
                default => 'other',
            };
            $totals[$group] += $count;
        }

        return $totals;
    }

    /**
     * Every (table, column) with a foreign key to contacts.id, plus the references that have no constraint.
     *
     * @return list<array{0: string, 1: string}>
     */
    public function referencingColumns(): array
    {
        if ($this->columns !== null) {
            return $this->columns;
        }

        $references = [];
        foreach (Schema::getTableListing(schemaQualified: false) as $table) {
            foreach (Schema::getForeignKeys($table) as $foreignKey) {
                if ($foreignKey['foreign_table'] === 'contacts' && count($foreignKey['columns']) === 1 && ($table !== 'contacts' || $foreignKey['columns'][0] !== 'id')) {
                    $references[$table.'.'.$foreignKey['columns'][0]] = [$table, $foreignKey['columns'][0]];
                }
            }
        }

        foreach (self::LOOSE_COLUMNS as [$table, $column]) {
            if (Schema::hasColumn($table, $column)) {
                $references[$table.'.'.$column] = [$table, $column];
            }
        }

        return $this->columns = array_values($references);
    }
}
