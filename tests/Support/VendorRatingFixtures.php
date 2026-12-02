<?php

declare(strict_types=1);

namespace Tests\Support;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Models\Supplier;
use Modules\Quality\Models\QmsNonconformity;
use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;

/**
 * Builders of the vendor rating tests: a company, suppliers, purchase orders with promised dates, goods receipts with
 * rejected quantities, non-conformity reports, invoice match lines and a stub of the compliance dossier. Everything is
 * created inside the context of the given company.
 */
final class VendorRatingFixtures
{
    public static function tenant(string $name = 'Officine Rossi'): Tenant
    {
        return Tenant::create(['name' => $name, 'legal_name' => $name.' Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    }

    /**
     * @template T
     *
     * @param  callable(): T  $callback
     * @return T
     */
    public static function in(Tenant $tenant, callable $callback): mixed
    {
        return app(TenantContext::class)->runWithTenant($tenant, $callback);
    }

    public static function member(Tenant $tenant, string $role = 'purchasing'): User
    {
        $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.it', 'password' => Str::password(20), 'locale' => 'it']);
        $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => null]);

        return $user;
    }

    /**
     * @param  array<string, mixed>  $attributes
     */
    public static function supplier(Tenant $tenant, array $attributes = []): Supplier
    {
        return self::in($tenant, static fn (): Supplier => Supplier::factory()->approved()->create(['tenant_id' => $tenant->id, ...$attributes]));
    }

    /**
     * An approved order. Each line is `['quantity' => 10, 'price' => '5.00', 'due' => '2028-05-01', 'list' => '4.50', 'confirmed_due' => null, 'quantity_confirmed' => null]`.
     *
     * @param  list<array<string, mixed>>  $lines
     * @param  array<string, mixed>  $attributes
     */
    public static function order(Tenant $tenant, Supplier $supplier, array $lines, array $attributes = []): PurchaseOrder
    {
        return self::in($tenant, static function () use ($tenant, $supplier, $lines, $attributes): PurchaseOrder {
            $order = PurchaseOrder::factory()->approved()->create($attributes + [
                'tenant_id' => $tenant->id,
                'supplier_id' => $supplier->id,
                'date' => now()->subMonth()->toDateString(),
            ]);

            foreach (array_values($lines) as $index => $line) {
                PurchaseOrderLine::create([
                    'id' => (string) Str::uuid7(),
                    'tenant_id' => $tenant->id,
                    'purchase_order_id' => $order->id,
                    'line_number' => $index + 1,
                    'description' => 'Line '.($index + 1),
                    'quantity_ordered' => $line['quantity'] ?? 10,
                    'quantity_cancelled' => 0,
                    'unit_price' => $line['price'] ?? '5.00',
                    'list_unit_price' => $line['list'] ?? null,
                    'tax_rate' => 0,
                    'expected_delivery_date' => $line['due'] ?? null,
                    'confirmed_delivery_date' => $line['confirmed_due'] ?? null,
                    'quantity_confirmed' => $line['quantity_confirmed'] ?? null,
                    'receipt_required' => true,
                ]);
            }

            return $order->refresh();
        });
    }

    /**
     * Books one goods receipt on the given date. Quantities by line number: a number is the quantity received and accepted,
     * an array `['received' => 100, 'accepted' => 80, 'rejected' => 20]` sets them one by one.
     *
     * @param  array<int, int|float|string|array<string, int|float|string>>  $quantities
     */
    public static function receive(Tenant $tenant, PurchaseOrder $order, array $quantities, string $date): PurchaseReceipt
    {
        return self::in($tenant, static function () use ($tenant, $order, $quantities, $date): PurchaseReceipt {
            $receipt = PurchaseReceipt::create([
                'id' => (string) Str::uuid7(),
                'tenant_id' => $tenant->id,
                'purchase_order_id' => $order->id,
                'receipt_number' => 'GRN-'.strtoupper(Str::random(6)),
                'received_date' => $date,
                'received_by_user_id' => self::member($tenant)->id,
                'inspection_status' => 'passed',
            ]);

            foreach ($quantities as $lineNumber => $quantity) {
                $orderLine = PurchaseOrderLine::query()->where('purchase_order_id', $order->id)->where('line_number', $lineNumber)->firstOrFail();
                $spec = is_array($quantity) ? $quantity : ['received' => $quantity, 'accepted' => $quantity, 'rejected' => 0];

                PurchaseReceiptLine::create([
                    'id' => (string) Str::uuid7(),
                    'tenant_id' => $tenant->id,
                    'purchase_receipt_id' => $receipt->id,
                    'purchase_order_line_id' => $orderLine->id,
                    'quantity_received' => $spec['received'],
                    'quantity_accepted' => $spec['accepted'] ?? $spec['received'],
                    'quantity_rejected' => $spec['rejected'] ?? 0,
                    'quantity_released' => 0,
                    'quantity_returned' => 0,
                    'inspection_status' => 'not_required',
                ]);
            }

            return $receipt;
        });
    }

    /**
     * A non-conformity report of the supplier.
     *
     * @param  array<string, mixed>  $attributes
     */
    public static function nonconformity(Tenant $tenant, Supplier $supplier, string $severity, string $status, string $detectedAt, array $attributes = []): QmsNonconformity
    {
        return self::in($tenant, static fn (): QmsNonconformity => QmsNonconformity::create($attributes + [
            'tenant_id' => $tenant->id,
            'number' => 'NC-'.strtoupper(Str::random(6)),
            'title' => 'Supplier nonconformity',
            'source' => 'supplier',
            'severity' => $severity,
            'status' => $status,
            'detected_at' => $detectedAt,
            'contact_id' => $supplier->contact_id,
        ]));
    }

    /**
     * A current invoice match line of the supplier: ordered and invoiced unit price for the invoiced quantity.
     */
    public static function matchLine(Tenant $tenant, Supplier $supplier, string $orderedPrice, string $invoicedPrice, string $quantity): void
    {
        $invoice = InvoiceMatchingFixtures::invoice($tenant, $supplier, [['Goods', $quantity, $invoicedPrice]]);
        $runId = (string) Str::uuid7();

        DB::table('invoice_matching_runs')->insert([
            'id' => $runId, 'tenant_id' => $tenant->id, 'passive_invoice_id' => $invoice->id, 'supplier_id' => $supplier->id,
            'match_type' => 'three_way', 'status' => 'matched', 'trigger' => 'manual', 'reference_source' => 'po',
            'is_current' => true, 'evaluated_at' => now(), 'created_at' => now(), 'updated_at' => now(),
        ]);

        DB::table('invoice_match_lines')->insert([
            'id' => (string) Str::uuid7(), 'tenant_id' => $tenant->id, 'run_id' => $runId, 'line_number' => 1, 'status' => 'matched',
            'ordered_quantity' => $quantity, 'invoiced_quantity' => $quantity, 'ordered_unit_price' => $orderedPrice, 'invoiced_unit_price' => $invoicedPrice,
            'created_at' => now(), 'updated_at' => now(),
        ]);
    }

    /**
     * Binds a stub of the compliance dossier.
     *
     * @param  list<array{requirement_id: string, code: string, reason: 'missing'|'rejected'|'expired'}>  $issues
     */
    public static function bindCompliance(?string $completeness, array $issues = []): void
    {
        app()->instance(SupplierComplianceStatusInterface::class, new class($completeness, $issues) implements SupplierComplianceStatusInterface
        {
            /**
             * @param  list<array{requirement_id: string, code: string, reason: 'missing'|'rejected'|'expired'}>  $issues
             */
            public function __construct(private readonly ?string $completeness, private readonly array $issues) {}

            public function blockingIssues(string $tenantId, string $supplierId): array
            {
                return $this->issues;
            }

            public function completenessPercent(string $tenantId, string $supplierId): ?string
            {
                return $this->completeness;
            }
        });
    }
}
