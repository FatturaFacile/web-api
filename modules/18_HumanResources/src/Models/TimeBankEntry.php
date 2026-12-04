<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Carbon\CarbonImmutable;
use Enterprise\Foundation\Concerns\HasUuidV7;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Query\Builder as QueryBuilder;
use Illuminate\Support\Carbon;
use LogicException;

/**
 * One line of the append-only time bank ledger: signed minutes of an employee (the time tracking identity is the user).
 * Credits are positive, time off, expiry and negative adjustments are negative. A wrong line is corrected with a new
 * adjustment, never changed or deleted.
 *
 * @property string $user_id
 * @property string $entry_type
 * @property int $minutes
 * @property Carbon $effective_date
 * @property Carbon|null $expires_on
 * @property string|null $source_key
 * @property int $capped_minutes
 * @property string|null $reason
 * @property string|null $actor_id
 * @property string|null $actor_name
 */
final class TimeBankEntry extends Model
{
    use BelongsToTenant, HasUuidV7;

    public const UPDATED_AT = null;

    public const IMMUTABLE_MESSAGE = 'Time bank entries are immutable.';

    public const string TypeOpening = 'opening';

    public const string TypeOvertimeCredit = 'overtime_credit';

    public const string TypeTimeOffDebit = 'time_off_debit';

    public const string TypeAdjustment = 'adjustment';

    public const string TypeExpiry = 'expiry';

    public $incrementing = false;

    protected $keyType = 'string';

    protected $table = 'hr_time_bank_entries';

    protected $guarded = [];

    protected static function booted(): void
    {
        $refuse = static function (): never {
            throw new LogicException(self::IMMUTABLE_MESSAGE);
        };

        self::updating($refuse);
        self::deleting($refuse);
    }

    protected function casts(): array
    {
        return ['minutes' => 'integer', 'capped_minutes' => 'integer', 'effective_date' => 'date', 'expires_on' => 'date'];
    }

    public function effectiveOn(): CarbonImmutable
    {
        return CarbonImmutable::parse($this->effective_date->toDateString());
    }

    /**
     * @param  QueryBuilder  $query
     */
    public function newEloquentBuilder($query): TimeBankEntryBuilder
    {
        return new TimeBankEntryBuilder($query);
    }
}

/**
 * @extends Builder<TimeBankEntry>
 */
final class TimeBankEntryBuilder extends Builder
{
    /**
     * @param  array<string, mixed>  $values
     */
    public function update(array $values): int
    {
        throw new LogicException(TimeBankEntry::IMMUTABLE_MESSAGE);
    }

    public function delete(): mixed
    {
        throw new LogicException(TimeBankEntry::IMMUTABLE_MESSAGE);
    }

    public function forceDelete(): mixed
    {
        throw new LogicException(TimeBankEntry::IMMUTABLE_MESSAGE);
    }
}
