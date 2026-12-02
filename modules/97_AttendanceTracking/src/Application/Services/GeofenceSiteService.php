<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Str;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

/**
 * The geofence sites of the company and the secrets of their kiosk terminals. A terminal secret is shown once, when it is issued, as
 * "<site id>.<secret>"; only the SHA-256 digest of the secret is stored.
 */
final class GeofenceSiteService
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, VirtualGeofenceSite>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return VirtualGeofenceSite::query()
            ->when(isset($filters['is_active']), static fn ($query) => $query->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->when(! empty($filters['country_code']), static fn ($query) => $query->where('country_code', strtoupper((string) $filters['country_code'])))
            ->when(! empty($filters['q']), static fn ($query) => $query->where(static fn ($inner) => $inner->whereRaw('LOWER(name) LIKE ?', ['%'.mb_strtolower((string) $filters['q']).'%'])->orWhereRaw('LOWER(code) LIKE ?', ['%'.mb_strtolower((string) $filters['q']).'%'])))
            ->orderBy('name')
            ->paginate($perPage);
    }

    /**
     * @throws AttendanceException site_not_found
     */
    public function find(string $id): VirtualGeofenceSite
    {
        $site = VirtualGeofenceSite::query()->find($id);

        if (! $site instanceof VirtualGeofenceSite) {
            throw AttendanceException::because('site_not_found', [], 404);
        }

        return $site;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): VirtualGeofenceSite
    {
        return VirtualGeofenceSite::query()->create($this->attributes($data) + ['created_by' => $userId, 'is_active' => $data['is_active'] ?? true]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): VirtualGeofenceSite
    {
        $site = $this->find($id);
        $site->update($this->attributes($data) + (array_key_exists('is_active', $data) ? ['is_active' => (bool) $data['is_active']] : []));

        return $site->refresh();
    }

    public function delete(string $id): void
    {
        $this->find($id)->delete();
    }

    /**
     * Issue a new terminal secret (the old one stops working). The result is the only time the secret is visible.
     *
     * @return array{site: VirtualGeofenceSite, token: string}
     */
    public function issueKioskToken(string $id): array
    {
        $site = $this->find($id);
        $secret = Str::random(48);
        $site->forceFill(['kiosk_terminal_token' => hash('sha256', $secret), 'kiosk_token_issued_at' => CarbonImmutable::now()])->save();

        return ['site' => $site, 'token' => $site->id.'.'.$secret];
    }

    public function revokeKioskToken(string $id): VirtualGeofenceSite
    {
        $site = $this->find($id);
        $site->forceFill(['kiosk_terminal_token' => null, 'kiosk_token_issued_at' => null])->save();

        return $site;
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function attributes(array $data): array
    {
        $attributes = array_intersect_key($data, array_flip(['name', 'code', 'address', 'country_code', 'latitude', 'longitude', 'radius_meters']));

        if (isset($attributes['country_code'])) {
            $attributes['country_code'] = strtoupper((string) $attributes['country_code']);
        }

        if (array_key_exists('allowed_wifi_ssids', $data)) {
            $attributes['allowed_wifi_ssids'] = array_values(array_unique(array_filter(array_map(static fn ($ssid): string => trim((string) $ssid), (array) $data['allowed_wifi_ssids']), static fn (string $ssid): bool => $ssid !== '')));
        }

        return $attributes;
    }
}
