<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use App\Models\User;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Services\OwnershipCalculator;
use Modules\GroupConsolidation\Models\ConsExchangeRate;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsPerimeter;
use Modules\GroupConsolidation\Models\ConsReportingPackage;
use Modules\GroupConsolidation\Models\ConsReportingPackageLine;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * The ownership tree of the group: nodes with their direct stake, the effective ownership and the minority interest resolved over multi-tier chains, and the
 * consolidation method.
 */
final class NodeService
{
    public function __construct(private readonly PerimeterGuard $guard, private readonly OwnershipCalculator $calculator) {}

    /**
     * @return Collection<int, ConsSubsidiaryNode>
     */
    public function list(ConsPerimeter $perimeter): Collection
    {
        return ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->with('package')->orderBy('code')->get();
    }

    /**
     * Nested tree: every node carries its children in the `children` relation.
     *
     * @return array{roots: list<ConsSubsidiaryNode>, issues: list<array{code: string, node_id: string|null, params: array<string, scalar>}>}
     */
    public function tree(ConsPerimeter $perimeter): array
    {
        $nodes = $this->list($perimeter);
        $byParent = [];

        foreach ($nodes as $node) {
            $byParent[(string) ($node->parent_node_id ?? '')][] = $node;
        }

        foreach ($nodes as $node) {
            $node->setRelation('children', new Collection($byParent[(string) $node->id] ?? []));
        }

        $roots = array_values($byParent[''] ?? []);

        // Nodes that hang below a missing parent are listed as roots too, so that nothing disappears from the screen.
        $ids = $nodes->pluck('id')->map(static fn (mixed $id): string => (string) $id)->all();

        foreach ($nodes as $node) {
            if ($node->parent_node_id !== null && ! in_array((string) $node->parent_node_id, $ids, true)) {
                $roots[] = $node;
            }
        }

        $issues = $this->calculator->calculate($this->plain($nodes))['issues'];

        return ['roots' => $roots, 'issues' => $issues];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(ConsPerimeter $perimeter, array $data, ?string $userId): ConsSubsidiaryNode
    {
        $this->guard->assertEditable($perimeter);
        $data += ['parent_node_id' => null, 'company_tenant_id' => null];

        return DB::transaction(function () use ($perimeter, $data, $userId): ConsSubsidiaryNode {
            $explicitMethod = $data['consolidation_method'] ?? null;
            $attributes = $this->attributes($perimeter, $data, null);

            $node = ConsSubsidiaryNode::query()->create($attributes + [
                'tenant_id' => $perimeter->tenant_id,
                'perimeter_id' => $perimeter->id,
                'consolidation_method' => $explicitMethod ?? ConsolidationMethod::Full->value,
            ]);

            $this->recompute($perimeter, $explicitMethod === null ? [(string) $node->id] : []);
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'node_created', ['node_id' => $node->id, 'code' => $node->code], $userId);

            return $node->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(ConsSubsidiaryNode $node, array $data, ?string $userId): ConsSubsidiaryNode
    {
        $perimeter = $this->guard->find((string) $node->perimeter_id);
        $this->guard->assertEditable($perimeter);

        return DB::transaction(function () use ($perimeter, $node, $data, $userId): ConsSubsidiaryNode {
            $attributes = $this->attributes($perimeter, $data, $node);

            if (($attributes['parent_node_id'] ?? null) !== null && $this->isDescendant($node, (string) $attributes['parent_node_id'])) {
                throw GroupConsolidationException::unprocessable('ownership_cycle');
            }

            $parentChanged = array_key_exists('parent_node_id', $attributes) && (string) ($attributes['parent_node_id'] ?? '') !== (string) ($node->parent_node_id ?? '');
            $percentageChanged = isset($attributes['direct_ownership_pct']) && bccomp((string) $attributes['direct_ownership_pct'], (string) $node->direct_ownership_pct, 4) !== 0;
            $resuggest = ! array_key_exists('consolidation_method', $data) && ($parentChanged || $percentageChanged);

            $node->update($attributes);
            $this->recompute($perimeter, $resuggest ? [(string) $node->id] : []);
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'node_updated', ['node_id' => $node->id], $userId);

            return $node->refresh();
        });
    }

    public function delete(ConsSubsidiaryNode $node, ?string $userId): void
    {
        $perimeter = $this->guard->find((string) $node->perimeter_id);
        $this->guard->assertEditable($perimeter);

        if (ConsSubsidiaryNode::query()->where('parent_node_id', $node->id)->exists()) {
            throw GroupConsolidationException::conflict('node_has_children');
        }

        DB::transaction(function () use ($perimeter, $node, $userId): void {
            foreach (ConsReportingPackage::query()->where('node_id', $node->id)->get() as $package) {
                ConsReportingPackageLine::query()->where('package_id', $package->id)->forceDelete();
                $package->forceDelete();
            }

            ConsExchangeRate::query()->where('node_id', $node->id)->forceDelete();
            ConsInventoryProfitElimination::query()
                ->where(static fn ($query) => $query->where('seller_node_id', $node->id)->orWhere('buyer_node_id', $node->id))
                ->forceDelete();

            $node->forceDelete();
            $this->recompute($perimeter, []);
            $this->guard->markStale($perimeter);
            $this->guard->audit($perimeter, 'node_deleted', ['node_id' => $node->id, 'code' => $node->code], $userId);
        });
    }

    /**
     * Resolves the effective ownership and the minority share of every node; the method of the given nodes follows the control rules.
     *
     * @param  list<string>  $resuggestMethodFor
     * @return list<array{code: string, node_id: string|null, params: array<string, scalar>}>
     */
    public function recompute(ConsPerimeter $perimeter, array $resuggestMethodFor = []): array
    {
        $nodes = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->get();
        $calculation = $this->calculator->calculate($this->plain($nodes));

        foreach ($nodes as $node) {
            $state = $calculation['nodes'][(string) $node->id] ?? null;

            if ($state === null) {
                continue;
            }

            $changes = ['effective_ownership_pct' => $state['effective'], 'nci_pct' => $state['nci']];

            if (in_array((string) $node->id, $resuggestMethodFor, true) || $node->parent_node_id === null) {
                $changes['consolidation_method'] = $state['suggested_method']->value;
            }

            $node->update($changes);
        }

        return $calculation['issues'];
    }

    /**
     * @param  iterable<ConsSubsidiaryNode>  $nodes
     * @return list<array{id: string, parent_id: string|null, direct_pct: string}>
     */
    private function plain(iterable $nodes): array
    {
        $plain = [];

        foreach ($nodes as $node) {
            $plain[] = [
                'id' => (string) $node->id,
                'parent_id' => $node->parent_node_id !== null ? (string) $node->parent_node_id : null,
                'direct_pct' => (string) $node->direct_ownership_pct,
            ];
        }

        return $plain;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(ConsPerimeter $perimeter, array $data, ?ConsSubsidiaryNode $current): array
    {
        $attributes = $data;

        if (array_key_exists('company_tenant_id', $attributes)) {
            $companyId = $attributes['company_tenant_id'];

            // An internal entity is a company of the platform the user is a member of.
            $user = request()->user();

            if ($companyId !== null && ! ($user instanceof User && $user->tenants()->where('tenants.id', $companyId)->exists())) {
                throw GroupConsolidationException::unprocessable('company_not_found');
            }

            $attributes['is_external'] = $companyId === null;
        }

        $parentId = $attributes['parent_node_id'] ?? null;

        if ($parentId !== null) {
            $parent = ConsSubsidiaryNode::query()->where('perimeter_id', $perimeter->id)->whereKey($parentId)->first();

            if ($parent === null) {
                throw GroupConsolidationException::unprocessable('parent_not_found');
            }

            if ($current !== null && (string) $parent->id === (string) $current->id) {
                throw GroupConsolidationException::unprocessable('ownership_cycle');
            }
        }

        $isRoot = array_key_exists('parent_node_id', $attributes) ? $parentId === null : ($current?->parent_node_id === null && $current !== null);

        if ($isRoot) {
            $attributes['direct_ownership_pct'] = '100';
        }

        $codeTaken = ConsSubsidiaryNode::query()
            ->where('perimeter_id', $perimeter->id)
            ->where('code', $attributes['code'] ?? $current?->code)
            ->when($current !== null, static fn ($query) => $query->whereKeyNot($current->id))
            ->exists();

        if ($codeTaken) {
            throw GroupConsolidationException::conflict('node_code_taken');
        }

        return $attributes;
    }

    private function isDescendant(ConsSubsidiaryNode $node, string $candidateId): bool
    {
        $seen = [];
        $current = $candidateId;

        while ($current !== '' && ! in_array($current, $seen, true)) {
            if ($current === (string) $node->id) {
                return true;
            }

            $seen[] = $current;
            $parent = ConsSubsidiaryNode::query()->whereKey($current)->value('parent_node_id');
            $current = $parent !== null ? (string) $parent : '';
        }

        return false;
    }
}
