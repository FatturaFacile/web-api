<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Actions;

use App\Models\User;
use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Modules\PoolWellness\Domain\Enums\ComplianceStatus;
use Modules\PoolWellness\Domain\Enums\RegisterEntryType;
use Modules\PoolWellness\Models\RegisterEntry;
use Modules\PoolWellness\Models\WaterChemistryLog;

/**
 * Aggregates the sanitary self-control register (Registro di Autocontrollo, UNI 10637 in Italy, SIA 385/9 in Switzerland) that the ASL / ATS or the
 * cantonal chemist inspects: the water tests (chemistry logs with their evaluation), the filter backwashes, the fresh water make-up in m3, the
 * balance tank sanitizations, the corrective actions and the inspections, newest first, with the out-of-spec parameters of every test and a summary.
 * The window defaults to the last 90 days. The same rows feed the paginated API and the CSV export.
 */
final class GenerateSanitarySelfControlRegisterAction
{
    private const int DEFAULT_DAYS = 90;

    private const int ROW_LIMIT = 20000;

    /**
     * @param  array<string, mixed>  $filters  installation_id, from, to, standard_profile, compliance_status, entry_type, out_of_spec_only
     * @return array{summary: array<string, mixed>, entries: list<array<string, mixed>>, total: int}
     */
    public function execute(array $filters, int $page, int $perPage): array
    {
        $all = $this->entries($filters);
        $offset = max(0, ($page - 1) * $perPage);

        return [
            'summary' => $this->summary($all, $filters),
            'entries' => $all->slice($offset, $perPage)->values()->all(),
            'total' => $all->count(),
        ];
    }

    /**
     * Every entry of the window, filtered and sorted newest first.
     *
     * @param  array<string, mixed>  $filters
     * @return Collection<int, array<string, mixed>>
     */
    public function entries(array $filters): Collection
    {
        $from = isset($filters['from']) ? Carbon::parse((string) $filters['from'])->startOfDay() : now()->subDays(self::DEFAULT_DAYS)->startOfDay();
        $to = isset($filters['to']) ? Carbon::parse((string) $filters['to'])->endOfDay() : now()->endOfDay();
        $installationId = $filters['installation_id'] ?? null;
        $type = $filters['entry_type'] ?? null;

        $rows = collect();

        if ($type === null || $type === RegisterEntryType::WATER_TEST->value) {
            $query = WaterChemistryLog::query()->with('installation')->whereBetween('logged_at', [$from, $to])->orderByDesc('logged_at')->limit(self::ROW_LIMIT);

            if ($installationId !== null) {
                $query->where('installation_id', $installationId);
            }

            if (! empty($filters['compliance_status'])) {
                $query->where('compliance_status', $filters['compliance_status']);
            }

            foreach ($query->get() as $log) {
                $rows->push($this->fromLog($log));
            }
        }

        if ($type !== RegisterEntryType::WATER_TEST->value && empty($filters['compliance_status'])) {
            $query = RegisterEntry::query()->with('installation')->whereBetween('recorded_at', [$from, $to])->orderByDesc('recorded_at')->limit(self::ROW_LIMIT);

            if ($installationId !== null) {
                $query->where('installation_id', $installationId);
            }

            if ($type !== null) {
                $query->where('entry_type', $type);
            }

            foreach ($query->get() as $entry) {
                $rows->push($this->fromEntry($entry));
            }
        }

        if (! empty($filters['standard_profile'])) {
            $rows = $rows->filter(static fn (array $row): bool => $row['standard_profile'] === $filters['standard_profile']);
        }

        if (! empty($filters['out_of_spec_only'])) {
            $rows = $rows->filter(static fn (array $row): bool => $row['out_of_spec_parameters'] !== []);
        }

        $rows = $rows->sortByDesc('recorded_at')->values();
        $operators = User::query()->whereIn('id', $rows->pluck('operator_id')->filter()->unique()->all())->pluck('name', 'id');

        $named = [];

        foreach ($rows as $row) {
            $named[] = $this->withOperatorName($row, $operators);
        }

        return new Collection($named);
    }

    /**
     * @param  array<string, mixed>  $row
     * @param  Collection<int|string, string>  $operators  operator name by id
     * @return array<string, mixed>
     */
    private function withOperatorName(array $row, Collection $operators): array
    {
        $row['operator_name'] = $row['operator_id'] === null ? null : ($operators[$row['operator_id']] ?? null);
        unset($row['operator_id']);

        return $row;
    }

    /**
     * @param  Collection<int, array<string, mixed>>  $all
     * @param  array<string, mixed>  $filters
     * @return array<string, mixed>
     */
    private function summary(Collection $all, array $filters): array
    {
        $profiles = $all->pluck('standard_profile')->filter()->unique();

        return [
            'entries_total' => $all->count(),
            'out_of_spec_total' => $all->filter(static fn (array $row): bool => $row['out_of_spec_parameters'] !== [])->count(),
            'backwash_total' => $all->where('entry_type', RegisterEntryType::FILTER_BACKWASH->value)->count(),
            'water_makeup_m3_total' => round((float) $all->where('entry_type', RegisterEntryType::WATER_MAKEUP->value)->sum('quantity_m3'), 2),
            'standard_profile' => $filters['standard_profile'] ?? ($profiles->count() === 1 ? $profiles->first() : null),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function fromLog(WaterChemistryLog $log): array
    {
        $evaluation = (array) $log->evaluation;
        $parameters = (array) ($evaluation['compliance']['parameters'] ?? []);
        $outOfSpec = array_values(array_map(
            static fn (array $parameter): string => (string) $parameter['key'],
            array_filter($parameters, static fn (array $parameter): bool => ($parameter['status'] ?? ComplianceStatus::COMPLIANT->value) !== ComplianceStatus::COMPLIANT->value),
        ));

        return [
            'id' => (string) $log->id,
            'entry_type' => RegisterEntryType::WATER_TEST->value,
            'recorded_at' => $log->logged_at->toIso8601String(),
            'installation_id' => (string) $log->installation_id,
            'installation_name' => $log->installation->name,
            'standard_profile' => ($log->standard_profile ?? $log->installation->standard_profile)->value,
            'compliance_status' => $log->compliance_status?->value,
            'readings' => $log->readings(),
            'out_of_spec_parameters' => $outOfSpec,
            'lsi_state' => $log->lsi_state?->value,
            'quantity_m3' => null,
            'notes' => $log->notes,
            'corrective_actions' => (array) ($evaluation['corrective_actions'] ?? []),
            'operator_id' => $log->operator_id,
            'origin' => 'CHEMISTRY_LOG',
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function fromEntry(RegisterEntry $entry): array
    {
        return [
            'id' => (string) $entry->id,
            'entry_type' => $entry->entry_type->value,
            'recorded_at' => $entry->recorded_at->toIso8601String(),
            'installation_id' => (string) $entry->installation_id,
            'installation_name' => $entry->installation->name,
            'standard_profile' => $entry->installation->standard_profile->value,
            'compliance_status' => null,
            'readings' => null,
            'out_of_spec_parameters' => [],
            'lsi_state' => null,
            'quantity_m3' => $entry->quantity_m3 === null ? null : (float) $entry->quantity_m3,
            'notes' => $entry->notes,
            'corrective_actions' => $entry->corrective_action_code === null ? [] : [['code' => $entry->corrective_action_code, 'severity' => 'WARNING', 'params' => []]],
            'operator_id' => $entry->operator_id,
            'origin' => 'ENTRY',
        ];
    }
}
