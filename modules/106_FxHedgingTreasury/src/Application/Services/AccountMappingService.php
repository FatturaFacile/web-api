<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Models\AccountMapping;
use Modules\FxHedgingTreasury\Models\AccountTemplate;
use Modules\GeneralLedger\Models\ChartOfAccount;

/**
 * Mapping of the posting roles of the module (derivative asset / liability, hedge reserve, derivative result, intercompany interest, ...) to the
 * ledger accounts of the company, with the OIC 32 / FER 27 template of the company jurisdiction as a guide.
 */
final readonly class AccountMappingService
{
    public function __construct(private TenantProfile $profile) {}

    /**
     * @return list<array{role: string, statement_reference: string|null, suggested_code: string|null, label_key: string|null, account_id: string|null, account_code: string|null, account_name: string|null}>
     */
    public function overview(): array
    {
        $jurisdiction = $this->profile->jurisdiction();
        $templates = AccountTemplate::query()->where('jurisdiction', $jurisdiction)->get()->keyBy(static fn (AccountTemplate $template): string => $template->role->value);
        $mappings = AccountMapping::query()->get()->keyBy(static fn (AccountMapping $mapping): string => $mapping->role->value);
        $accounts = ChartOfAccount::query()->whereIn('id', $mappings->pluck('account_id')->all())->get()->keyBy('id');
        $rows = [];

        foreach (HedgingAccountRole::cases() as $role) {
            $template = $templates->get($role->value);
            $mapping = $mappings->get($role->value);
            $account = $mapping === null ? null : $accounts->get($mapping->account_id);

            $rows[] = [
                'role' => $role->value,
                'statement_reference' => $template?->statement_reference,
                'suggested_code' => $template?->suggested_code,
                'label_key' => $template?->label_key,
                'account_id' => $mapping?->account_id,
                'account_code' => $account === null ? null : (string) $account->account_code,
                'account_name' => $account === null ? null : (string) $account->name,
            ];
        }

        return $rows;
    }

    /**
     * @param  list<array{role: string, account_id: string}>  $mappings
     */
    public function save(array $mappings, ?string $actorId): void
    {
        $tenantId = $this->profile->tenantId();

        DB::transaction(function () use ($mappings, $tenantId, $actorId): void {
            foreach ($mappings as $row) {
                $role = HedgingAccountRole::from($row['role']);

                if (! ChartOfAccount::query()->whereKey($row['account_id'])->exists()) {
                    throw FxHedgingException::because('account_not_found', ['role' => $role->value], 404);
                }

                $existing = AccountMapping::query()->withoutGlobalScopes()->where('tenant_id', $tenantId)->where('role', $role->value)->whereNull('deleted_at')->first();

                if ($existing !== null) {
                    $existing->forceFill(['account_id' => $row['account_id']])->save();

                    continue;
                }

                AccountMapping::query()->create(['role' => $role->value, 'account_id' => $row['account_id'], 'created_by' => $actorId]);
            }
        });
    }
}
