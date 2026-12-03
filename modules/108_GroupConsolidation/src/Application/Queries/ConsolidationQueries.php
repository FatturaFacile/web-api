<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Queries;

use App\Models\Tenant;
use App\Models\User;
use Illuminate\Database\Eloquent\Collection;
use Modules\GroupConsolidation\Application\Services\InputLoader;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Application\Services\StoredState;
use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Enums\AccountingStandard;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Enums\IcTag;
use Modules\GroupConsolidation\Domain\Enums\LotKind;
use Modules\GroupConsolidation\Domain\Enums\LotSource;
use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;
use Modules\GroupConsolidation\Domain\Enums\RateType;
use Modules\GroupConsolidation\Domain\Enums\ReconStatus;
use Modules\GroupConsolidation\Domain\Enums\Section;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Services\ConsolidationEngine;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsAuditEvent;
use Modules\GroupConsolidation\Models\ConsGoodwillSchedule;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * Read models of the module: the dictionary of the screens, the translation worksheets, the journals, the goodwill schedules, the reciprocal reconciliation
 * and the audit trail.
 */
final readonly class ConsolidationQueries
{
    private const array Countries = ['CH', 'IT', 'DE', 'FR', 'AT', 'LI', 'ES', 'GB', 'US'];

    public function __construct(
        private PerimeterGuard $guard,
        private InputLoader $loader,
        private StoredState $state,
        private ConsolidationEngine $engine,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function dictionary(): array
    {
        $options = static fn (string $group, array $values): array => array_map(
            static fn (string $value): array => ['value' => $value, 'label_key' => 'CONS.ENUM.'.$group.'.'.strtoupper($value)],
            $values,
        );

        // Only the companies the user is a member of: the group can hold them as internal entities.
        $user = request()->user();
        $memberships = $user instanceof User ? $user->tenants()->orderBy('name')->get(['tenants.id', 'tenants.name', 'tenants.country', 'tenants.default_currency']) : collect();

        $companies = $memberships
            ->map(static fn (Tenant $tenant): array => ['tenant_id' => (string) $tenant->id, 'name' => $tenant->name, 'country' => $tenant->country, 'currency' => $tenant->default_currency])
            ->all();

        return [
            'standards' => $options('STANDARD', AccountingStandard::values()),
            'currencies' => ['CHF', 'EUR'],
            'node_currencies' => ['CHF', 'EUR', 'USD', 'GBP'],
            'methods' => $options('METHOD', ConsolidationMethod::values()),
            'natures' => $options('NATURE', AccountNature::values()),
            'phases' => $options('PHASE', EliminationPhase::values()),
            'statuses' => $options('STATUS', PerimeterStatus::values()),
            'ic_tags' => $options('IC_TAG', IcTag::values()),
            'rate_types' => $options('RATE_TYPE', RateType::values()),
            'lot_kinds' => $options('LOT_KIND', LotKind::values()),
            'lot_sources' => $options('LOT_SOURCE', LotSource::values()),
            'goodwill_policies' => $options('GOODWILL_POLICY', GoodwillPolicy::values()),
            'sections' => $options('SECTION', Section::values()),
            'recon_statuses' => $options('RECON_STATUS', ReconStatus::values()),
            'countries' => self::Countries,
            'companies' => $companies,
        ];
    }

    /**
     * @return list<array{standard: string, accounts: list<array<string, mixed>>}>
     */
    public function chartPresets(?string $standard): array
    {
        $standards = $standard !== null && $standard !== '' ? [AccountingStandard::tryFrom($standard) ?? throw GroupConsolidationException::unprocessable('standard_invalid')] : AccountingStandard::cases();

        return array_map(static fn (AccountingStandard $item): array => ['standard' => $item->value, 'accounts' => GroupChart::preset($item)], $standards);
    }

    /**
     * Translation worksheets of the run, one per entity.
     *
     * @return list<array<string, mixed>>
     */
    public function translation(string $perimeterId, bool $withLines): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $this->state->assertExecuted($perimeter);

        $nodes = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->orderBy('code')->get()->keyBy(fn (ConsSubsidiaryNode $node): string => (string) $node->id);
        $result = [];

        foreach ($this->state->translations($perimeter) as $nodeId => $translation) {
            $row = [
                'node_id' => $nodeId,
                'node_name' => $nodes[$nodeId]->name ?? $nodeId,
                'local_currency' => $translation->localCurrency,
                'presentation_currency' => $translation->presentationCurrency,
                'closing_rate' => $translation->rates->closing,
                'average_rate' => $translation->rates->average,
                'historical_rate' => $translation->rates->historical,
                'opening_rate' => $translation->rates->opening,
                'assets_translated' => $translation->assets,
                'liabilities_translated' => $translation->liabilities,
                'equity_translated' => $translation->equity,
                'net_income_translated' => $translation->netIncome,
                'net_assets_closing' => $translation->netAssetsClosing,
                'cta' => $translation->cta,
            ];

            if ($withLines) {
                $row['lines'] = array_values(array_map(
                    static fn ($line): array => [
                        'account_code' => $line->accountCode,
                        'nature' => $line->nature->value,
                        'local_balance' => $line->local,
                        'rate_type_applied' => $line->rateType->value,
                        'rate' => $line->rate,
                        'translated_balance' => $line->translated,
                    ],
                    $translation->lines,
                ));
            }

            $result[] = $row;
        }

        usort($result, static fn (array $a, array $b): int => strcmp((string) $a['node_name'], (string) $b['node_name']));

        return $result;
    }

    /**
     * Goodwill (badwill) schedule of every entity with a first consolidation difference.
     *
     * @return list<array<string, mixed>>
     */
    public function goodwill(string $perimeterId): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $rows = ConsGoodwillSchedule::query()->where('perimeter_id', $perimeter->id)->where('kind', '!=', 'pending')->orderBy('fiscal_year')->get()->groupBy('node_id');
        $nodes = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->orderBy('code')->get();
        $result = [];

        foreach ($nodes as $node) {
            /** @var Collection<int, ConsGoodwillSchedule>|null $schedule */
            $schedule = $rows[(string) $node->id] ?? null;

            if ($schedule === null || $schedule->isEmpty()) {
                continue;
            }

            $first = $schedule->first();

            $result[] = [
                'node_id' => (string) $node->id,
                'node_name' => $node->name,
                'method' => $node->consolidation_method->value,
                'goodwill_policy' => $node->goodwill_policy->value,
                'years' => $node->goodwill_amortization_years,
                'initial_difference' => (string) $first->initial_difference,
                'kind' => $first->kind,
                'fair_value_stepup' => (string) $first->fair_value_stepup,
                'rows' => $schedule->map(static fn (ConsGoodwillSchedule $row): array => [
                    'fiscal_year' => (int) $row->fiscal_year,
                    'opening' => (string) $row->opening,
                    'amortization' => (string) $row->amortization,
                    'impairment' => (string) $row->impairment,
                    'accumulated_amortization' => (string) $row->accumulated_amortization,
                    'net_book_value' => (string) $row->net_book_value,
                    'impairment_reason' => $row->impairment_reason,
                ])->values()->all(),
            ];
        }

        return $result;
    }

    /**
     * Reciprocal matching of the intercompany pairs, computed from the current inputs.
     *
     * @return array{pairs: list<array<string, mixed>>, summary: array<string, int|string>}
     */
    public function reconciliation(string $perimeterId): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $nodes = $this->loader->nodes($perimeter);
        $rates = $this->loader->rates($perimeter, $nodes);

        foreach ($nodes as $node) {
            if (! isset($rates[$node->id])) {
                throw GroupConsolidationException::unprocessable('rates_incomplete', ['currency' => $node->functionalCurrency]);
            }
        }

        $pairs = $this->engine->reconcile($nodes, $this->loader->packages($perimeter), $rates, $perimeter->presentation_currency, (string) $perimeter->fx_tolerance, (string) $perimeter->in_transit_tolerance);

        $summary = ['pairs' => count($pairs), 'matched' => 0, 'within_tolerance' => 0, 'in_transit' => 0, 'variances' => 0, 'total_variance' => Dec::zero()];

        foreach ($pairs as $pair) {
            match ($pair['status']) {
                ReconStatus::Matched->value => $summary['matched']++,
                ReconStatus::WithinTolerance->value => $summary['within_tolerance']++,
                ReconStatus::InTransit->value => $summary['in_transit']++,
                default => $summary['variances']++,
            };

            $summary['total_variance'] = Dec::add((string) $summary['total_variance'], (string) $pair['residual']);
        }

        return ['pairs' => $pairs, 'summary' => $summary];
    }

    /**
     * @return list<array<string, mixed>>
     */
    public function auditTrail(string $perimeterId): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $events = ConsAuditEvent::query()->where('perimeter_id', $perimeter->id)->orderByDesc('created_at')->orderByDesc('id')->limit(500)->get();
        $users = User::query()->whereIn('id', $events->pluck('user_id')->filter()->unique()->all())->pluck('name', 'id');

        return $events->map(static fn (ConsAuditEvent $event): array => [
            'id' => (string) $event->id,
            'action' => $event->action,
            'user_id' => $event->user_id !== null ? (string) $event->user_id : null,
            'user_name' => $event->user_id !== null ? ($users[(string) $event->user_id] ?? null) : null,
            'payload' => $event->payload,
            'created_at' => $event->created_at?->toIso8601String(),
        ])->all();
    }
}
