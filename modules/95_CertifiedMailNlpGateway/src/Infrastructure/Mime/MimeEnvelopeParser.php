<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Mime;

use DateTimeImmutable;
use Throwable;

/**
 * MIME / S/MIME reader of certified messages. A PEC message is a transport envelope of the provider (multipart/signed: text, daticert.xml, the original
 * message as postacert.eml and the signature smime.p7s) around the message the sender wrote, so nested message/rfc822 parts are walked as well. Swiss
 * platform messages and ordinary messages are plain MIME and parse the same way (without envelope files).
 */
final class MimeEnvelopeParser
{
    /**
     * Files written by the PEC provider at the top level of the transport envelope.
     *
     * @var list<string>
     */
    private const array ENVELOPE_FILES = ['daticert.xml', 'smime.p7s', 'postacert.eml'];

    public function parse(string $raw): ParsedEnvelope
    {
        [$headers, $body] = $this->split($raw);
        $state = [
            'text' => '', 'inner_text' => '', 'daticert' => null, 'postacert' => null, 'signature' => null, 'inner_headers' => [], 'attachments' => [],
        ];

        $this->walk($headers, $body, $state, 0, false);

        $inner = $state['inner_headers'];
        $source = $inner !== [] ? $inner : $headers;
        $text = $state['inner_text'] !== '' ? $state['inner_text'] : $state['text'];

        return new ParsedEnvelope(
            $headers,
            $this->messageId($headers['message-id'] ?? null),
            $this->decodeHeader($source['subject'] ?? $headers['subject'] ?? null),
            $this->address($source['from'] ?? $headers['from'] ?? null),
            $this->addresses($source['to'] ?? $headers['to'] ?? null),
            $this->date($headers['date'] ?? $source['date'] ?? null),
            trim($text),
            strtolower(trim($headers['x-trasporto'] ?? '')) === 'posta-certificata',
            isset($headers['x-ricevuta']) ? strtolower(trim($headers['x-ricevuta'])) : null,
            $this->messageId($headers['x-riferimento-message-id'] ?? null),
            $state['daticert'],
            $state['postacert'],
            $state['signature'],
            $inner,
            $state['attachments'],
            preg_match('/multipart\/signed|application\/(?:x-)?pkcs7-(?:mime|signature)/i', $headers['content-type'] ?? '') === 1 || $state['signature'] !== null,
        );
    }

    /**
     * @param  array<string, string>  $headers
     * @param  array<string, mixed>  $state
     */
    private function walk(array $headers, string $body, array &$state, int $depth, bool $insideInner): void
    {
        $contentType = $headers['content-type'] ?? 'text/plain';
        $type = strtolower(trim(explode(';', $contentType)[0]));

        if (str_starts_with($type, 'multipart/')) {
            foreach ($this->parts($body, $this->parameter($contentType, 'boundary')) as $part) {
                [$partHeaders, $partBody] = $this->split($part);
                $this->walk($partHeaders, $partBody, $state, $depth, $insideInner);
            }

            return;
        }

        $content = $this->decode($body, strtolower(trim($headers['content-transfer-encoding'] ?? '')));
        $name = $this->fileName($headers);

        if ($type === 'message/rfc822') {
            [$innerHeaders, $innerBody] = $this->split($content);
            $isPostacert = $depth === 0 && $name !== null && strtolower($name) === 'postacert.eml';

            if ($isPostacert) {
                $state['postacert'] = $content;
                $state['inner_headers'] = $innerHeaders;
                $this->walk($innerHeaders, $innerBody, $state, $depth + 1, true);

                return;
            }

            // A forwarded message attached by the sender is kept whole as an attachment.
            $state['attachments'][] = ['name' => $name ?? 'message.eml', 'mime' => 'message/rfc822', 'content' => $content, 'inline' => false];

            return;
        }

        if ($name === null) {
            if (str_starts_with($type, 'text/plain') || ($type === 'text/html' && ! $this->hasPlain($state, $insideInner))) {
                $key = $insideInner ? 'inner_text' : 'text';
                $state[$key] .= "\n".$this->toUtf8($type === 'text/html' ? $this->stripHtml($content) : $content, $contentType);
            }

            return;
        }

        $lower = strtolower($name);

        if ($depth === 0 && $lower === 'daticert.xml' && $state['daticert'] === null) {
            $state['daticert'] = $content;

            return;
        }

        if ($depth === 0 && $lower === 'smime.p7s') {
            $state['signature'] = $content;

            return;
        }

        if ($depth === 0 && in_array($lower, self::ENVELOPE_FILES, true)) {
            return;
        }

        $state['attachments'][] = [
            'name' => $name, 'mime' => $type, 'content' => $content,
            'inline' => str_starts_with(strtolower($headers['content-disposition'] ?? ''), 'inline'),
        ];
    }

    /**
     * @param  array<string, mixed>  $state
     */
    private function hasPlain(array $state, bool $insideInner): bool
    {
        return trim((string) $state[$insideInner ? 'inner_text' : 'text']) !== '';
    }

