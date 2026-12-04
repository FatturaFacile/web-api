<?php

declare(strict_types=1);

namespace App\Services\Sales;

use App\Models\DocumentSequence;
use App\Models\Tenant;
use App\Services\Tenancy\TenantClock;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use InvalidArgumentException;

class DocumentNumberingService
{
    /**
     * Default number prefixes per document type.
     *
     * @var array<string, string>
     */
    private const DEFAULT_PREFIXES = [
        'invoice' => 'INV-',
        'credit_note' => 'CN-',
        'self_invoice' => 'AF-',
        'proforma' => 'PF-',
        'quote' => 'QT-',
        'sales_order' => 'SO-',
        'delivery_note' => 'DDT-',
        'sales_return' => 'RMA-',
        'ddt_transfer' => 'DDT-TR-',
        'ddt_subcontract' => 'DDT-CL-',
        'ddt_consignment' => 'DDT-CD-',
        'dropship_ddt' => 'DDT-DS-',
        'stock_transfer' => 'TRF-',
        'work_order' => 'WO-',
        'workshop_estimate' => 'EST-',
        'workshop_warranty_claim' => 'WAR-',
        'pos_receipt' => 'REC-',
        'pos_order' => 'POS-',
        'pos_z_report' => 'ZRP-',
        'purchase_order' => 'PO-',
        'goods_receipt' => 'GR-',
        'goods_receiving' => 'EM-',
        'purchase_requisition' => 'PR-',
        'purchase_return' => 'RTV-',
        'rfq' => 'RFQ-',
        'landed_cost' => 'LC-',
        'service_report' => 'SR-',
        'appointment' => 'APT-',
        'expense' => 'EXP-',
        'inventory_count' => 'CNT-',
        'inventory_adjustment' => 'ADJ-',
        'pick_list' => 'PICK-',
        'pick_wave' => 'WAVE-',
        'transfer_order' => 'TO-',
        'down_payment_chain' => 'DPC-',
        'deposit_receipt' => 'CAP-',
    ];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly ?TenantClock $clock = null
    ) {}

    /**
     * The document types that have a numbering series.
     *
     * @return list<string>
     */
    public static function documentTypes(): array
    {
        return array_keys(self::DEFAULT_PREFIXES);
    }

    /**
     * The prefix a series gets when it is created without one.
     */
    public static function defaultPrefix(string $documentType): string
    {
        return self::DEFAULT_PREFIXES[$documentType] ?? strtoupper(substr($documentType, 0, 3)).'-';
    }

    /**
     * The number as the document shows it: prefix, fiscal year and the sequential number padded to the width of the series.
     */
    public static function format(string $prefix, int $fiscalYear, int $sequentialNumber, int $padding): string
    {
        return sprintf('%s%d-%s', $prefix, $fiscalYear, str_pad((string) $sequentialNumber, $padding, '0', STR_PAD_LEFT));
    }

    /**
     * Atomically reserve the next gapless number for the document type and fiscal year.
     * Prevents race conditions and duplicate key exceptions using atomic upsert and row locking.
     * Without a fiscal year, the year is the current one on the wall clock of the company, not in UTC.
     *
     * `$padding` only applies when the sequence row is first created for the tenant/year.
     *
     * @return array{number: string, sequential_number: int, fiscal_year: int}
     */
    public function next(string $documentType, ?int $fiscalYear = null, ?string $tenantId = null, int $padding = 4): array
    {
        $tenantId ??= $this->tenantContext->getTenantId();

        if (empty($tenantId)) {
            throw new InvalidArgumentException('Active tenant context is required to generate sequential document numbers.');
        }

        $fiscalYear ??= (int) ($this->clock ?? app(TenantClock::class))->now(Tenant::query()->find($tenantId))->format('Y');

        return DB::transaction(function () use ($documentType, $fiscalYear, $tenantId, $padding): array {
            // Atomically ensure the sequence record exists without crashing on concurrent calls
            DocumentSequence::withoutGlobalScopes()->insertOrIgnore([
                'id' => (string) Str::uuid(),
                'tenant_id' => $tenantId,
                'document_type' => $documentType,
                'fiscal_year' => $fiscalYear,
                'prefix' => self::defaultPrefix($documentType),
                'last_number' => 0,
                'padding' => $padding,
                'created_at' => now(),
                'updated_at' => now(),
            ]);

            /** @var DocumentSequence $sequence */
            $sequence = DocumentSequence::withoutGlobalScopes()
                ->where('tenant_id', $tenantId)
                ->where('document_type', $documentType)
                ->where('fiscal_year', $fiscalYear)
                ->lockForUpdate()
                ->firstOrFail();

            $sequence->last_number++;
            $sequence->save();

            return [
                'number' => self::format($sequence->prefix, $fiscalYear, $sequence->last_number, $sequence->padding),
                'sequential_number' => $sequence->last_number,
                'fiscal_year' => $fiscalYear,
            ];
        }, 5);
    }
}
