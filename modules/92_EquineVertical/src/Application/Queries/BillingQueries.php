<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Queries;

use Modules\EquineVertical\Application\Services\SyndicateBillingPlanner;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\CoOwnershipShare;
use Modules\EquineVertical\Models\PatientDossier;

/**
 * Preview of the syndicate split billing: the unbilled expenses of a horse and what each owner will be charged.
 */
final class BillingQueries
{
    public function __construct(private readonly SyndicateBillingPlanner $planner) {}

    /**
     * @return array<string, mixed>
     *
     * @throws EquineException dossier_not_found, shares_must_total_100, invalid_period
     */
    public function preview(string $dossierId, string $from, string $to): array
    {
        if ($to < $from) {
            throw EquineException::because('invalid_period');
        }

        $dossier = PatientDossier::query()->find($dossierId) ?? throw EquineException::because('dossier_not_found', [], 404);
        $plan = $this->planner->plan($dossier, $from, $to);
        $cents = static fn (int $value): string => number_format($value / 100, 2, '.', '');
        $owners = [];

        foreach ($plan['shares'] as $share) {
            $owners[(string) $share->owner_customer_id] = $this->planner->ownerName($share->owner);
        }

        $net = $vat = 0;
        $perOwner = [];

        foreach ($plan['split']['owners'] as $ownerId => $totals) {
            $net += $totals['net_cents'];
            $vat += $totals['vat_cents'];
            $perOwner[] = ['owner_customer_id' => (string) $ownerId, 'owner_name' => $owners[(string) $ownerId] ?? '', 'net' => $cents($totals['net_cents']), 'vat' => $cents($totals['vat_cents']), 'gross' => $cents($totals['gross_cents'])];
        }

        return [
            'dossier_id' => (string) $dossier->id,
            'dossier_name' => $dossier->name,
            'jurisdiction' => $dossier->jurisdiction,
            'period' => ['from' => $from, 'to' => $to],
            'shares' => $plan['shares']->map(static fn (CoOwnershipShare $share): array => [
                'owner_customer_id' => (string) $share->owner_customer_id,
                'owner_name' => $owners[(string) $share->owner_customer_id] ?? '',
                'ownership_percentage' => (string) $share->ownership_percentage,
            ])->values()->all(),
            'expenses' => $plan['expenses']->map(fn (BillableExpense $expense): array => [
                'id' => (string) $expense->id,
                'source' => $expense->source->value,
                'description' => $expense->description,
                'expense_date' => $expense->expense_date->toDateString(),
                'amount_net' => (string) $expense->amount_net,
                'vat_rate' => (string) $expense->vat_rate,
                'split' => collect($plan['split']['lines'][(string) $expense->id])->map(static fn (array $part, string $ownerId): array => [
                    'owner_customer_id' => $ownerId,
                    'amount_net' => $cents($part['net_cents']),
                    'amount_vat' => $cents($part['vat_cents']),
                ])->values()->all(),
            ])->values()->all(),
            'totals' => ['net' => $cents($net), 'vat' => $cents($vat), 'gross' => $cents($net + $vat), 'per_owner' => $perOwner],
        ];
    }
}
