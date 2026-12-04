<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Connectors;

use Modules\CertifiedMailNlpGateway\Application\Contracts\ImapSession;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;

/**
 * Minimal IMAP4rev1 client over TLS (implicit `ssl` on 993 or STARTTLS) that reads the INBOX without marking messages as read and reports UIDVALIDITY.
 * The peer certificate is always verified against the real host name.
 */
final class SocketImapSession implements ImapSession
{
    private int $tag = 0;

    private ?int $uidValidity = null;

    /**
     * @param  resource  $stream
     */
    private function __construct(private $stream) {}

    /**
     * @param  string  $address  the checked public address to connect to
     * @param  string  $host  the real host name (certificate verification)
     * @param  string  $encryption  ssl (implicit TLS) or tls (STARTTLS)
     *
     * @throws CertifiedMailException
     */
    public static function connect(string $address, string $host, int $port, string $encryption, string $username, string $password): self
    {
        $context = stream_context_create(['ssl' => ['peer_name' => $host, 'verify_peer' => true, 'verify_peer_name' => true, 'SNI_enabled' => true, 'SNI_server_name' => $host]]);
        $scheme = $encryption === 'ssl' ? 'ssl' : 'tcp';
        $stream = @stream_socket_client($scheme.'://'.(str_contains($address, ':') ? '['.$address.']' : $address).':'.$port, $code, $error, 20, STREAM_CLIENT_CONNECT, $context);

        if ($stream === false) {
            throw CertifiedMailException::invalid('connection_unreachable');
        }

        stream_set_timeout($stream, 30);
        $session = new self($stream);

        try {
            $session->readLine();

            if ($encryption === 'tls') {
                $session->command('STARTTLS');

                if (@stream_socket_enable_crypto($stream, true, STREAM_CRYPTO_METHOD_TLS_CLIENT) !== true) {
                    throw CertifiedMailException::invalid('connection_tls_failed');
                }
            }

            $session->command('LOGIN '.$session->quote($username).' '.$session->quote($password));

            foreach ($session->command('SELECT INBOX') as $line) {
                if (preg_match('/UIDVALIDITY\s+(\d+)/i', $line, $match) === 1) {
                    $session->uidValidity = (int) $match[1];
                }
            }
        } catch (CertifiedMailException $exception) {
            $session->close();

            throw $exception;
        }

        return $session;
    }

    public function uidValidity(): ?int
    {
        return $this->uidValidity;
    }

    public function uidsAfter(int $uid): array
    {
        $uids = [];

        foreach ($this->command('UID SEARCH UID '.($uid + 1).':*') as $line) {
            if (str_starts_with($line, '* SEARCH')) {
                $uids = array_merge($uids, array_map(intval(...), preg_split('/\s+/', trim(substr($line, 8)), -1, PREG_SPLIT_NO_EMPTY) ?: []));
            }
        }

        // An IMAP range ending in * always includes the newest message, even when it is older than the start.
        $uids = array_values(array_filter($uids, static fn (int $found): bool => $found > $uid));
        sort($uids);

        return $uids;
    }

    public function fetch(int $uid): string
    {
        $tag = $this->send("UID FETCH {$uid} BODY.PEEK[]");
        $body = '';

        while (true) {
            $line = $this->readLine();

            if (preg_match('/\{(\d+)\}$/', rtrim($line), $literal) === 1) {
                $body = $this->readBytes((int) $literal[1]);
            } elseif (str_starts_with($line, $tag.' ')) {
                $this->assertOk($line);

                return $body;
            }
        }
    }

    public function close(): void
    {
        if (is_resource($this->stream)) {
            @fwrite($this->stream, 'A'.(++$this->tag)." LOGOUT\r\n");
            fclose($this->stream);
        }
    }

    /**
     * @return list<string>
     */
    private function command(string $command): array
    {
        $tag = $this->send($command);
        $lines = [];

        while (true) {
            $line = $this->readLine();

            if (str_starts_with($line, $tag.' ')) {
                $this->assertOk($line);

                return $lines;
            }

            $lines[] = rtrim($line);
        }
    }

    private function send(string $command): string
    {
        $tag = 'A'.(++$this->tag);
        fwrite($this->stream, "{$tag} {$command}\r\n");

        return $tag;
    }

    private function readLine(): string
    {
        $line = fgets($this->stream);

        if ($line === false) {
            throw CertifiedMailException::invalid('connection_closed');
        }

        return $line;
    }

    private function readBytes(int $length): string
    {
        $content = '';

        while (strlen($content) < $length) {
            $chunk = fread($this->stream, $length - strlen($content));

            if ($chunk === false || $chunk === '') {
                throw CertifiedMailException::invalid('connection_closed');
            }

            $content .= $chunk;
        }

        return $content;
    }

    private function assertOk(string $line): void
    {
        if (preg_match('/^\S+ OK\b/', $line) !== 1) {
            throw CertifiedMailException::invalid('connection_refused');
        }
    }

    private function quote(string $value): string
    {
        return '"'.str_replace(['\\', '"'], ['\\\\', '\\"'], $value).'"';
    }
}
