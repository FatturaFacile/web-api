<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Models;

use App\Models\PosSession;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Z report of a closed session: the printable summary and the General Ledger entry it generated.
 *
 * @property string $pos_session_id
 * @property string $pos_terminal_id
 * @property string $report_number
 * @property array<string, mixed> $payload
 * @property string|null $journal_entry_id
 * @property string|null $generated_by
 * @property CarbonInterface $generated_at
 */
final class PosZReport extends BaseEnterpriseModel
{
    protected $table = 'pos_z_reports';

    protected function casts(): array
    {
        return [
            'payload' => 'array',
            'generated_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<PosSession, $this> */
    public function session(): BelongsTo
    {
        return $this->belongsTo(PosSession::class, 'pos_session_id');
    }
}
