<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Treasury\Models\BankAccount;
use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Enums\ProviderType;
use Modules\UniversalBankStatementImporter\Domain\ValueObjects\ParserConfig;

/**
 * A reusable import template: the file format and the reader settings of one bank, card or fintech export. Rows without a tenant are the system presets
 * (read only; a tenant clones one to adapt it).
 *
 * @property string|null $bank_account_id
 * @property string $code
 * @property string $name
 * @property string|null $description
 * @property ProviderType $provider_type
 * @property FileFormat $file_format
 * @property bool $is_system_preset
 * @property bool $is_active
 * @property array<string, mixed> $parser_config
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property CarbonInterface|null $created_at
 */
final class BankImportProfile extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'bank_import_profiles';

    protected function casts(): array
    {
        return [
            'provider_type' => ProviderType::class,
            'file_format' => FileFormat::class,
            'is_system_preset' => 'boolean',
            'is_active' => 'boolean',
            'parser_config' => 'array',
        ];
    }

    public function config(): ParserConfig
    {
        return ParserConfig::fromArray($this->parser_config);
    }

    /** @return BelongsTo<BankAccount, $this> */
    public function bankAccount(): BelongsTo
    {
        return $this->belongsTo(BankAccount::class, 'bank_account_id');
    }

    /** @return HasMany<BankRegexRule, $this> */
    public function rules(): HasMany
    {
        return $this->hasMany(BankRegexRule::class, 'bank_import_profile_id');
    }
}
