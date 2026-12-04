<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\ShiftStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Domain\Services\LicenseStatusCalculator;
use Modules\PrivateSecurityVigilance\Domain\ValueObjects\LicenseSnapshot;
use Modules\PrivateSecurityVigilance\Models\FirearmLicense;
use Modules\PrivateSecurityVigilance\Models\GuardShiftSchedule;
use Modules\PrivateSecurityVigilance\Models\SecurityGuard;

/**
 * The guard roster and the regulatory documents of every guard.
 */
final class GuardService
{
    public function __construct(private readonly TenantContext $tenant, private readonly LicenseStatusCalculator $statuses) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, SecurityGuard>
     */
    public function list(array $filters, int $perPage): LengthAwarePaginator
    {
        return SecurityGuard::query()
            ->when(isset($filters['search']), static function ($query) use ($filters): void {
                $term = '%'.mb_strtolower((string) $filters['search']).'%';
                $query->where(static fn ($inner) => $inner->whereRaw('LOWER(full_name) LIKE ?', [$term])->orWhereRaw('LOWER(badge_number) LIKE ?', [$term]));
            })
            ->when(isset($filters['qualification']), static fn ($query) => $query->where('qualification', (string) $filters['qualification']))
            ->when(isset($filters['availability_status']), static fn ($query) => $query->where('availability_status', (string) $filters['availability_status']))
            ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->with('licenses')
            ->orderBy('full_name')
            ->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): SecurityGuard
    {
        return SecurityGuard::query()->create($data + ['tenant_id' => (string) $this->tenant->getTenantId()]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): SecurityGuard
    {
        $guard = $this->find($id);
        $guard->fill($data)->save();

        return $guard;
    }

    /**
     * @throws PrivateSecurityException guard_has_open_shifts
     */
    public function delete(string $id): void
    {
        $guard = $this->find($id);

        $open = GuardShiftSchedule::query()->where('security_guard_id', $guard->id)
            ->whereIn('shift_status', [ShiftStatus::PLANNED->value, ShiftStatus::CONFIRMED->value, ShiftStatus::IN_PROGRESS->value])->exists();

        if ($open) {
            throw PrivateSecurityException::because('guard_has_open_shifts', [], 409);
        }

        $guard->delete();
    }

    /**
     * @throws PrivateSecurityException guard_not_found
     */
    public function find(string $id): SecurityGuard
    {
        return SecurityGuard::query()->with('licenses')->find($id) ?? throw PrivateSecurityException::because('guard_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function addLicense(string $guardId, array $data): FirearmLicense
    {
        $guard = $this->find($guardId);

        return FirearmLicense::query()->create($this->withStatus($data) + ['tenant_id' => (string) $this->tenant->getTenantId(), 'security_guard_id' => (string) $guard->id]);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws PrivateSecurityException license_not_found
     */
    public function updateLicense(string $guardId, string $licenseId, array $data): FirearmLicense
    {
        $license = $this->license($guardId, $licenseId);
        $license->fill($this->withStatus($data + $license->only(['document_type', 'expiry_date', 'grace_days', 'verification_status']), $license))->save();

        return $license;
    }

    /**
     * @throws PrivateSecurityException license_not_found
     */
    public function deleteLicense(string $guardId, string $licenseId): void
    {
        $this->license($guardId, $licenseId)->delete();
    }

    private function license(string $guardId, string $licenseId): FirearmLicense
    {
        return FirearmLicense::query()->where('security_guard_id', $guardId)->find($licenseId) ?? throw PrivateSecurityException::because('license_not_found', [], 404);
    }

    /**
     * The stored status follows the expiry date, except for the authority decisions (suspended, revoked) that are stored as requested.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function withStatus(array $data, ?FirearmLicense $current = null): array
    {
        $requested = isset($data['verification_status']) ? VerificationStatus::from($data['verification_status'] instanceof VerificationStatus ? $data['verification_status']->value : (string) $data['verification_status']) : null;

        if (in_array($requested, [VerificationStatus::SUSPENDED, VerificationStatus::REVOKED], true)) {
            $data['verification_status'] = $requested->value;

            return $data;
        }

        $type = $data['document_type'] ?? $current->document_type ?? DocumentType::PREFECTURAL_DECREE;
        $type = $type instanceof DocumentType ? $type : DocumentType::from((string) $type);
        $expiry = Carbon::parse($data['expiry_date'] ?? $current?->expiry_date)->toImmutable();
        $data['verification_status'] = $this->statuses->status(
            new LicenseSnapshot($type, $expiry, (int) ($data['grace_days'] ?? $current->grace_days ?? 0)),
            CarbonImmutable::now(),
            (int) config('private_security_vigilance.compliance.expiring_soon_days'),
        )->value;

        return $data;
    }
}
