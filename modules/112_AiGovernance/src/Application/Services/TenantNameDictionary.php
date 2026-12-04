<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Crypt;
use Illuminate\Support\Facades\DB;
use Throwable;

/**
 * The names a company knows (customers, suppliers, contact persons, employees and users) for the named entity recognition of the redactor. The list
 * of one tenant is cached encrypted for a few minutes; it is never mixed with another tenant.
 */
final class TenantNameDictionary
{
    /**
     * @return array{persons: list<string>, organizations: list<string>}
     */
    public function forTenant(string $tenantId): array
    {
        $cached = Cache::get($this->key($tenantId));

        if (is_string($cached)) {
            try {
                $names = json_decode(Crypt::decryptString($cached), true, 512, JSON_THROW_ON_ERROR);

                if (is_array($names) && isset($names['persons'], $names['organizations'])) {
                    return ['persons' => array_values((array) $names['persons']), 'organizations' => array_values((array) $names['organizations'])];
                }
            } catch (Throwable) {
                // A cache entry that cannot be read is rebuilt.
            }
        }

        $names = $this->load($tenantId);
        Cache::put($this->key($tenantId), Crypt::encryptString(json_encode($names, JSON_THROW_ON_ERROR | JSON_UNESCAPED_UNICODE)), (int) config('ai_governance.names.cache_ttl_seconds', 600));

        return $names;
    }

    public function forget(string $tenantId): void
    {
        Cache::forget($this->key($tenantId));
    }

    /**
     * @return array{persons: list<string>, organizations: list<string>}
     */
    private function load(string $tenantId): array
    {
        $limit = (int) config('ai_governance.names.max_rows', 20000);
        $persons = [];
        $organizations = [];

        foreach (DB::table('contacts')->where('tenant_id', $tenantId)->whereNull('deleted_at')->limit($limit)->get(['company_name', 'first_name', 'last_name']) as $row) {
            $this->addPerson($persons, $row->first_name, $row->last_name);
            $this->addName($organizations, $row->company_name);
        }

        foreach (DB::table('contact_persons')->where('tenant_id', $tenantId)->whereNull('deleted_at')->limit($limit)->get(['first_name', 'last_name']) as $row) {
            $this->addPerson($persons, $row->first_name, $row->last_name);
        }

        foreach (DB::table('suppliers')->where('tenant_id', $tenantId)->whereNull('deleted_at')->limit($limit)->pluck('company_name') as $name) {
            $this->addName($organizations, $name);
        }

        $users = DB::table('users')
            ->join('tenant_user', 'tenant_user.user_id', '=', 'users.id')
            ->where('tenant_user.tenant_id', $tenantId)
            ->limit($limit)
            ->pluck('users.name');

        foreach ($users as $name) {
            $this->addName($persons, $name);
        }

        return ['persons' => array_values(array_unique($persons)), 'organizations' => array_values(array_unique($organizations))];
    }

    /**
     * @param  list<string>  $persons
     */
    private function addPerson(array &$persons, mixed $first, mixed $last): void
    {
        $first = trim((string) $first);
        $last = trim((string) $last);

        if ($first !== '' && $last !== '') {
            $persons[] = $first.' '.$last;
            $persons[] = $last.' '.$first;
        }
    }

    /**
     * @param  list<string>  $names
     */
    private function addName(array &$names, mixed $name): void
    {
        $name = trim((string) $name);

        if (mb_strlen($name) >= (int) config('ai_governance.names.min_length', 3)) {
            $names[] = $name;
        }
    }

    private function key(string $tenantId): string
    {
        return 'ai-gov:names:'.$tenantId;
    }
}
