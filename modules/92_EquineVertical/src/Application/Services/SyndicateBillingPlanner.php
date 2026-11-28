<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Services;

use App\Models\Contact;
use Illuminate\Database\Eloquent\Collection;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Domain\Services\OwnershipSharesPolicy;
use Modules\EquineVertical\Domain\Services\SyndicateSplitCalculator;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\CoOwnershipShare;
use Modules\EquineVertical\Models\PatientDossier;

/**
 * Plans the syndicate split billing of a horse: the unbilled expenses of the period divided between the owners that hold the horse on the last day
 * of the period (their shares must total 100.0000 %). The same plan feeds the preview and the invoice generation.
 *
 * @phpstan-type Plan array{
 *     dossier: PatientDossier,
 *     shares: Collection<int, CoOwnershipShare>,
 *     expenses: Collection<int, BillableExpense>,
 *     split: array{lines: array<string, array<string, array{net_cents: int, vat_cents: int}>>, owners: array<string, array{net_cents: int, vat_cents: int, gross_cents: int}>}
 * }
 */
final class SyndicateBillingPlanner
{
    public function __construct(
        private readonly SyndicateShares $shares,
        private readonly OwnershipSharesPolicy $policy,
        private readonly SyndicateSplitCalculator $calculator,
    ) {}

    /**
     * @return Plan
     *
     * @throws EquineException shares_must_total_100
     */
    public function plan(PatientDossier $dossier, string $from, string $to, bool $lock = false): array
    {
        $shares = $this->shares->activeOn((string) $dossier->id, $to);
        $this->policy->assertTotals100($shares->map(static fn (CoOwnershipShare $share): string => (string) $share->ownership_percentage)->all());

        $query = BillableExpense::query()
            ->where('dossier_id', $dossier->id)
            ->whereNull('billed_at')
            ->whereBetween('expense_date', [$from, $to])
            ->orderBy('expense_date')
            ->orderBy('created_at');

        if ($lock) {
            $query->lockForUpdate();
        }

        $expenses = $query->get();
        $weights = [];

        foreach ($shares as $share) {
            $weights[(string) $share->owner_customer_id] = $this->policy->toBasisUnits((string) $share->ownership_percentage);
        }

        $split = $this->calculator->split(
            $expenses->map(static fn (BillableExpense $expense): array => [
                'id' => (string) $expense->id,
                'net_cents' => (int) round((float) $expense->amount_net * 100),
                'vat_rate' => (float) $expense->vat_rate,
            ])->values()->all(),
            $weights,
        );

        return ['dossier' => $dossier, 'shares' => $shares, 'expenses' => $expenses, 'split' => $split];
    }

    public function ownerName(?Contact $contact): string
    {
        if ($contact === null) {
            return '';
        }

        $company = trim((string) $contact->company_name);

        return $company !== '' ? $company : trim($contact->first_name.' '.$contact->last_name);
    }
}
