<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Application\Services;

use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\PrintDesigner\Models\PrintDocumentTemplate;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;

/**
 * Multi-brand letterhead profiles of the tenant. Only one profile is the default; a profile used by templates is detached from them when deleted.
 */
final class LetterheadProfileService
{
    /**
     * @return Collection<int, TenantLetterheadProfile>
     */
    public function all(): Collection
    {
        return TenantLetterheadProfile::query()->orderByDesc('is_default')->orderBy('brand_name')->get();
    }

    public function find(string $id): TenantLetterheadProfile
    {
        return TenantLetterheadProfile::query()->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): TenantLetterheadProfile
    {
        return DB::transaction(function () use ($data, $userId): TenantLetterheadProfile {
            $profile = TenantLetterheadProfile::query()->create($data + ['created_by' => $userId, 'updated_by' => $userId]);

            if ($profile->is_default || TenantLetterheadProfile::query()->count() === 1) {
                $this->makeDefault($profile);
            }

            return $profile->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(TenantLetterheadProfile $profile, array $data, ?string $userId): TenantLetterheadProfile
    {
        return DB::transaction(function () use ($profile, $data, $userId): TenantLetterheadProfile {
            $profile->update($data + ['updated_by' => $userId]);

            if (($data['is_default'] ?? false) === true) {
                $this->makeDefault($profile);
            }

            return $profile->refresh();
        });
    }

    public function delete(TenantLetterheadProfile $profile): void
    {
        DB::transaction(function () use ($profile): void {
            PrintDocumentTemplate::query()->where('letterhead_profile_id', $profile->getKey())->update(['letterhead_profile_id' => null]);
            $profile->delete();
        });
    }

    private function makeDefault(TenantLetterheadProfile $profile): void
    {
        TenantLetterheadProfile::query()->whereKeyNot($profile->getKey())->where('is_default', true)->update(['is_default' => false]);
        $profile->forceFill(['is_default' => true])->save();
    }
}
