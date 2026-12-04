<?php

declare(strict_types=1);

use App\Models\Invoice;
use App\Services\ItalianSdi\FatturaPaBuilderService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\PublicAdministration\Models\NsoOrder;
use Modules\PublicAdministration\Models\NsoOrderEvent;
use Modules\SDI\Services\FatturaPaSchemaValidator;

require_once __DIR__.'/PublicAdministrationSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    paxSetUp($this);
    $this->asl = paxHealthcareSetUp();
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An order of the healthcare entity, received, matched and with its sales order, carrying the CIG, the CUP and the commessa.
 *
 * @param  array<string, mixed>  $options
 */
function paxReceivedOrder(array $options = []): NsoOrder
{
    return paxIngest(paxOrderXml(array_merge([
        'cig' => PAX_CIG, 'cup' => PAX_CUP, 'commessa' => 'COM-2027',
        'lines' => [
            ['id' => '1', 'qty' => '10', 'price' => '25.00', 'sku' => 'SKU-A'],
            ['id' => '2', 'qty' => '5', 'price' => '10.00', 'sku' => 'SKU-B'],
        ],
    ], $options)));
}

function paxRespond(object $test, NsoOrder $order, array $payload): TestResponse
{
    return $test->postJson(PAX_API."/nso/orders/{$order->id}/respond", $payload);
}

/**
 * @return array<string, mixed> the payload an answer needs to be accepted by the request
 */
function paxAnswer(string $action): array
{
    return match ($action) {
        'reject', 'cancel' => ['action' => $action, 'note' => 'Reason of the answer'],
        'change' => ['action' => 'change', 'lines' => [['line_id' => '1', 'quantity' => 8, 'unit_price' => 24.5]]],
        default => ['action' => $action],
    };
}

dataset('nso transitions', function (): array {
    $allowed = ['accept' => ['received', 'modified'], 'reject' => ['received', 'modified'], 'change' => ['received', 'modified', 'accepted'], 'cancel' => ['received', 'modified', 'accepted']];
    $rows = [];

    foreach ($allowed as $action => $from) {
        foreach (['received', 'accepted', 'rejected', 'modified', 'cancelled', 'invoiced'] as $status) {
            $rows["{$action} from {$status}"] = [$status, $action, in_array($status, $from, true)];
        }
    }

    return $rows;
});

// ------------------------------------------------------------ The answers of the supplier

it('accepts an order: the answer is built, sent and kept on the order, and the sales order enters the sales cycle', function (): void {
    $order = paxReceivedOrder();

    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'accept', 'note' => 'Shipping on Monday'])
        ->assertOk()
        ->assertJsonPath('message', 'Order response recorded')
        ->assertJsonPath('data.status', 'accepted')
        ->assertJsonPath('data.response_code', 'AP')
        ->assertJsonPath('data.response_note', 'Shipping on Monday');

    $stored = $order->fresh();
    $event = NsoOrderEvent::query()->where('nso_order_id', $order->id)->where('type', 'responded')->firstOrFail();

    expect($stored->responded_at)->not->toBeNull()
        ->and($stored->response_xml)->toContain('<cbc:OrderResponseCode>AP</cbc:OrderResponseCode>')
        ->toContain('R-ORD-9001')
        ->toContain('UFABCD')
        ->toContain('00811720580')
        ->and($event->from_status)->toBe('received')
        ->and($event->to_status)->toBe('accepted')
        ->and($event->payload['action'])->toBe('accept')
        ->and($event->payload['reference'])->toStartWith('local-')
        ->and(DB::table('sales_orders')->where('id', $order->sales_order_id)->value('status'))->not->toBe('draft');
});

it('rejects an order with a reason and cancels its sales order', function (): void {
    $order = paxReceivedOrder();

    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'reject'])->assertUnprocessable()->assertJsonValidationErrors('note');

    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'reject', 'note' => 'Out of stock'])
        ->assertOk()
        ->assertJsonPath('data.status', 'rejected')
        ->assertJsonPath('data.response_code', 'RE');

    expect($order->fresh()->response_xml)->toContain('<cbc:OrderResponseCode>RE</cbc:OrderResponseCode>')->toContain('Out of stock')
        ->and(DB::table('sales_orders')->where('id', $order->sales_order_id)->value('status'))->toBe('cancelled');
});

