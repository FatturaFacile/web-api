<?php

declare(strict_types=1);

use App\Contracts\Security\HostResolver;
use App\Models\Tenant;
use Database\Seeders\CertifiedMailReferenceSeeder;
use Modules\CertifiedMailNlpGateway\Application\Contracts\CertifiedMailConnector;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSession;
use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSessionFactory;
use Modules\CertifiedMailNlpGateway\Application\Dto\ConnectionTestResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchedMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\FetchResult;
use Modules\CertifiedMailNlpGateway\Application\Dto\OutboundMessage;
use Modules\CertifiedMailNlpGateway\Application\Dto\SentMessage;
use Modules\CertifiedMailNlpGateway\Application\Services\ConnectorRegistry;
use Modules\CertifiedMailNlpGateway\Domain\Contracts\SignatureVerifier;
use Modules\CertifiedMailNlpGateway\Domain\Enums\ProviderType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\SignatureVerification;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMailAccount;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Tests\Support\StaticHostResolver;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const CM_API = '/api/v1/certified-mail';

/**
 * Builders of the certified mail tests (Mod 306): an Italian company, a signed-in user with a role, mailboxes, PEC envelopes as the provider delivers them
 * and in-memory doubles of the IMAP session, the connector and the signature verifier. The clock stands on Monday 18 January 2027.
 */
function cmSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    app()->instance(HostResolver::class, new StaticHostResolver);
    $test->tenant = Tenant::create([
        'name' => 'Studio Rossi '.strtoupper(substr(md5((string) microtime(true)), 0, 5)), 'legal_name' => 'Studio Rossi Srl', 'country' => 'IT',
        'default_currency' => 'EUR', 'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altro Studio', 'legal_name' => 'Altro Studio Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new CertifiedMailReferenceSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cmAccountPayload(array $overrides = []): array
{
    return array_merge([
        'name' => 'PEC Aruba', 'preset' => 'aruba', 'address' => 'studio.rossi@pec.example.it', 'username' => 'studio.rossi@pec.example.it', 'password' => 'secret-pass',
        'imap_host' => 'imaps.pec.aruba.it', 'smtp_host' => 'smtps.pec.aruba.it', 'polling_interval_minutes' => 15,
    ], $overrides);
}

/**
 * A mailbox created straight in the database (the API is tested apart).
 *
 * @param  array<string, mixed>  $overrides
 */
function cmAccount(object $test, array $overrides = []): CertifiedMailAccount
{
    return CertifiedMailAccount::query()->create(array_merge([
        'tenant_id' => $test->tenant->id, 'name' => 'PEC Aruba', 'provider_type' => ProviderType::PecIt, 'preset' => 'aruba', 'jurisdiction' => 'IT',
        'address' => 'studio.rossi@pec.example.it', 'imap_host' => 'imaps.pec.aruba.it', 'imap_port' => 993, 'smtp_host' => 'smtps.pec.aruba.it', 'smtp_port' => 465,
        'username' => 'studio.rossi@pec.example.it', 'password' => 'secret-pass', 'polling_interval_minutes' => 15,
    ], $overrides));
}

/**
 * The raw source of a PEC message as the provider delivers it: the transport envelope (X-Trasporto, daticert.xml, the original message as postacert.eml,
 * smime.p7s) around the message the sender wrote.
 *
 * @param  array<string, mixed>  $options  subject, body, from, to, id, date, attachments (name => [mime, content])
 */
function cmPecEnvelope(array $options = []): string
{
    $subject = $options['subject'] ?? 'Notifica cartella di pagamento';
    $body = $options['body'] ?? "Si notifica la cartella di pagamento n. 097 2026 0012345678 per l'importo di EUR 12.450,00.\nIl pagamento va effettuato entro 60 giorni dalla notifica. P.IVA 01234567897.";
    $from = $options['from'] ?? 'protocollo@pec.agenziariscossione.gov.it';
    $to = $options['to'] ?? 'studio.rossi@pec.example.it';
    $id = $options['id'] ?? 'opec292.20270115101500.0001.01.1.1@pec.aruba.it';
    $date = $options['date'] ?? '15/01/2027';
    $time = $options['time'] ?? '10:15:00';
    $attachments = '';

    foreach ($options['attachments'] ?? [] as $name => [$mime, $content]) {
        $attachments .= "--inner\r\nContent-Type: {$mime}; name=\"{$name}\"\r\nContent-Disposition: attachment; filename=\"{$name}\"\r\nContent-Transfer-Encoding: base64\r\n\r\n".chunk_split(base64_encode($content))."\r\n";
    }

    $inner = "From: {$from}\r\nTo: {$to}\r\nSubject: {$subject}\r\nDate: Fri, 15 Jan 2027 10:14:00 +0100\r\nMessage-ID: <inner-{$id}>\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"inner\"\r\n\r\n"
        ."--inner\r\nContent-Type: text/plain; charset=utf-8\r\n\r\n{$body}\r\n{$attachments}--inner--\r\n";

    $daticert = '<?xml version="1.0" encoding="UTF-8"?><postacert tipo="posta-certificata" errore="nessuno"><intestazione><mittente>'.$from.'</mittente>'
        .'<destinatari tipo="certificato">'.$to.'</destinatari><risposte>'.$from.'</risposte><oggetto>'.$subject.'</oggetto></intestazione>'
        .'<dati><gestore-emittente>Aruba PEC S.p.A.</gestore-emittente><data zona="+0100"><giorno>'.$date.'</giorno><ora>'.$time.'</ora></data>'
        .'<identificativo>'.$id.'</identificativo><msgid>&lt;inner-'.$id.'&gt;</msgid></dati></postacert>';

    return "From: posta-certificata@pec.aruba.it\r\nTo: {$to}\r\nSubject: POSTA CERTIFICATA: {$subject}\r\nDate: Fri, 15 Jan 2027 10:15:00 +0100\r\nMessage-ID: <{$id}>\r\n"
        ."X-Trasporto: posta-certificata\r\nX-Riferimento-Message-ID: <inner-{$id}>\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"outer\"\r\n\r\n"
        ."--outer\r\nContent-Type: text/plain; charset=utf-8\r\n\r\nMessaggio di posta certificata\r\n"
        ."--outer\r\nContent-Type: application/xml; name=\"daticert.xml\"\r\nContent-Disposition: attachment; filename=\"daticert.xml\"\r\nContent-Transfer-Encoding: base64\r\n\r\n".chunk_split(base64_encode($daticert))."\r\n"
        ."--outer\r\nContent-Type: message/rfc822; name=\"postacert.eml\"\r\nContent-Disposition: attachment; filename=\"postacert.eml\"\r\nContent-Transfer-Encoding: base64\r\n\r\n".chunk_split(base64_encode($inner))."\r\n"
        ."--outer\r\nContent-Type: application/x-pkcs7-signature; name=\"smime.p7s\"\r\nContent-Disposition: attachment; filename=\"smime.p7s\"\r\nContent-Transfer-Encoding: base64\r\n\r\n".chunk_split(base64_encode('p7s-bytes'))."\r\n"
        ."--outer--\r\n";
}

/**
 * A PEC receipt (accettazione, avvenuta-consegna, ...) of a message we sent.
 */
function cmPecReceipt(string $type, string $referencesMessageId, string $receiptId = 'rcpt-1@pec.aruba.it'): string
{
    $daticert = '<?xml version="1.0" encoding="UTF-8"?><postacert tipo="'.$type.'" errore="nessuno"><intestazione><mittente>posta-certificata@pec.aruba.it</mittente>'
        .'<destinatari tipo="certificato">studio.rossi@pec.example.it</destinatari><oggetto>Ricevuta</oggetto></intestazione>'
        .'<dati><gestore-emittente>Aruba PEC S.p.A.</gestore-emittente><data zona="+0100"><giorno>18/01/2027</giorno><ora>09:30:00</ora></data>'
        .'<identificativo>opec-rcpt-'.$type.'</identificativo><msgid>&lt;'.$referencesMessageId.'&gt;</msgid><ricevuta tipo="completa"/></dati></postacert>';

    return "From: posta-certificata@pec.aruba.it\r\nTo: studio.rossi@pec.example.it\r\nSubject: ACCETTAZIONE: Risposta\r\nDate: Mon, 18 Jan 2027 09:30:00 +0100\r\nMessage-ID: <{$receiptId}>\r\n"
        ."X-Ricevuta: {$type}\r\nX-Riferimento-Message-ID: <{$referencesMessageId}>\r\nMIME-Version: 1.0\r\nContent-Type: multipart/mixed; boundary=\"r\"\r\n\r\n"
        ."--r\r\nContent-Type: text/plain\r\n\r\nRicevuta\r\n"
        ."--r\r\nContent-Type: application/xml; name=\"daticert.xml\"\r\nContent-Disposition: attachment; filename=\"daticert.xml\"\r\nContent-Transfer-Encoding: base64\r\n\r\n".chunk_split(base64_encode($daticert))."\r\n--r--\r\n";
}

/**
 * In-memory IMAP session: the messages by UID.
 */
final class CmFakeImapSession implements ImapSession
{
    /**
     * @param  array<int, string>  $messages
     */
    public function __construct(private array $messages, private int $validity = 1) {}

    public function uidValidity(): ?int
    {
        return $this->validity;
    }

    public function uidsAfter(int $uid): array
    {
        $uids = array_values(array_filter(array_keys($this->messages), static fn (int $found): bool => $found > $uid));
        sort($uids);

        return $uids;
    }

    public function fetch(int $uid): string
    {
        return $this->messages[$uid];
    }

    public function close(): void {}
}

final class CmFakeImapFactory implements ImapSessionFactory
{
    /**
     * @param  array<int, string>  $messages
     */
    public function __construct(public array $messages = [], public int $validity = 1) {}

    public function open(CertifiedMailAccount $account): ImapSession
    {
        return new CmFakeImapSession($this->messages, $this->validity);
    }
}

/**
 * Connector double: serves the given messages, records what was sent.
 */
final class CmFakeConnector implements CertifiedMailConnector
{
    /** @var list<OutboundMessage> */
    public array $sent = [];

    /**
     * @param  list<FetchedMessage>  $messages
     */
    public function __construct(public array $messages = [], public bool $failTest = false) {}

    public function fetch(CertifiedMailAccount $account): FetchResult
    {
        return new FetchResult($this->messages, count($this->messages), 1, 'wm-1');
    }

    public function send(CertifiedMailAccount $account, OutboundMessage $message): SentMessage
    {
        $this->sent[] = $message;

        return new SentMessage($message->messageId, "Message-ID: <{$message->messageId}>\r\nFrom: {$message->from}\r\nSubject: {$message->subject}\r\n\r\n{$message->body}", 'ref-'.count($this->sent));
    }

    public function test(CertifiedMailAccount $account): ConnectionTestResult
    {
        if ($this->failTest) {
            throw CertifiedMailException::invalid('connection_refused');
        }

        return new ConnectionTestResult(true, 'connection_ok', ['mode' => 'fake']);
    }
}

final class CmFakeRegistry extends ConnectorRegistry
{
    public function __construct(private readonly CertifiedMailConnector $connector) {}

    public function for(ProviderType $type): CertifiedMailConnector
    {
        return $this->connector;
    }
}

function cmFakeConnector(object $test, array $messages = []): CmFakeConnector
{
    $connector = new CmFakeConnector($messages);
    app()->instance(ConnectorRegistry::class, new CmFakeRegistry($connector));

    return $connector;
}

/**
 * Every signature verifies as the given status; the S/MIME of the test envelopes is not a real signature.
 */
function cmFakeVerifier(SignatureStatus $status = SignatureStatus::Valid): void
{
    app()->instance(SignatureVerifier::class, new class($status) implements SignatureVerifier
    {
        public function __construct(private readonly SignatureStatus $status) {}

        public function verifyMessage(string $rawMessage, ?DateTimeImmutable $at = null): SignatureVerification
        {
            return new SignatureVerification($this->status, 'CN=Aruba PEC S.p.A.,O=Aruba', 'CN=Aruba PEC CA', 'ABCDEF', '2025-01-01T00:00:00+00:00', '2030-01-01T00:00:00+00:00', now()->toIso8601String());
        }
    });
}

/**
 * Ingests a PEC envelope through the API (account sync) and returns the message id of the first message.
 */
function cmIngest(object $test, CertifiedMailAccount $account, string $raw): string
{
    cmFakeConnector($test, [new FetchedMessage($raw, 1)]);
    $test->postJson(CM_API.'/accounts/'.$account->id.'/sync')->assertOk();

    return (string) CertifiedMessage::query()->orderByDesc('id')->firstOrFail()->id;
}
