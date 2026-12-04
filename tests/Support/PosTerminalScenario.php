<?php

declare(strict_types=1);

namespace Tests\Support;

use App\Models\Contact;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Models\Warehouse;
use App\Services\Inventory\StockService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;

/**
 * Fixtures of the POS terminal tests (Mod 085): a tenant with a fiscal calendar, a cashier, a warehouse with stocked products and the terminal
 * and order payloads of the API.
 *
 * @property Tenant $tenant
 * @property User $cashier
 * @property Warehouse $warehouse
 * @property Product $widget
 * @property Product $service
 */
trait PosTerminalScenario
{
    protected function posBoot(string $country = 'IT', string $currency = 'EUR', string $role = 'owner'): void
    {
        $this->travelTo('2027-06-15 10:00:00');

        $this->tenant = Tenant::create([
            'name' => 'POS Shop '.Str::random(4),
            'legal_name' => 'POS Shop Srl',
            'vat_number' => '00811720580',
            'fiscal_code' => '00811720580',
            'country' => $country,
            'default_currency' => $currency,
        ]);
        fiscalCalendar($this->tenant, 2027);

        $this->cashier = $this->posUser($role);
        $this->posAct($this->cashier);

        $this->warehouse = Warehouse::create(['tenant_id' => $this->tenant->id, 'code' => 'SHOP', 'name' => 'Shop floor', 'is_primary' => true]);
        $this->widget = $this->posProduct('WID-1', '10.00', '22.00', true);
        $this->service = $this->posProduct('SRV-1', '50.00', '22.00', false);
        $this->postJson('/api/v1/inventory/stock-adjustments', ['product_id' => $this->widget->id, 'quantity' => 20])->assertCreated();
    }

    protected function posUser(string $role): User
    {
        $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@pos-terminal.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
        $user->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

        return $user;
    }

    protected function posAct(User $user): void
    {
        app(TenantContext::class)->setTenant($this->tenant);
        Sanctum::actingAs($user);
        $this->withHeaders(['X-Tenant-Id' => (string) $this->tenant->id]);
    }

    protected function posProduct(string $sku, string $price, string $rate, bool $tracked): Product
    {
        return Product::create([
            'tenant_id' => $this->tenant->id, 'sku' => $sku, 'name' => 'Product '.$sku, 'barcode' => '800'.random_int(1000000, 9999999),
            'cost_price' => '5.00', 'sale_price' => $price, 'tax_rate' => $rate, 'track_inventory' => $tracked,
        ]);
    }

    /**
     * @param  array<string, mixed>  $overrides
     * @return array<string, mixed>
     */
    protected function posTerminal(array $overrides = []): array
    {
        return $this->postJson('/api/v1/pos-terminal/terminals', $overrides + [
            'terminal_code' => 'T-'.Str::upper(Str::random(5)),
            'name' => 'Front counter',
            'warehouse_id' => (string) $this->warehouse->id,
            'jurisdiction' => $this->tenant->country === 'CH' ? 'CH' : 'IT',
            'allow_offline_mode' => true,
        ])->assertCreated()->json('data');
    }

    protected function posOpenSession(string $terminalId, string $float = '100.00'): string
    {
        return $this->postJson('/api/v1/pos-terminal/sessions', ['pos_terminal_id' => $terminalId, 'opening_cash_float' => $float])->assertCreated()->json('data.id');
    }

    protected function posCustomer(string $name = 'Rossi Srl', array $overrides = []): Contact
    {
        return Contact::create($overrides + [
            'type' => 'customer', 'country' => 'IT', 'company_name' => $name, 'vat_number' => '01234567890', 'fiscal_code' => '01234567890', 'sdi_code' => '0000000',
        ]);
    }

    /**
     * @param  list<array<string, mixed>>  $lines
     * @param  list<array<string, mixed>>  $payments
     * @param  array<string, mixed>  $extra
     * @return array<string, mixed>
     */
    protected function posOrder(string $sessionId, array $lines, array $payments, array $extra = []): array
    {
        return $extra + [
            'client_offline_uuid' => (string) Str::uuid(),
            'pos_session_id' => $sessionId,
            'document_type' => 'receipt',
            'issued_at' => now()->toIso8601String(),
            'lines' => $lines,
            'payments' => $payments,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    protected function posLine(Product $product, string $quantity = '1', array $extra = []): array
    {
        return $extra + ['product_id' => (string) $product->id, 'quantity' => $quantity];
    }

    protected function posStock(Product $product): float
    {
        return app(StockService::class)->quantityOf((string) $product->id);
    }
}