it('accepts an order with changes to the quantities and prices, and recalculates the order', function (): void {
    $order = paxReceivedOrder(['lines' => [['id' => '1', 'qty' => '10', 'price' => '25.00', 'sku' => 'SKU-A']]]);

    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'change', 'lines' => [['line_id' => '1', 'quantity' => 8, 'unit_price' => 24.5]]])
        ->assertOk()
        ->assertJsonPath('data.status', 'modified')
        ->assertJsonPath('data.response_code', 'CA')
        ->assertJsonPath('data.lines.0.quantity', '8.0000')
        ->assertJsonPath('data.lines.0.unit_price', '24.5000')
        ->assertJsonPath('data.lines.0.line_total', '196.00')
        ->assertJsonPath('data.total_net', '196.00')
        ->assertJsonPath('data.total_gross', '239.12');

    expect($order->fresh()->response_xml)->toContain('<cbc:OrderResponseCode>CA</cbc:OrderResponseCode>')->toContain('<cbc:Quantity unitCode="C62">8</cbc:Quantity>');

    // A modified order can still be accepted.
    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'accept'])->assertOk()->assertJsonPath('data.status', 'accepted');
});

it('refuses a change without lines or with a line the order does not have', function (): void {
    $order = paxReceivedOrder();

    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'change'])->assertUnprocessable()->assertJsonValidationErrors('lines');

    $response = $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'change', 'lines' => [['line_id' => '99', 'quantity' => 1, 'unit_price' => 1]]])
        ->assertUnprocessable()
        ->assertJsonValidationErrors('nso');

    expect($response->json('errors.nso.0'))->toBe('The line 99 is not in the order.')
        ->and($order->fresh()->status)->toBe('received')
        ->and((float) $order->fresh()->lines[0]->quantity)->toBe(10.0);
});

it('cancels an accepted order with a note, as an order cancellation', function (): void {
    $order = paxReceivedOrder();
    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'accept'])->assertOk();

    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'cancel'])->assertUnprocessable()->assertJsonValidationErrors('note');
    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'cancel', 'note' => 'Entity closed the contract'])
        ->assertOk()
        ->assertJsonPath('data.status', 'cancelled')
        ->assertJsonPath('data.response_code', 'CANCEL');

    expect($order->fresh()->response_xml)->toContain('<OrderCancellation')->toContain('<cbc:CancellationNote>Entity closed the contract</cbc:CancellationNote>')
        ->and(DB::table('sales_orders')->where('id', $order->sales_order_id)->value('status'))->toBe('cancelled');
});

it('allows the answers the status of the order permits and refuses the others with a 422', function (string $from, string $action, bool $allowed): void {
    $order = paxReceivedOrder();
    NsoOrder::query()->whereKey($order->id)->update(['status' => $from]);
    $targets = ['accept' => 'accepted', 'reject' => 'rejected', 'change' => 'modified', 'cancel' => 'cancelled'];

    $response = paxRespond($this, $order, paxAnswer($action));

    if ($allowed) {
        $response->assertOk()->assertJsonPath('data.status', $targets[$action]);
    } else {
        $response->assertUnprocessable()->assertJsonValidationErrors('nso');

        expect($response->json('errors.nso.0'))->toBe("The response \"{$action}\" is not allowed for an order in the status \"{$from}\".")
            ->and($order->fresh()->status)->toBe($from)
            ->and($order->fresh()->response_xml)->toBeNull();
    }
})->with('nso transitions');

it('does not answer a document that is not an order', function (): void {
    paxReceivedOrder();
    paxIngest(paxOrderXml(['root' => 'OrderChange', 'id' => 'CHG-1', 'related' => 'ORD-9001']));
    $change = NsoOrder::query()->where('document_kind', 'order_change')->firstOrFail();

    paxRespond($this, $change, ['action' => 'accept'])->assertUnprocessable()->assertJsonValidationErrors('nso');
});

// ------------------------------------------------------------ The resolution of what could not be matched

