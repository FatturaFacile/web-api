<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Enums\ReconStatus;
use Modules\GroupConsolidation\Domain\Enums\Severity;
use Modules\GroupConsolidation\Domain\Services\ConsolidationEngine;
use Modules\GroupConsolidation\Domain\Services\OwnershipCalculator;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsReportingPackage;
use Modules\GroupConsolidation\Models\ConsReportingPackageLine;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * The pre-run checks of the consolidation wizard: ownership tree, reporting packages, exchange rates, goodwill policy, acquisition data and intercompany
 * tagging. Errors block the run; warnings and info items are reported with it.
 */
final readonly class ValidationService
{
    public function __construct(
        private InputLoader $loader,
        private OwnershipCalculator $ownership,
        private ConsolidationEngine $engine,
    ) {}

    /**
     * @return array{ready: bool, checks: list<array{code: string, severity: string, ok: bool, node_id: string|null, params: array<string, scalar>}>}
     */
    public function check(ConsPerimeter $perimeter): array
    {
        $nodes = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->orderBy('code')->get();
        $checks = [];

        $add = static function (string $code, Severity $severity, bool $ok, ?string $nodeId = null, array $params = []) use (&$checks): void {
            $checks[] = ['code' => $code, 'severity' => $severity->value, 'ok' => $ok, 'node_id' => $nodeId, 'params' => $params];
        };

        $add('holding_present', Severity::Error, $nodes->isNotEmpty() && $nodes->whereNull('parent_node_id')->count() === 1);

        $plain = [];

        foreach ($nodes as $node) {
            $plain[] = ['id' => (string) $node->id, 'parent_id' => $node->parent_node_id !== null ? (string) $node->parent_node_id : null, 'direct_pct' => (string) $node->direct_ownership_pct];
        }

        $calculation = $this->ownership->calculate($plain);
        $issues = array_values(array_filter($calculation['issues'], static fn (array $issue): bool => ! in_array($issue['code'], ['below_significant_influence', 'missing_holding'], true)));

        $add('ownership_tree', Severity::Error, $issues === []);

        foreach ($issues as $issue) {
            $add($issue['code'], Severity::Error, false, $issue['node_id'], $issue['params']);
        }

        foreach ($calculation['issues'] as $issue) {
            if ($issue['code'] === 'below_significant_influence') {
                $add($issue['code'], Severity::Warning, false, $issue['node_id'], $issue['params']);
            }
        }

        $this->nodeChecks($perimeter, $nodes->all(), $calculation['nodes'], $add);

        $infos = $this->loader->nodes($perimeter);
        $packages = $this->loader->packages($perimeter);
        $rates = $this->loader->rates($perimeter, $infos);

        $ratesComplete = true;

        foreach ($infos as $info) {
            if (! isset($rates[$info->id])) {
                $ratesComplete = false;
                $add('rates_complete', Severity::Error, false, $info->id, ['currency' => $info->functionalCurrency]);
            }
        }

        if ($ratesComplete) {
            $add('rates_complete', Severity::Error, true);
        }

        $this->lotChecks($perimeter, $infos, $add);

        $hasBlocking = false;

        foreach ($checks as $check) {
            if ($check['severity'] === Severity::Error->value && ! $check['ok']) {
                $hasBlocking = true;
            }
        }

        if (! $hasBlocking && $infos !== []) {
            foreach ($this->engine->reconcile($infos, $packages, $rates, $perimeter->presentation_currency, (string) $perimeter->fx_tolerance, (string) $perimeter->in_transit_tolerance) as $pair) {
                if ($pair['status'] === ReconStatus::Variance->value) {
                    $add('reciprocal_variance', Severity::Warning, false, (string) $pair['node_a_id'], ['kind' => $pair['kind'], 'a' => $pair['node_a_name'], 'b' => $pair['node_b_name'], 'residual' => $pair['residual']]);
                }
            }
        }

        return ['ready' => ! $hasBlocking, 'checks' => $checks];
    }

    /**
     * @param  list<ConsSubsidiaryNode>  $nodes
     * @param  array<string, array{effective: string, nci: string, control_chain: bool, depth: int, suggested_method: ConsolidationMethod}>  $state
     * @param  callable(string, Severity, bool, ?string, array<string, scalar>): void  $add
     */
    private function nodeChecks(ConsPerimeter $perimeter, array $nodes, array $state, callable $add): void
    {
        $packages = ConsReportingPackage::query()->where('perimeter_id', $perimeter->id)->get()->keyBy(fn (ConsReportingPackage $package): string => (string) $package->node_id);
        $packagesOk = true;
        $balancedOk = true;
        $goodwillOk = true;
        $acquisitionOk = true;
        $methodOk = true;
        $counterpartyOk = true;

        foreach ($nodes as $node) {
            $id = (string) $node->id;
            $package = $packages[$id] ?? null;

            if ($package === null) {
                $packagesOk = false;
                $add('package_present', Severity::Error, false, $id, ['node' => $node->name]);
            } elseif (! $package->is_balanced) {
                $balancedOk = false;
                $add('package_balanced', Severity::Error, false, $id, ['node' => $node->name]);
            }

            if ($package !== null) {
                $untagged = ConsReportingPackageLine::query()->where('package_id', $package->id)->whereNotNull('ic_tag')->whereNull('counterparty_node_id')->count();

                if ($untagged > 0) {
                    $counterpartyOk = false;
                    $add('ic_counterparty', Severity::Warning, false, $id, ['node' => $node->name, 'lines' => $untagged]);
                }
            }

            $suggested = $state[$id]['suggested_method'] ?? null;

            if ($suggested !== null && $node->parent_node_id !== null && $node->consolidation_method !== $suggested) {
                $methodOk = false;
                $add('method_mismatch', Severity::Warning, false, $id, ['node' => $node->name, 'method' => $node->consolidation_method->value, 'suggested' => $suggested->value]);
            }

            if ($node->parent_node_id === null) {
                continue;
            }

            if ($node->consolidation_method !== ConsolidationMethod::EquityMethod) {
                if ($node->goodwill_policy === GoodwillPolicy::Amortize) {
                    $years = $node->goodwill_amortization_years;

                    if (! $perimeter->accounting_standard->allowsGoodwillAmortization()) {
                        $goodwillOk = false;
                        $add('goodwill_policy', Severity::Error, false, $id, ['node' => $node->name, 'standard' => $perimeter->accounting_standard->value]);
                    } elseif ($years === null || $years < 5 || $years > 10) {
                        $goodwillOk = false;
                        $add('goodwill_years', Severity::Error, false, $id, ['node' => $node->name]);
                    }
                }
            }

            if ($node->acquisition_date === null || (bccomp((string) $node->acquisition_cost, '0', 4) <= 0 && bccomp((string) $node->net_equity_at_acquisition, '0', 4) === 0)) {
                $acquisitionOk = false;
                $add('acquisition_data', Severity::Warning, false, $id, ['node' => $node->name]);
            }
        }

        $add('package_present', Severity::Error, $packagesOk);
        $add('package_balanced', Severity::Error, $balancedOk);
        $add('goodwill_policy', Severity::Error, $goodwillOk);
        $add('acquisition_data', Severity::Warning, $acquisitionOk);
        $add('method_mismatch', Severity::Warning, $methodOk);
        $add('ic_counterparty', Severity::Warning, $counterpartyOk);
    }

    /**
     * @param  array<string, NodeInfo>  $infos
     * @param  callable(string, Severity, bool, ?string, array<string, scalar>): void  $add
     */
    private function lotChecks(ConsPerimeter $perimeter, array $infos, callable $add): void
    {
        $ok = true;

        foreach (ConsInventoryProfitElimination::query()->where('perimeter_id', $perimeter->id)->get() as $lot) {
            if (! isset($infos[(string) $lot->seller_node_id], $infos[(string) $lot->buyer_node_id])) {
                $ok = false;
                $add('lot_nodes', Severity::Error, false, null, ['item' => $lot->item_reference]);
            }
        }

        $add('lot_nodes', Severity::Error, $ok);
    }
}
