<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\PrivateSecurityVigilance\Domain\Enums\ContractStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use Modules\PrivateSecurityVigilance\Models\ContractInvoice;
use Modules\PrivateSecurityVigilance\Models\Site;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;

/**
 * Vigilance service contracts and the protected client sites.
 */
final class ContractService
{
    public function __construct(private readonly TenantContext $tenant) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, VigilanceContract>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        $page = VigilanceContract::query()->with('site')
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', (string) $filters['status']))
            ->when(isset($filters['customer_id']), static fn ($query) => $query->where('customer_id', (string) $filters['customer_id']))
            ->when(isset($filters['service_category']), static fn ($query) => $query->where('service_category', (string) $filters['service_category']))
            ->orderBy('contract_code')
            ->paginate($perPage);
        $this->withCustomerNames($page->items());

        return $page;
    }

    /**
     * A contract with the name of its customer (for the screens).
     *
     * @throws PrivateSecurityException contract_not_found
     */
    public function show(string $id): VigilanceContract
    {
        $contract = $this->find($id);
        $this->withCustomerNames([$contract]);

        return $contract;
    }

    /**
     * @throws PrivateSecurityException contract_not_found
     */
    public function find(string $id): VigilanceContract
    {
        return VigilanceContract::query()->with('site')->find($id) ?? throw PrivateSecurityException::because('contract_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): VigilanceContract
    {
        $contract = VigilanceContract::query()->create($data + ['tenant_id' => (string) $this->tenant->getTenantId(), 'status' => ContractStatus::DRAFT->value])->load('site');
        $this->withCustomerNames([$contract]);

        return $contract;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): VigilanceContract
    {
        $contract = $this->find($id);
        $contract->fill($data)->save();
        $contract->refresh()->load('site');
        $this->withCustomerNames([$contract]);

        return $contract;
    }

    /**
     * @throws PrivateSecurityException contract_in_use
     */
    public function delete(string $id): void
    {
        $contract = $this->find($id);

        if (ContractInvoice::query()->where('vigilance_contract_id', $contract->id)->exists() || AlarmIntervention::query()->where('vigilance_contract_id', $contract->id)->exists()) {
            throw PrivateSecurityException::because('contract_in_use', [], 409);
        }

        $contract->delete();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, Site>
     */
    public function listSites(array $filters, int $perPage): LengthAwarePaginator
    {
        return Site::query()
            ->when(isset($filters['customer_id']), static fn ($query) => $query->where('customer_id', (string) $filters['customer_id']))
            ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->orderBy('name')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function createSite(array $data): Site
    {
        return Site::query()->create($data + ['tenant_id' => (string) $this->tenant->getTenantId()]);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PrivateSecurityException site_not_found
     */
    public function updateSite(string $id, array $data): Site
    {
        $site = Site::query()->find($id) ?? throw PrivateSecurityException::because('site_not_found', [], 404);
        $site->fill($data)->save();

        return $site;
    }

    /**
     * Puts the name of the customer on the contracts (not a column: a presentation attribute read by the resource, never saved).
     *
     * @param  iterable<VigilanceContract>  $contracts
     */
    private function withCustomerNames(iterable $contracts): void
    {
        $ids = [];

        foreach ($contracts as $contract) {
            $ids[] = (string) $contract->customer_id;
        }

        $names = [];

        foreach (Contact::query()->whereIn('id', array_values(array_unique($ids)))->get() as $contact) {
            $company = trim((string) $contact->company_name);
            $names[(string) $contact->id] = $company !== '' ? $company : trim($contact->first_name.' '.$contact->last_name);
        }

        foreach ($contracts as $contract) {
            $contract->setAttribute('customer_name', $names[(string) $contract->customer_id] ?? null);
            $contract->syncOriginalAttribute('customer_name');
        }
    }
}