it('resolves the customer and the products of an order the match could not decide, and creates its sales order', function (): void {
    $order = paxIngest(paxOrderXml(['buyer_endpoint' => ['0201', 'UFOTHR'], 'buyer_vat' => 'IT09999999999', 'lines' => [['id' => '1', 'sku' => 'UNKNOWN', 'qty' => '3', 'price' => '9.00']]]));
    $product = paxProduct('SKU-C');

    expect($order->match_status)->toBe('unmatched')->and($order->sales_order_id)->toBeNull();

    $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", ['contact_id' => $this->asl->id, 'lines' => ['1' => $product->id]])
        ->assertOk()
        ->assertJsonPath('message', 'Matches saved')
        ->assertJsonPath('data.contact_id', $this->asl->id)
        ->assertJsonPath('data.match_status', 'matched')
        ->assertJsonPath('data.lines.0.product_id', $product->id)
        ->assertJsonPath('data.lines.0.matched_by', 'manual');

    $fresh = $order->fresh();

    expect($fresh->sales_order_id)->not->toBeNull()
        ->and(DB::table('sales_order_items')->where('sales_order_id', $fresh->sales_order_id)->value('product_id'))->toBe($product->id)
        ->and(paxEventTypes($fresh))->toContain('resolved')->toContain('sales_order_created');
});

it('links the lines to products after the sales order exists', function (): void {
    $order = paxIngest(paxOrderXml(['lines' => [['id' => '1', 'sku' => 'UNKNOWN', 'qty' => '3', 'price' => '9.00']]]));
    $product = paxProduct('SKU-C');

    expect($order->match_status)->toBe('partial')->and($order->sales_order_id)->not->toBeNull();

    $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", ['lines' => ['1' => $product->id]])->assertOk()->assertJsonPath('data.match_status', 'matched');

    expect(DB::table('sales_order_items')->where('sales_order_id', $order->sales_order_id)->value('product_id'))->toBe($product->id)
        ->and(DB::table('sales_orders')->where('nso_order_id', $order->id)->count())->toBe(1);
});

it('refuses to resolve with a customer, a product or a line the company does not have', function (): void {
    $order = paxIngest(paxOrderXml(['buyer_endpoint' => ['0201', 'UFOTHR'], 'buyer_vat' => 'IT09999999999', 'lines' => [['id' => '1', 'sku' => 'UNKNOWN']]]));
    $product = paxProduct('SKU-C');

    $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", ['contact_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors('contact_id');
    $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", ['lines' => ['1' => (string) Str::uuid()]])->assertUnprocessable()->assertJsonValidationErrors('lines.1');

    $unknownLine = $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", ['lines' => ['99' => $product->id]])->assertUnprocessable()->assertJsonValidationErrors('nso');

    expect($unknownLine->json('errors.nso.0'))->toBe('The line 99 is not in the order.');
});

it('does not resolve an order that is closed', function (): void {
    $order = paxReceivedOrder();
    NsoOrder::query()->whereKey($order->id)->update(['status' => 'cancelled']);

    $response = $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", ['contact_id' => $this->asl->id])->assertUnprocessable();

    expect($response->json('errors.nso.0'))->toBe('The order ORD-9001 is closed and can no longer be changed.');
});

// ------------------------------------------------------------ The invoice of an accepted order

it('generates the invoice of an accepted order with its link, its CIG and CUP, its split payment and a file the schema accepts', function (): void {
    paxOffice(['is_healthcare' => true]);
    $order = paxReceivedOrder();
    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'accept'])->assertOk();

    $response = $this->postJson(PAX_API."/nso/orders/{$order->id}/invoice")
        ->assertCreated()
        ->assertJsonPath('message', 'PA invoice generated from the NSO order')
        ->assertJsonPath('data.order.status', 'invoiced')
        ->assertJsonPath('data.invoice.nso_order_id', $order->id)
        ->assertJsonPath('data.invoice.pa_cig', PAX_CIG)
        ->assertJsonPath('data.invoice.pa_cup', PAX_CUP)
        ->assertJsonPath('data.invoice.pa_reference_block', 'order')
        ->assertJsonPath('data.invoice.split_payment', true)
        ->assertJsonCount(2, 'data.invoice.items');

    $invoiceId = $response->json('data.invoice.id');
    $lines = $order->fresh()->lines;
    $invoice = Invoice::query()->with(['tenant', 'contact.addresses', 'items'])->findOrFail($invoiceId);

    expect($response->json('data.order.invoice_id'))->toBe($invoiceId)
        ->and($invoice->contact_id)->toBe($this->asl->id)
        ->and($invoice->sales_order_id)->toBe($order->sales_order_id)
        ->and($invoice->items->pluck('nso_order_line_id')->all())->toEqualCanonicalizing($lines->pluck('id')->all())
        ->and($invoice->items->pluck('pa_cig')->unique()->all())->toBe([PAX_CIG])
        ->and($invoice->items->pluck('pa_cup')->unique()->all())->toBe([PAX_CUP])
        ->and(paxEventTypes($order))->toContain('invoiced');

    $xml = app(FatturaPaBuilderService::class)->buildFatturaPaXml($invoice->load('declarationOfIntent'), '0000A');

    expect(app(FatturaPaSchemaValidator::class)->errors($xml))->toBe([])
        ->and($xml)->toContain('<FormatoTrasmissione>FPA12</FormatoTrasmissione>')
        ->and(substr_count($xml, '<DatiOrdineAcquisto>'))->toBe(2)
        ->and($xml)->toContain('<IdDocumento>ORD-9001</IdDocumento>')
        ->toContain('<Data>2027-03-10</Data>')
        ->toContain('<NumItem>1</NumItem>')
        ->toContain('<NumItem>2</NumItem>')
        ->toContain('<CodiceCommessaConvenzione>#COM-2027#</CodiceCommessaConvenzione>')
        ->toContain('<EsigibilitaIVA>S</EsigibilitaIVA>');
});

