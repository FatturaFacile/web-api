<?php

declare(strict_types=1);

namespace Tests\Support;

use App\Models\Contact;
use App\Models\ContactAddress;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Portal\PortalTokenService;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Str;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\PurchaseReceipt;
use Modules\Procurement\Models\PurchaseReceiptLine;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;

/**
 * Companies, suppliers, goods receipts and agreements of the self-billing tests.
 */
final class SelfBillingFixtures
{
    public const string ItalianCompanyVat = '12345678903';

    public const string ItalianSupplierVat = '00743110157';

    public const string SwissSupplierUid = 'CHE-116.281.710';

    /**
     * @param  array<string, mixed>  $attributes
     */
    public static function tenant(string $country = 'IT', array $attributes = []): Tenant
    {
        $swiss = $country === 'CH';

        return Tenant::create([
            'name' => 'Officine Rossi',
            'legal_name' => $swiss ? 'Rossi Werkstatt AG' : 'Officine Rossi Srl',
            'country' => $country,
            'default_currency' => $swiss ? 'CHF' : 'EUR',
            'vat_number' => $swiss ? null : self::ItalianCompanyVat,
            'fiscal_code' => $swiss ? null : self::ItalianCompanyVat,
            'uid_number' => $swiss ? 'CHE-109.322.551' : null,
            'pec_email' => 'rossi@pec.example.it',
            'settings' => ['street' => 'Via Roma 1', 'postal_code' => $swiss ? '6900' : '20100', 'city' => $swiss ? 'Lugano' : 'Milano', 'province' => $swiss ? null : 'MI'],
            ...$attributes,
        ]);
    }

