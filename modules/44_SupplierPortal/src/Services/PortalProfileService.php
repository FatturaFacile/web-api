<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Exceptions\BusinessRuleException;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Models\SupplierProfileChange;

/**
 * Company data of a supplier on the portal: it sees what the buyer holds and asks for changes; a change reaches the
 * supplier record only when the buyer approves it. Bank details have their own, stricter flow (callback and two
 * approvals) and are not part of this one.
 */
final readonly class PortalProfileService
{
    public function __construct(private SupplierPortalAccessService $access, private SupplierPortalLedger $ledger) {}

    /**
     * @return array{company_name: string, vat_number: ?string, fiscal_code: ?string, email: ?string, phone: ?string, pec: ?string, sdi_code: ?string, country: ?string, iban_masked: ?string}
     */
    public function current(Supplier $supplier): array
    {
        $contact = $this->access->contactOf($supplier);
        $iban = (string) ($contact->iban ?? '');

        return [
            'company_name' => (string) $supplier->company_name,
            'vat_number' => $supplier->vat_number,
            'fiscal_code' => $supplier->fiscal_code,
            'email' => $contact->email,
            'phone' => $contact->phone,
            'pec' => $contact->pec,
            'sdi_code' => $contact->sdi_code,
            'country' => $contact->country,
            'iban_masked' => $iban === '' ? null : substr($iban, 0, 4).str_repeat('*', max(0, strlen($iban) - 8)).substr($iban, -4),
        ];
    }

    /**
     * @param  array<string, string|null>  $values  only the fields of {@see SupplierProfileChange::Fields}
     *
     * @throws BusinessRuleException
     */
    public function request(Supplier $supplier, array $values, ?string $reason): SupplierProfileChange
    {
        $requested = array_intersect_key($values, array_flip(SupplierProfileChange::Fields));
        $current = $this->current($supplier);
        $changed = array_filter($requested, static fn (?string $value, string $field): bool => (string) $value !== (string) ($current[$field] ?? ''), ARRAY_FILTER_USE_BOTH);

        if ($changed === []) {
            throw new BusinessRuleException('Nothing changes: the data is the same as the one the buyer holds.');
        }

        if (isset($changed['company_name']) && trim((string) $changed['company_name']) === '') {
            throw new BusinessRuleException('The company name cannot be empty.');
        }

        return DB::transaction(function () use ($supplier, $changed, $current, $reason): SupplierProfileChange {
            if (SupplierProfileChange::query()->where('supplier_id', $supplier->id)->where('status', SupplierProfileChange::Pending)->lockForUpdate()->exists()) {
                throw new BusinessRuleException('A change of the company data is already waiting for the buyer.');
            }

            $change = SupplierProfileChange::query()->create([
                'tenant_id' => $supplier->tenant_id,
                'supplier_id' => $supplier->id,
                'current_values' => array_intersect_key($current, $changed),
                'requested_values' => $changed,
                'reason' => $reason,
                'status' => SupplierProfileChange::Pending,
            ]);

            $this->ledger->record('SUPPLIER_PROFILE_CHANGE_REQUESTED', $change, ['supplier_id' => $supplier->id, 'fields' => array_keys($changed)]);

            return $change;
        });
    }

    /**
     * @throws BusinessRuleException
     */
    public function approve(SupplierProfileChange $change, string $userId, ?string $note): SupplierProfileChange
    {
        return DB::transaction(function () use ($change, $userId, $note): SupplierProfileChange {
            $locked = SupplierProfileChange::query()->whereKey($change->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== SupplierProfileChange::Pending) {
                throw new BusinessRuleException('This change was already decided.');
            }

            $supplier = Supplier::query()->findOrFail($locked->supplier_id);
            $contact = $this->access->contactOf($supplier);
            $values = $locked->requested_values;

            $contact->fill(array_intersect_key($values, array_flip(['company_name', 'email', 'phone', 'pec', 'sdi_code'])))->save();

            if (isset($values['company_name'])) {
                $supplier->update(['company_name' => $values['company_name']]);
            }

            $locked->update(['status' => SupplierProfileChange::Approved, 'decided_by' => $userId, 'decided_at' => now(), 'decision_note' => $note]);
            $this->ledger->record('SUPPLIER_PROFILE_CHANGE_APPROVED', $locked, ['supplier_id' => $supplier->id, 'fields' => array_keys($values)]);

            return $locked;
        });
    }

    /**
     * @throws BusinessRuleException
     */
    public function reject(SupplierProfileChange $change, string $userId, string $note): SupplierProfileChange
    {
        return DB::transaction(function () use ($change, $userId, $note): SupplierProfileChange {
            $locked = SupplierProfileChange::query()->whereKey($change->id)->lockForUpdate()->firstOrFail();

            if ($locked->status !== SupplierProfileChange::Pending) {
                throw new BusinessRuleException('This change was already decided.');
            }

            $locked->update(['status' => SupplierProfileChange::Rejected, 'decided_by' => $userId, 'decided_at' => now(), 'decision_note' => $note]);
            $this->ledger->record('SUPPLIER_PROFILE_CHANGE_REJECTED', $locked, ['supplier_id' => $locked->supplier_id]);

            return $locked;
        });
    }
}