it('refuses to generate the invoice of an order that is not accepted', function (string $status): void {
    $order = paxReceivedOrder();
    NsoOrder::query()->whereKey($order->id)->update(['status' => $status]);

    $response = $this->postJson(PAX_API."/nso/orders/{$order->id}/invoice")->assertUnprocessable()->assertJsonValidationErrors('nso');

    expect($response->json('errors.nso.0'))->toBe('The order ORD-9001 must be accepted before the invoice is generated.')
        ->and(Invoice::query()->count())->toBe(0);
})->with(['received', 'rejected', 'modified', 'cancelled']);

it('refuses to invoice an order twice', function (): void {
    $order = paxReceivedOrder();
    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'accept'])->assertOk();
    $this->postJson(PAX_API."/nso/orders/{$order->id}/invoice")->assertCreated();

    $response = $this->postJson(PAX_API."/nso/orders/{$order->id}/invoice")->assertUnprocessable();

    expect($response->json('errors.nso.0'))->toBe('The order ORD-9001 is already invoiced.')
        ->and(Invoice::query()->count())->toBe(1);
});

it('refuses to invoice an accepted order that has no sales order yet', function (): void {
    $order = paxIngest(paxOrderXml(['buyer_endpoint' => ['0201', 'UFOTHR'], 'buyer_vat' => 'IT09999999999']));
    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'accept'])->assertOk()->assertJsonPath('data.status', 'accepted');

    $response = $this->postJson(PAX_API."/nso/orders/{$order->id}/invoice")->assertUnprocessable();

    expect($response->json('errors.nso.0'))->toBe('The order has no sales order yet: match the customer and the products.');
});

// ------------------------------------------------------------ List, filters and summary

it('lists the orders, filters them and pages the result', function (): void {
    $first = paxReceivedOrder();
    $second = paxIngest(paxOrderXml(['id' => 'ORD-9002', 'date' => '2027-03-11', 'buyer_endpoint' => ['0201', 'UFOTHR'], 'buyer_vat' => 'IT09999999999', 'buyer_name' => 'ASL Milano', 'profile' => 'urn:fdc:peppol.eu:poacc:bis:order_agreement:3', 'lines' => [['id' => '1', 'sku' => 'UNKNOWN']]]));
    $third = paxIngest(paxOrderXml(['id' => 'ORD-9003', 'date' => '2027-03-12', 'cig' => PAX_CIG_2]));
    $this->postJson(PAX_API."/nso/orders/{$third->id}/respond", ['action' => 'accept'])->assertOk();

    $ids = fn (string $query) => array_column($this->getJson(PAX_API."/nso/orders{$query}")->assertOk()->json('data'), 'order_id');

    expect($ids(''))->toBe(['ORD-9003', 'ORD-9002', 'ORD-9001'])
        ->and($ids('?status=accepted'))->toBe(['ORD-9003'])
        ->and($ids('?status=received'))->toBe(['ORD-9002', 'ORD-9001'])
        ->and($ids('?match_status=unmatched'))->toBe(['ORD-9002'])
        ->and($ids('?match_status=matched'))->toBe(['ORD-9003', 'ORD-9001'])
        ->and($ids('?cycle=complete'))->toBe(['ORD-9002'])
        ->and($ids('?document_kind=order'))->toBe(['ORD-9003', 'ORD-9002', 'ORD-9001'])
        ->and($ids('?contact_id='.$this->asl->id))->toBe(['ORD-9003', 'ORD-9001'])
        ->and($ids('?q=milano'))->toBe(['ORD-9002'])
        ->and($ids('?q='.strtolower(PAX_CIG_2)))->toBe(['ORD-9003'])
        ->and($ids('?q=ORD-900'))->toBe(['ORD-9003', 'ORD-9002', 'ORD-9001'])
        ->and($ids('?q=nothing-like-this'))->toBe([]);

    $paged = $this->getJson(PAX_API.'/nso/orders?per_page=2')->assertOk();

    expect($paged->json('data'))->toHaveCount(2)
        ->and($paged->json('meta.total'))->toBe(3)
        ->and($paged->json('meta.per_page'))->toBe(2)
        ->and($paged->json('meta.last_page'))->toBe(2)
        ->and($paged->json('data.0.lines_count'))->toBe(1)
        ->and($first->id)->not->toBe($second->id);
});