    public static function member(Tenant $tenant, string $role): User
    {
        $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@example.it', 'password' => Str::password(20), 'locale' => 'it']);
        $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role, 'permissions' => null]);

        return $user;
    }

    /**
     * A supplier with its contact (name, tax ids, language, bank details) and its billing address.
     *
     * @param  array<string, mixed>  $contact
     */
    public static function supplier(Tenant $tenant, string $country = 'IT', array $contact = []): Supplier
    {
        return app(TenantContext::class)->runWithTenant($tenant, static function () use ($tenant, $country, $contact): Supplier {
            $swiss = $country === 'CH';
            $supplier = Supplier::factory()->approved()->create([
                'tenant_id' => $tenant->id,
                'company_name' => $swiss ? 'Meier Metallbau GmbH' : 'Fornitore Bianchi Srl',
                'vat_number' => $swiss ? self::SwissSupplierUid.' MWST' : self::ItalianSupplierVat,
                'fiscal_code' => $swiss ? null : self::ItalianSupplierVat,
            ]);

            Contact::query()->whereKey($supplier->contact_id)->update([
                'country' => $country,
                'company_name' => $supplier->company_name,
                'vat_number' => $swiss ? null : self::ItalianSupplierVat,
                'uid_number' => $swiss ? self::SwissSupplierUid : null,
                'document_language' => $swiss ? 'de' : 'it',
                'email' => 'fornitore'.Str::random(5).'@example.test',
                ...$contact,
            ]);
            ContactAddress::query()->create([
                'tenant_id' => $tenant->id,
                'contact_id' => $supplier->contact_id,
                'type' => 'billing',
                'street' => $swiss ? 'Industriestrasse 5' : 'Via Torino 10',
                'postal_code' => $swiss ? '8005' : '10121',
                'city' => $swiss ? 'Zürich' : 'Torino',
                'state_canton' => $swiss ? 'ZH' : 'TO',
                'country' => $country,
            ]);

            return $supplier->refresh();
        });
    }

    /**
     * The personal portal token of the supplier (what its invitation mail carries).
     */
    public static function portalToken(Tenant $tenant, Supplier $supplier): string
    {
        return app(TenantContext::class)->runWithTenant($tenant, static function () use ($supplier): string {
            $contact = Contact::query()->findOrFail($supplier->contact_id);

            return app(PortalTokenService::class)->createToken($contact, 'supplier_portal', $supplier, CarbonImmutable::now()->addDays(30))['token'];
        });
    }

    /**
     * An approved goods receipt of the supplier with one order line and one receipt line per spec.
     *
     * @param  list<array{qty: string, price: string, rate?: string, description?: string, returned?: string}>  $lines
     * @param  array<string, mixed>  $receipt
     * @return array{receipt: PurchaseReceipt, lines: list<PurchaseReceiptLine>}
     */
    public static function receipt(Tenant $tenant, Supplier $supplier, array $lines, string $date = '2028-03-10', string $currency = 'EUR', array $receipt = []): array
    {
        return app(TenantContext::class)->runWithTenant($tenant, static function () use ($tenant, $supplier, $lines, $date, $currency, $receipt): array {
            $order = PurchaseOrder::factory()->create(['tenant_id' => $tenant->id, 'supplier_id' => $supplier->id, 'status' => 'received', 'currency' => $currency, 'date' => $date]);
            $header = PurchaseReceipt::factory()->create([
                'tenant_id' => $tenant->id,
                'purchase_order_id' => $order->id,
                'received_date' => $date,
                'received_by_user_id' => User::query()->value('id'),
                'inspection_required' => false,
                'inspection_status' => null,
                ...$receipt,
            ]);
            $created = [];

            foreach ($lines as $index => $spec) {
                $orderLine = PurchaseOrderLine::factory()->create([
                    'tenant_id' => $tenant->id,
                    'purchase_order_id' => $order->id,
                    'line_number' => $index + 1,
                    'description' => $spec['description'] ?? 'Steel profile '.($index + 1),
                    'quantity_ordered' => $spec['qty'],
                    'unit_price' => $spec['price'],
                    'tax_rate' => $spec['rate'] ?? '22.00',
                    'uom' => 'PCS',
                ]);
                $created[] = PurchaseReceiptLine::factory()->create([
                    'tenant_id' => $tenant->id,
                    'purchase_receipt_id' => $header->id,
                    'purchase_order_line_id' => $orderLine->id,
                    'quantity_received' => $spec['qty'],
                    'quantity_accepted' => $spec['qty'],
                    'quantity_rejected' => '0',
                    'quantity_released' => '0',
                    'quantity_returned' => $spec['returned'] ?? '0',
                ]);
            }

            return ['receipt' => $header, 'lines' => $created];
        });
    }

    /**
     * An active, accepted agreement of the supplier, ready to bill.
     *
     * @param  array<string, mixed>  $attributes
     */
    public static function agreement(Tenant $tenant, Supplier $supplier, string $regime = 'IT', array $attributes = []): SelfBillingAgreement
    {
        return app(TenantContext::class)->runWithTenant($tenant, static fn (): SelfBillingAgreement => SelfBillingAgreement::query()->create([
            'tenant_id' => $tenant->id,
            'supplier_id' => $supplier->id,
            'agreement_number' => 'SBA-'.Str::upper(Str::random(6)),
            'status' => 'ACTIVE',
            'fiscal_regime' => $regime,
            'document_type' => $regime === 'IT' ? 'TD01' : null,
            'source_type' => 'RECEIPTS',
            'frequency' => 'MONTHLY',
            'effective_from' => '2028-01-01',
            'effective_to' => null,
            'series_prefix' => 'AF',
            'series_next_number' => 1,
            'series_yearly_reset' => true,
            'series_padding' => 4,
            'currency' => $regime === 'CH' ? 'CHF' : 'EUR',
            'payment_terms_days' => 30,
            'acceptance_signed_on' => '2027-12-15',
            'acceptance_reference' => 'SIGNED-2027-12-15',
            'acceptance_source' => 'MANUAL',
            'next_run_on' => '2028-04-01',
            ...$attributes,
        ]));
    }
}
