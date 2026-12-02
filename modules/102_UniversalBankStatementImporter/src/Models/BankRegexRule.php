<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\GeneralLedger\Models\ChartOfAccount;
use Modules\UniversalBankStatementImporter\Domain\Enums\MatchField;
use Modules\UniversalBankStatementImporter\Domain\Enums\RuleActionType;

/**
 * One step of the ordered rule engine: a PCRE pattern on a line field, optional amount / direction / currency conditions, and what to do on a match
 * (extract an invoice number, a QR / SCOR reference or a customer code, route the line straight to a ledger account, take a fee, flag an FX difference,
 * ignore the line).
 *
 * @property string|null $bank_import_profile_id
 * @property int $priority
 * @property string $name
 * @property bool $is_active
 * @property bool $stop_on_match
 * @property MatchField $match_field
 * @property string $pattern
 * @property array<string, mixed>|null $conditions
 * @property RuleActionType $action_type
 * @property string|null $extraction_group
 * @property string|null $target_gl_account_id
 * @property string|null $tax_code_id
 * @property array<string, mixed>|null $booking_template
 * @property int $learned_from_count
 * @property bool $is_learned
 */
final class BankRegexRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'bank_regex_rules';

    protected function casts(): array
    {
        return [
            'priority' => 'integer',
            'is_active' => 'boolean',
            'stop_on_match' => 'boolean',
            'match_field' => MatchField::class,
            'action_type' => RuleActionType::class,
            'conditions' => 'array',
            'booking_template' => 'array',
            'learned_from_count' => 'integer',
            'is_learned' => 'boolean',
        ];
    }

    /** @return BelongsTo<BankImportProfile, $this> */
    public function profile(): BelongsTo
    {
        return $this->belongsTo(BankImportProfile::class, 'bank_import_profile_id');
    }

    /** @return BelongsTo<ChartOfAccount, $this> */
    public function targetAccount(): BelongsTo
    {
        return $this->belongsTo(ChartOfAccount::class, 'target_gl_account_id');
    }
}
