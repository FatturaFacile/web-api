<?php

declare(strict_types=1);

namespace Modules\Treasury\Services\F24;

use Illuminate\Support\Collection;
use Illuminate\Validation\ValidationException;
use Modules\Treasury\Models\F24TaxCredit;

/**
 * The register of the tax credits the company can compensate in the F24.
 */
final class F24TaxCreditService
{
    /**
     * @return Collection<int, F24TaxCredit>
     */
    public function list(): Collection
    {
        return F24TaxCredit::query()->orderByDesc('reference_year')->orderBy('tax_code')->get();
    }

    /**
     * Creates the credit of a code and year or replaces its available amount.
     *
     * @param  array{tax_code: string, reference_year: string, available_amount: numeric-string|float|int, origin?: string|null}  $data
     *
     * @throws ValidationException when the new amount is below what has already been compensated
     */
    public function upsert(array $data, string $tenantId): F24TaxCredit
    {
        $credit = F24TaxCredit::query()->firstOrNew([
            'tenant_id' => $tenantId,
            'tax_code' => strtoupper(trim($data['tax_code'])),
            'reference_year' => $data['reference_year'],
        ]);
        $available = bcadd((string) $data['available_amount'], '0', 2);

        if ($credit->exists && bccomp($available, (string) $credit->used_amount, 2) === -1) {
            throw ValidationException::withMessages(['available_amount' => __('treasury_flows.f24.issue.credit_below_used', ['used' => (string) $credit->used_amount])]);
        }

        $credit->fill(['available_amount' => $available, 'origin' => $data['origin'] ?? $credit->origin])->save();

        return $credit->refresh();
    }
}