    private function stripHtml(string $html): string
    {
        $html = (string) preg_replace('/<(script|style)\b.*?<\/\1>/is', '', $html);
        $html = (string) preg_replace('/<(?:br|\/p|\/div|\/tr|\/li)\s*\/?>/i', "\n", $html);

        return html_entity_decode(strip_tags($html), ENT_QUOTES | ENT_HTML5, 'UTF-8');
    }

    /**
     * @return array{0: array<string, string>, 1: string}
     */
    private function split(string $raw): array
    {
        $pieces = preg_split('/\r?\n\r?\n/', ltrim($raw, "\r\n"), 2);
        $block = (string) preg_replace('/\r?\n[ \t]+/', ' ', $pieces[0] ?? '');
        $headers = [];

        foreach (preg_split('/\r?\n/', $block) ?: [] as $line) {
            if (str_contains($line, ':')) {
                [$name, $value] = explode(':', $line, 2);
                $headers[strtolower(trim($name))] ??= trim($value);
            }
        }

        return [$headers, $pieces[1] ?? ''];
    }

    /**
     * @return list<string>
     */
    private function parts(string $body, ?string $boundary): array
    {
        if ($boundary === null || $boundary === '') {
            return [];
        }

        $chunks = preg_split('/^--'.preg_quote($boundary, '/').'(?:--)?[ \t]*\r?$/m', $body) ?: [];

        return array_map(static fn (string $chunk): string => ltrim($chunk, "\r\n"), array_slice($chunks, 1, max(0, count($chunks) - 2)));
    }

    private function decode(string $body, string $encoding): string
    {
        return match ($encoding) {
            'base64' => (string) base64_decode((string) preg_replace('/\s+/', '', $body), true),
            'quoted-printable' => quoted_printable_decode($body),
            default => $body,
        };
    }

    private function toUtf8(string $text, string $contentType): string
    {
        $charset = strtoupper($this->parameter($contentType, 'charset') ?? 'UTF-8');

        if ($charset === 'UTF-8' || $charset === 'US-ASCII') {
            return mb_check_encoding($text, 'UTF-8') ? $text : mb_convert_encoding($text, 'UTF-8', 'ISO-8859-1');
        }

        try {
            return mb_convert_encoding($text, 'UTF-8', $charset);
        } catch (Throwable) {
            return mb_convert_encoding($text, 'UTF-8', 'ISO-8859-1');
        }
    }

    /**
     * @param  array<string, string>  $headers
     */
    private function fileName(array $headers): ?string
    {
        foreach (['content-disposition', 'content-type'] as $header) {
            $value = $headers[$header] ?? '';

            foreach (['filename', 'name'] as $parameter) {
                $name = $this->parameter($value, $parameter);

                if ($name !== null && $name !== '') {
                    return basename(str_replace('\\', '/', (string) $this->decodeHeader($name)));
                }
            }

            if (preg_match('/filename\*=(?:[\w-]*\'[\w-]*\')?"?([^";]+)"?/i', $value, $extended) === 1) {
                return basename(str_replace('\\', '/', rawurldecode($extended[1])));
            }
        }

        return null;
    }

    private function parameter(string $header, string $name): ?string
    {
        if (preg_match('/(?:^|;)\s*'.$name.'\s*=\s*(?:"([^"]*)"|([^;\s]+))/i', $header, $match) !== 1) {
            return null;
        }

        return $match[1] !== '' ? $match[1] : ($match[2] ?? null);
    }

    private function decodeHeader(?string $value): ?string
    {
        if ($value === null) {
            return null;
        }

        $decoded = function_exists('mb_decode_mimeheader') ? mb_decode_mimeheader($value) : $value;

        return trim($decoded);
    }

    private function messageId(?string $value): ?string
    {
        if ($value === null || trim($value) === '') {
            return null;
        }

        return trim($value, " \t<>");
    }

    private function address(?string $header): ?string
    {
        $header = $this->decodeHeader($header);

        if ($header === null) {
            return null;
        }

        if (preg_match('/<([^<>@\s]+@[^<>\s]+)>/', $header, $match) === 1) {
            return strtolower($match[1]);
        }

        return filter_var(trim($header), FILTER_VALIDATE_EMAIL) !== false ? strtolower(trim($header)) : null;
    }

    /**
     * @return list<string>
     */
    private function addresses(?string $header): array
    {
        if ($header === null) {
            return [];
        }

        $found = [];

        foreach (preg_split('/,(?=(?:[^"]*"[^"]*")*[^"]*$)/', $header) ?: [] as $part) {
            $address = $this->address($part);

            if ($address !== null) {
                $found[] = $address;
            }
        }

        return array_values(array_unique($found));
    }

    private function date(?string $value): ?DateTimeImmutable
    {
        if ($value === null || trim($value) === '') {
            return null;
        }

        try {
            return new DateTimeImmutable($value);
        } catch (Throwable) {
            return null;
        }
    }
}
