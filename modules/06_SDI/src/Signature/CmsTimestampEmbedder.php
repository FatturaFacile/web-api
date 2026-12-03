<?php

declare(strict_types=1);

namespace Modules\SDI\Signature;

use RuntimeException;

/**
 * Upgrades a DER encoded CMS SignedData (CAdES-BES) to CAdES-T: the RFC 3161 time-stamp token of the signature value is added to
 * the first SignerInfo as the unsigned attribute id-aa-signatureTimeStampToken (1.2.840.113549.1.9.16.2.14, RFC 5126 6.1.1).
 * Only definite-length DER is handled, which is what openssl_cms_sign produces without streaming.
 */
final class CmsTimestampEmbedder
{
    /** DER of the OBJECT IDENTIFIER 1.2.840.113549.1.9.16.2.14. */
    private const string OidSignatureTimeStampToken = "\x06\x0B\x2A\x86\x48\x86\xF7\x0D\x01\x09\x10\x02\x0E";

    /**
     * The signature value (the bytes the time-stamp must cover) of the first signer.
     */
    public function signatureValue(string $cms): string
    {
        [, , , $signerFields] = $this->locate($cms);
        $signature = $signerFields[count($signerFields) - 1];

        if ($signature['tag'] !== 0x04) {
            throw new RuntimeException('The CMS signature value was not found.');
        }

        return $signature['content'];
    }

    /**
     * @param  string  $timestampToken  DER TimeStampToken
     */
    public function embed(string $cms, string $timestampToken): string
    {
        [$contentInfoKids, $signedDataKids, $signerInfos, $signerFields] = $this->locate($cms);

        $attribute = $this->tlv(0x30, self::OidSignatureTimeStampToken.$this->tlv(0x31, $timestampToken));
        $signerFields[] = ['tag' => 0xA1, 'content' => $attribute, 'raw' => $this->tlv(0xA1, $attribute)];

        $signerInfos[0]['raw'] = $this->tlv(0x30, $this->join($signerFields));
        $signedDataKids[count($signedDataKids) - 1]['raw'] = $this->tlv(0x31, $this->join($signerInfos));
        $contentInfoKids[1]['raw'] = $this->tlv(0xA0, $this->tlv(0x30, $this->join($signedDataKids)));

        return $this->tlv(0x30, $this->join($contentInfoKids));
    }

    /**
     * @return array{0: list<array{tag: int, content: string, raw: string}>, 1: list<array{tag: int, content: string, raw: string}>, 2: list<array{tag: int, content: string, raw: string}>, 3: list<array{tag: int, content: string, raw: string}>}
     */
    private function locate(string $cms): array
    {
        $contentInfo = $this->children($this->node($cms)['content']);

        if (count($contentInfo) < 2 || $contentInfo[1]['tag'] !== 0xA0) {
            throw new RuntimeException('The CMS structure is not a SignedData ContentInfo.');
        }

        $signedData = $this->children($this->node($contentInfo[1]['content'])['content']);
        $set = $signedData[count($signedData) - 1] ?? null;

        if ($set === null || $set['tag'] !== 0x31) {
            throw new RuntimeException('The CMS SignedData has no signer information.');
        }

        $signerInfos = $this->children($set['content']);

        if ($signerInfos === []) {
            throw new RuntimeException('The CMS SignedData has no signer.');
        }

        $signerFields = $this->children($this->node($signerInfos[0]['raw'])['content']);

        if ($signerFields[count($signerFields) - 1]['tag'] === 0xA1) {
            throw new RuntimeException('The CMS signer already carries unsigned attributes.');
        }

        return [$contentInfo, $signedData, $signerInfos, $signerFields];
    }

    /**
     * @return array{tag: int, content: string, raw: string}
     */
    private function node(string $der): array
    {
        $nodes = $this->children($der);

        if ($nodes === []) {
            throw new RuntimeException('The CMS structure is empty.');
        }

        return $nodes[0];
    }

    /**
     * Splits a byte string into its consecutive TLV elements.
     *
     * @return list<array{tag: int, content: string, raw: string}>
     */
    private function children(string $der): array
    {
        $nodes = [];
        $offset = 0;
        $length = strlen($der);

        while ($offset < $length) {
            $tag = ord($der[$offset]);
            $first = ord($der[$offset + 1] ?? "\0");
            $header = 2;

            if ($first === 0x80) {
                throw new RuntimeException('Indefinite-length CMS encoding is not supported.');
            }

            if ($first & 0x80) {
                $count = $first & 0x7F;
                $size = 0;

                for ($i = 0; $i < $count; $i++) {
                    $size = ($size << 8) | ord($der[$offset + 2 + $i] ?? "\0");
                }

                $header = 2 + $count;
            } else {
                $size = $first;
            }

            if ($offset + $header + $size > $length) {
                throw new RuntimeException('The CMS structure is truncated.');
            }

            $nodes[] = [
                'tag' => $tag,
                'content' => substr($der, $offset + $header, $size),
                'raw' => substr($der, $offset, $header + $size),
            ];
            $offset += $header + $size;
        }

        return $nodes;
    }

    private function tlv(int $tag, string $content): string
    {
        $size = strlen($content);

        if ($size < 0x80) {
            return chr($tag).chr($size).$content;
        }

        $bytes = ltrim(pack('N', $size), "\0");

        return chr($tag).chr(0x80 | strlen($bytes)).$bytes.$content;
    }

    /**
     * @param  list<array{tag: int, content: string, raw: string}>  $nodes
     */
    private function join(array $nodes): string
    {
        return implode('', array_map(static fn (array $node): string => $node['raw'], $nodes));
    }
}
