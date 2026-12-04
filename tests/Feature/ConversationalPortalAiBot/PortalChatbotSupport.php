<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Product;
use App\Models\SalesOrder;
use App\Models\Tenant;
use App\Services\Portal\PortalTokenService;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\AppointmentLookupSeeder;
use Database\Seeders\PortalChatbotReferenceSeeder;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Storage;
use Modules\ConversationalPortalAiBot\Application\Contracts\AiChatCompletionGatewayInterface;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionRequest;
use Modules\ConversationalPortalAiBot\Application\Dto\ChatCompletionResult;
use Modules\ConversationalPortalAiBot\Domain\Contracts\SentimentScorer;
use Modules\ConversationalPortalAiBot\Models\ChatbotChannelConfig;
use Modules\Inventory\Models\StockItem;
use Modules\Inventory\Models\StockQuant;
use Modules\Inventory\Models\WarehouseBin;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierPortal\Services\SupplierPortalAccessService;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const PCB_PORTAL = '/api/v1/portal/chatbot';
const PCB_SUPPLIER = '/api/v1/supplier-self-service/chatbot';
const PCB_PUBLIC = '/api/v1/chatbot/public';
const PCB_ADMIN = '/api/v1/portal-chatbot';

/**
 * Builders of the portal chatbot tests (Mod 307): a Swiss company with two customers, a staff user of the customer care, portal sessions, orders, invoices,
 * catalogue items with stock, and a scripted language model. The clock stands on Monday 18 January 2027 (appointment slots are computed from it).
 */
function pcbSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    Storage::fake('local');
    Cache::flush();

    $test->tenant = Tenant::create(['name' => 'Solar Installers Sagl', 'legal_name' => 'Solar Installers Sagl', 'country' => 'CH', 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Other Company', 'legal_name' => 'Other Company', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new PortalChatbotReferenceSeeder)->run();
    (new AppointmentLookupSeeder)->run();
    pcbSentiment(0.2);
    app(TenantContext::class)->setTenant($test->tenant);

    $test->alice = pcbContact($test->tenant, 'Villa Paradiso');
    $test->bob = pcbContact($test->tenant, 'Casa Rossa');
    $test->staff = treasuryActor($test, $role);
}

function pcbContact(Tenant $tenant, string $name): Contact
{
    return app(TenantContext::class)->runWithTenant($tenant, static fn (): Contact => Contact::create([
        'tenant_id' => $tenant->id, 'company_name' => $name, 'country' => 'CH', 'email' => strtolower(str_replace(' ', '.', $name)).'@example.ch',
    ]));
}

/**
 * Switches the test client to the signed-in customer: a portal session bearer, no staff user.
 */
function pcbAsCustomer(object $test, Contact $contact): object
{
    $tenant = Tenant::withoutGlobalScopes()->findOrFail($contact->tenant_id);
    app(TenantContext::class)->setTenant($tenant);
    $token = app(PortalTokenService::class)->createToken($contact, PortalTokenService::SESSION_TOKEN_TYPE, expiresAt: now()->addHours(8))['token'];
    $test->flushHeaders();

    return $test->withHeader('Authorization', 'Bearer '.$token);
}

/**
 * @param  array<string, mixed>  $attributes
 */
function pcbSupplier(Tenant $tenant, array $attributes = []): Supplier
{
    return app(TenantContext::class)->runWithTenant($tenant, static fn (): Supplier => Supplier::factory()->approved()->create(['tenant_id' => $tenant->id, ...$attributes]));
}

function pcbAsSupplier(object $test, Supplier $supplier): object
{
    $tenant = Tenant::withoutGlobalScopes()->findOrFail($supplier->tenant_id);
    app(TenantContext::class)->setTenant($tenant);
    $token = app(PortalTokenService::class)->createToken(Contact::query()->findOrFail($supplier->contact_id), SupplierPortalAccessService::TokenType, $supplier, now()->addDays(3))['token'];
    $test->flushHeaders();

    return $test->withHeader('X-Supplier-Token', $token);
}

function pcbAsStaff(object $test, ?Tenant $tenant = null): object
{
    $test->flushHeaders();
    treasuryActAs($test, $test->staff, $tenant ?? $test->tenant);

    return $test;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function pcbOrder(Tenant $tenant, Contact $contact, string $number, array $overrides = []): SalesOrder
{
    return app(TenantContext::class)->runWithTenant($tenant, static function () use ($tenant, $contact, $number, $overrides): SalesOrder {
        $order = SalesOrder::create(array_merge([
            'tenant_id' => $tenant->id, 'contact_id' => $contact->id, 'order_number' => $number, 'date' => '2027-01-10', 'currency' => 'CHF',
            'total_net' => 1000, 'total_tax' => 81, 'total_gross' => 1081, 'status' => 'confirmed', 'confirmed_delivery_date' => '2027-01-25',
        ], $overrides));
        $order->items()->create(['tenant_id' => $tenant->id, 'description' => 'Inverter 5kW', 'quantity' => 2, 'unit_price' => 500, 'tax_rate' => 8.1, 'line_total' => 1000]);

        return $order;
    });
}

/**
 * @param  array<string, mixed>  $overrides
 */
function pcbInvoice(Tenant $tenant, Contact $contact, string $number, array $overrides = []): Invoice
{
    return app(TenantContext::class)->runWithTenant($tenant, static fn (): Invoice => Invoice::create(array_merge([
        'tenant_id' => $tenant->id, 'contact_id' => $contact->id, 'invoice_type' => 'standard', 'invoice_number' => $number, 'date' => '2027-01-02', 'due_date' => '2027-02-01',
        'currency' => 'CHF', 'total_net' => 800, 'total_tax' => 64.8, 'total_gross' => 864.8, 'payment_status' => 'unpaid', 'status' => 'issued', 'jurisdiction' => 'CH',
    ], $overrides)));
}

/**
 * A catalogue item with its stock on hand.
 */
function pcbProduct(Tenant $tenant, string $sku, string $name, float $price, float $onHand): Product
{
    return app(TenantContext::class)->runWithTenant($tenant, static function () use ($tenant, $sku, $name, $price, $onHand): Product {
        $product = Product::create(['tenant_id' => $tenant->id, 'sku' => $sku, 'name' => $name, 'sale_price' => $price, 'tax_rate' => 8.1, 'track_inventory' => true]);
        $item = StockItem::factory()->create(['tenant_id' => $tenant->id, 'product_id' => $product->id, 'sku' => $sku]);
        StockQuant::factory()->create(['tenant_id' => $tenant->id, 'stock_item_id' => $item->id, 'warehouse_bin_id' => WarehouseBin::factory()->create(['tenant_id' => $tenant->id])->id, 'quantity_on_hand' => (string) $onHand, 'quantity_reserved' => '0']);

        return $product;
    });
}

/**
 * Replaces the language model by a script: each call returns the next result; the requests it received are kept for assertions.
 *
 * @param  list<ChatCompletionResult>  $results
 */
function pcbScriptModel(array $results): object
{
    $gateway = new class($results) implements AiChatCompletionGatewayInterface
    {
        /** @var list<ChatCompletionRequest> */
        public array $requests = [];

        /** @param list<ChatCompletionResult> $results */
        public function __construct(private array $results) {}

        public function complete(ChatCompletionRequest $request): ChatCompletionResult
        {
            $this->requests[] = $request;

            return array_shift($this->results) ?? new ChatCompletionResult('No script left.');
        }
    };

    app()->instance(AiChatCompletionGatewayInterface::class, $gateway);

    return $gateway;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function pcbChannel(Tenant $tenant, array $overrides = []): ChatbotChannelConfig
{
    return app(TenantContext::class)->runWithTenant($tenant, static fn (): ChatbotChannelConfig => ChatbotChannelConfig::query()->create(array_merge([
        'tenant_id' => $tenant->id, 'name' => 'Portal', 'channel' => 'portal', 'public_key' => 'pk_'.bin2hex(random_bytes(8)), 'is_enabled' => true,
        'enabled_locales' => ['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'], 'default_locale' => 'en', 'webhook_secret' => 'whsec-0123456789abcdef',
    ], $overrides)));
}

/**
 * Starts a session through the API and returns its id (and the token of a guest).
 *
 * @return array{id: string, token: string|null}
 */
function pcbStart(object $client, string $base, ?string $locale = null): array
{
    $response = $client->postJson($base.'/sessions', $locale === null ? [] : ['locale' => $locale])->assertCreated();

    return ['id' => (string) $response->json('data.session.id'), 'token' => $response->json('data.access_token')];
}

/**
 * Sends a message and returns the assistant-side messages of the answer.
 *
 * @return array<string, mixed>
 */
function pcbSay(object $client, string $base, string $sessionId, string $text, ?string $token = null): array
{
    $request = $token === null ? $client : $client->withHeader('X-Chat-Session-Token', $token);

    return $request->postJson($base.'/sessions/'.$sessionId.'/messages', ['message' => $text])->assertOk()->json('data');
}

/**
 * Fixes the sentiment the Mod 301 analyzer would report, so that the tests of the other rules do not depend on its word lists.
 */
function pcbSentiment(float $score): void
{
    app()->instance(SentimentScorer::class, new class($score) implements SentimentScorer
    {
        public function __construct(private readonly float $score) {}

        public function score(string $text, string $locale): float
        {
            return $this->score;
        }
    });
}