it('summarises the orders by status and what is left to do', function (): void {
    paxReceivedOrder();
    paxIngest(paxOrderXml(['id' => 'ORD-9002', 'buyer_endpoint' => ['0201', 'UFOTHR'], 'buyer_vat' => 'IT09999999999']));
    $accepted = paxIngest(paxOrderXml(['id' => 'ORD-9003']));
    $this->postJson(PAX_API."/nso/orders/{$accepted->id}/respond", ['action' => 'accept'])->assertOk();
    $rejected = paxIngest(paxOrderXml(['id' => 'ORD-9004', 'buyer_endpoint' => ['0201', 'UFOTH2'], 'buyer_vat' => 'IT09999999998']));
    $this->postJson(PAX_API."/nso/orders/{$rejected->id}/respond", ['action' => 'reject', 'note' => 'No stock'])->assertOk();

    $this->getJson(PAX_API.'/nso/summary')
        ->assertOk()
        ->assertJsonPath('data.total', 4)
        ->assertJsonPath('data.by_status.received', 2)
        ->assertJsonPath('data.by_status.accepted', 1)
        ->assertJsonPath('data.by_status.rejected', 1)
        ->assertJsonPath('data.by_status.invoiced', 0)
        ->assertJsonPath('data.unmatched', 1)
        ->assertJsonPath('data.to_invoice', 1);
});

// ------------------------------------------------------------ Tenant isolation

it('keeps the orders of a company out of reach of another', function (): void {
    $order = paxReceivedOrder();
    $other = paxTenant('Verdi Srl', '01234567897');
    paxActAs($this, paxUser($other), $other);

    $this->getJson(PAX_API."/nso/orders/{$order->id}")->assertNotFound();
    $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", [])->assertNotFound();
    $this->postJson(PAX_API."/nso/orders/{$order->id}/respond", ['action' => 'accept'])->assertNotFound();
    $this->postJson(PAX_API."/nso/orders/{$order->id}/invoice")->assertNotFound();
    $this->getJson(PAX_API.'/nso/orders')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(PAX_API.'/nso/summary')->assertOk()->assertJsonPath('data.total', 0);

    paxActAs($this, $this->user, $this->tenant);

    expect($order->fresh()->status)->toBe('received');
});

it('refuses to resolve an order with a customer or a product of another company', function (): void {
    $order = paxReceivedOrder();
    $other = paxTenant('Verdi Srl', '01234567897');
    app(TenantContext::class)->setTenant($other);
    $foreignContact = paxContact($other, ['company_name' => 'Foreign', 'vat_number' => '01234567897', 'sdi_code' => 'UFOTHR']);
    app(TenantContext::class)->setTenant($this->tenant);

    $this->postJson(PAX_API."/nso/orders/{$order->id}/resolve", ['contact_id' => $foreignContact->id])->assertUnprocessable()->assertJsonValidationErrors('contact_id');
});

it('does not read an order addressed to another company, and lets each keep its own order numbers', function (): void {
    $other = paxTenant('Verdi Srl', '01234567897');
    paxActAs($this, paxUser($other), $other);

    $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml()])->assertUnprocessable()->assertJsonValidationErrors('nso');
    $this->postJson(PAX_API.'/nso/orders/import', ['xml' => paxOrderXml(['supplier_vat' => 'IT01234567897'])])->assertCreated();

    paxActAs($this, $this->user, $this->tenant);
    $mine = paxReceivedOrder();

    expect($mine->order_id)->toBe('ORD-9001')
        ->and(NsoOrder::query()->count())->toBe(1)
        ->and(NsoOrder::withoutGlobalScopes()->where('order_id', 'ORD-9001')->count())->toBe(2);
});
